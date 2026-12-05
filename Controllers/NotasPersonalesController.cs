using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.NotaPersonal;
using Repositories;
using API.Helpers;

namespace API.Controllers;

// Notas personales del paciente (P20, S-025): salen primero en el historial.
// La regla es por rol (Roles.NotasPersonales), como la auditoría de Recetas: no hay
// pantalla propia que asignar en Roles. El texto no se loguea (dato personal).
[ApiController]
[Route("api/notas-personales")]
[Authorize]
public sealed class NotasPersonalesController : ControllerBase
{
    private readonly NotasPersonalesRepo _repo;

    public NotasPersonalesController(NotasPersonalesRepo repo) => _repo = repo;

    private bool PuedeUsarNotas() => Roles.Es(this.ObtenerRol(), Roles.NotasPersonales);

    private ActionResult SinAcceso()
        => StatusCode(403, new { mensaje = "Las notas personales solo las ven doctores y administradores." });

    private ActionResult Resultado((bool ok, string mensaje, int? codigo, int? id) r, bool creado = false)
    {
        if (!r.ok) return StatusCode(r.codigo ?? 400, new { mensaje = r.mensaje });
        return creado ? StatusCode(201, new { id = r.id, mensaje = r.mensaje }) : Ok(new { mensaje = r.mensaje });
    }

    // GET /api/notas-personales/paciente/{pacienteId}
    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<ActionResult<List<NotaPersonalDto>>> Listar(int pacienteId)
    {
        if (!PuedeUsarNotas()) return SinAcceso();
        if (!await _repo.PacienteExisteAsync(pacienteId))
            return NotFound(new { mensaje = "Paciente no encontrado." });
        return Ok(await _repo.ListarAsync(pacienteId));
    }

    // POST /api/notas-personales — el autor sale del token, nunca del cuerpo
    [HttpPost]
    public async Task<ActionResult> Crear([FromBody] NotaPersonalCreateDto dto)
    {
        if (!PuedeUsarNotas()) return SinAcceso();
        if (string.IsNullOrWhiteSpace(dto.Texto))
            return BadRequest(new { mensaje = "Escriba la nota." });
        return Resultado(await _repo.CrearAsync(dto, this.ObtenerUsuarioId()), creado: true);
    }

    // DELETE /api/notas-personales/paciente/{pacienteId}/{id} — borrado lógico;
    // solo el autor o un administrador (lo valida el SP)
    [HttpDelete("paciente/{pacienteId:int}/{id:int}")]
    public async Task<ActionResult> Borrar(int pacienteId, int id)
    {
        if (!PuedeUsarNotas()) return SinAcceso();
        var esAdmin = Roles.Es(this.ObtenerRol(), Roles.Administrador);
        return Resultado(await _repo.BorrarAsync(pacienteId, id, this.ObtenerUsuarioId(), esAdmin));
    }
}
