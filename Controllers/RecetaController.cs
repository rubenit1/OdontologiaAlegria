using DTOs.Receta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using API.Helpers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecetaController : ControllerBase
{
    private readonly RecetaRepo _repo;
    private readonly RecetaPdfService _pdf;
    private readonly MailService _mail;

    // Usuarios excepcionales que pueden emitir recetas además de los Odontólogos
    // (cuenta de pruebas del administrador del sistema).
    private static readonly HashSet<string> UsuariosExcepcion =
        new(StringComparer.OrdinalIgnoreCase) { "ruben.perez" };

    public RecetaController(RecetaRepo repo, RecetaPdfService pdf, MailService mail)
    {
        _repo = repo;
        _pdf = pdf;
        _mail = mail;
    }

    // Solo Odontólogos (por seguridad) y la cuenta de pruebas pueden emitir/anular recetas
    private bool PuedeEmitirRecetas()
    {
        var rol = this.ObtenerRol();
        var usuario = this.ObtenerUsuarioNombre();
        return rol.Equals("Odontologo", StringComparison.OrdinalIgnoreCase)
            || rol.Equals("Odontólogo", StringComparison.OrdinalIgnoreCase)
            || rol.Equals("Asistente", StringComparison.OrdinalIgnoreCase)
            || UsuariosExcepcion.Contains(usuario);
    }

    // P11a, decisión de Rubén (2026-11-20): quién emitió, quién anuló y el motivo
    // solo los ven doctores y administradores. Asistentes y recepción reciben null.
    private bool PuedeVerAuditoria()
    {
        var rol = this.ObtenerRol();
        return rol.Equals("Odontologo", StringComparison.OrdinalIgnoreCase)
            || rol.Equals("Odontólogo", StringComparison.OrdinalIgnoreCase)
            || rol.Equals("Administrador", StringComparison.OrdinalIgnoreCase);
    }

    private RecetaDto Filtrar(RecetaDto r)
    {
        if (!PuedeVerAuditoria()) RecetaRepo.OcultarAuditoria(r);
        return r;
    }

    // POST /api/receta — solo Odontólogos (y la cuenta de pruebas) emiten recetas
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] RecetaCreateDto dto)
    {
        if (!PuedeEmitirRecetas())
            return StatusCode(403, new { mensaje = "Solo los odontólogos pueden emitir recetas." });

        if (dto.Items.Count == 0)
            return BadRequest(new { mensaje = "La receta debe tener al menos un medicamento." });

        var id = await _repo.CrearAsync(dto, this.ObtenerUsuarioId());
        return CreatedAtAction(nameof(Obtener), new { id }, new { id, mensaje = "Receta creada correctamente." });
    }

    // GET /api/receta/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        var receta = await _repo.ObtenerAsync(id);
        return receta is null ? NotFound() : Ok(Filtrar(receta));
    }

    // GET /api/receta/paciente/{pacienteId}
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> ListarPorPaciente(int pacienteId)
        => Ok((await _repo.ListarPorPacienteAsync(pacienteId)).Select(Filtrar));

    // GET /api/receta/{id}/pdf
    [HttpGet("{id:int}/pdf")]
    public async Task<IActionResult> DescargarPdf(int id)
    {
        var receta = await _repo.ObtenerAsync(id);
        if (receta is null) return NotFound();

        var bytes = _pdf.Generar(receta);
        return File(bytes, "application/pdf", $"receta-{id:D4}.pdf");
    }

    // POST /api/receta/{id}/enviar-correo
    [HttpPost("{id:int}/enviar-correo")]
    public async Task<IActionResult> EnviarCorreo(int id)
    {
        var receta = await _repo.ObtenerAsync(id);
        if (receta is null) return NotFound();

        if (string.IsNullOrWhiteSpace(receta.PacienteEmail))
            return BadRequest(new { mensaje = "El paciente no tiene correo registrado." });

        try
        {
            var bytes = _pdf.Generar(receta);
            await _mail.SendRecetaAsync(
                receta.PacienteEmail,
                receta.PacienteNombre,
                bytes,
                receta.Id,
                receta.OdontologoNombre);

            return Ok(new { mensaje = $"Receta enviada a {receta.PacienteEmail}." });
        }
        catch (Exception)
        {
            return StatusCode(500, new { mensaje = "No se pudo enviar el correo. Intenta más tarde." });
        }
    }

    // Retirado en P22 (S-055), 2026-12-04: el frontend publicado anula con POST /api/receta/{id}/anular
    // (motivo obligatorio). Se deja comentado para poder volver atrás; la ruta ahora responde 405.
    //
    // // DELETE /api/receta/{id}  (soft delete — anula sin motivo). Se conserva para el
    // // frontend ya publicado; registra quién anuló. Si ya estaba anulada responde 204 como antes.
    // [HttpDelete("{id:int}")]
    // public async Task<IActionResult> Anular(int id)
    // {
    //     if (!PuedeEmitirRecetas())
    //         return StatusCode(403, new { mensaje = "Solo los odontólogos pueden anular recetas." });
    //
    //     var receta = await _repo.ObtenerAsync(id);
    //     if (receta is null) return NotFound();
    //     await _repo.AnularAsync(id, this.ObtenerUsuarioId(), null);
    //     return NoContent();
    // }

    // POST /api/receta/{id}/anular  — anula con motivo obligatorio (P11a).
    [HttpPost("{id:int}/anular")]
    public async Task<IActionResult> AnularConMotivo(int id, [FromBody] RecetaAnularDto? dto)
    {
        if (!PuedeEmitirRecetas())
            return StatusCode(403, new { mensaje = "Solo los odontólogos pueden anular recetas." });

        var motivo = dto?.Motivo?.Trim();
        if (string.IsNullOrEmpty(motivo) || motivo.Length < 5 || motivo.Length > 255)
            return BadRequest(new { mensaje = "el motivo es obligatorio (mínimo 5 caracteres, máximo 255)" });

        var receta = await _repo.ObtenerAsync(id);
        if (receta is null) return NotFound(new { mensaje = "la receta no existe" });

        if (!await _repo.AnularAsync(id, this.ObtenerUsuarioId(), motivo))
            return Conflict(new { mensaje = "la receta ya estaba anulada" });

        return Ok(new { mensaje = "Receta anulada." });
    }

    // GET /api/receta/verificar/{codigo} — verificación INTERNA (empleados autenticados).
    // Rate-limited para evitar enumeración masiva incluso desde cuentas internas.
    [HttpGet("verificar/{codigo}")]
    [EnableRateLimiting("verificar")]
    public async Task<IActionResult> Verificar(string codigo)
    {
        var res = await _repo.VerificarPorCodigoAsync(codigo);
        if (res is null)
            return NotFound(new { encontrada = false, mensaje = "No existe una receta con ese código de verificación." });
        if (res.Receta is not null) Filtrar(res.Receta);
        return Ok(res);
    }

    // Retirado en P22 (S-063), 2026-12-04: ponía el DPI en la URL. El frontend publicado usa
    // POST /api/receta/verificar-publico. Se deja comentado para poder volver atrás; la ruta ahora responde 405.
    //
    // // GET /api/receta/verificar-publico?codigo=X&dpi=Y — verificación PÚBLICA (farmacias).
    // // Sin login, pero exige código + DPI del paciente (segundo factor) y rate limiting.
    // [AllowAnonymous]
    // [HttpGet("verificar-publico")]
    // [EnableRateLimiting("verificar")]
    // public Task<IActionResult> VerificarPublico([FromQuery] string? codigo, [FromQuery] string? dpi)
    //     => VerificarPublicoInterno(codigo, dpi);

    // POST /api/receta/verificar-publico — como el GET retirado (S-063), pero el DPI va en el cuerpo
    // y no en la URL (no queda en registros del servidor, del proxy ni en el historial). P11c.
    [AllowAnonymous]
    [HttpPost("verificar-publico")]
    [EnableRateLimiting("verificar")]
    public Task<IActionResult> VerificarPublicoPost([FromBody] VerificarPublicoDto? dto)
        => VerificarPublicoInterno(dto?.Codigo, dto?.Dpi);

    private async Task<IActionResult> VerificarPublicoInterno(string? codigo, string? dpi)
    {
        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(dpi))
            return BadRequest(new { mensaje = "Debes indicar el código de verificación y el DPI del paciente." });

        var res = await _repo.VerificarPublicoAsync(codigo.Trim(), dpi.Trim());

        // No revelar si el código existe: misma respuesta si el par no coincide
        if (res is null)
            return NotFound(new { encontrada = false, mensaje = "El código y el DPI no coinciden con ninguna receta." });

        return Ok(res);
    }
}
