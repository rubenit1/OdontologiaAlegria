using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.ExploracionClinica;
using System.Threading.Tasks; // Asegúrate de tener este using

[ApiController]
[Route("api/exploraciones-clinicas")]
[Authorize]
public sealed class ExploracionClinicaController : ControllerBase
{
    private readonly ExploracionClinicaRepo _repo;

    public ExploracionClinicaController(ExploracionClinicaRepo repo)
    {
        _repo = repo;
    }

    // GET /api/exploraciones-clinicas/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExploracionClinicaDto))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExploracionClinicaDto>> Get(int id)
    {
        var exploracion = await _repo.ObtenerAsync(id);

        if (exploracion is null)
        {
            return NotFound($"Exploración clínica con ID {id} no encontrada.");
        }

        return Ok(exploracion);
    }

    // GET /api/exploraciones-clinicas/{id}/completa
    [HttpGet("{id:int}/completa")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ExploracionClinicaRepo.ExploracionCompletaResult))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExploracionClinicaRepo.ExploracionCompletaResult>> GetCompleta(int id)
    {
        var exploracionCompleta = await _repo.ObtenerCompletaAsync(id);

        if (exploracionCompleta is null)
        {
            return NotFound($"Exploración clínica con ID {id} no encontrada.");
        }

        return Ok(exploracionCompleta);
    }

    // POST /api/exploraciones-clinicas
    // (Este método está bien, ya que el 'creadoPorUsuarioId' viene dentro del DTO)
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ExploracionClinicaDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult> Post(ExploracionClinicaCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, mensaje, idOrCodigo) = await _repo.CrearAsync(dto);

        if (ok && idOrCodigo.HasValue)
        {
            var nuevaExploracion = await _repo.ObtenerAsync(idOrCodigo.Value);
            return CreatedAtAction(nameof(Get), new { id = idOrCodigo.Value }, nuevaExploracion);
        }

        if (idOrCodigo.HasValue && idOrCodigo.Value >= 400)
        {
            return StatusCode(idOrCodigo.Value, new { Mensaje = mensaje });
        }

        return BadRequest(new { Mensaje = mensaje });
    }

    // PUT /api/exploraciones-clinicas/{id}
    // (Este método está bien, ya que el 'modificadoPorUsuarioId' viene dentro del DTO)
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Put(int id, ExploracionClinicaUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, mensaje, codigo) = await _repo.ActualizarAsync(id, dto);

        if (ok)
        {
            return NoContent();
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }

    // ============================================================
    // DELETE (CORREGIDO)
    // ============================================================

    // 1. DTO para recibir el ID del usuario en el body de la petición DELETE
    public class DesactivarDto
    {
        public int UsuarioModificacionId { get; set; }
    }

    // DELETE /api/exploraciones-clinicas/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Delete(int id, [FromBody] DesactivarDto dto) // <-- CAMBIO AQUÍ
    {
        // Validar que el DTO y el ID de usuario se hayan enviado
        if (dto == null || dto.UsuarioModificacionId <= 0)
        {
            return BadRequest(new { Mensaje = "El 'usuarioModificacionId' es requerido en el body." });
        }

        // Llamar a la nueva firma del repositorio (que ahora espera el ID del usuario)
        var (ok, mensaje, codigo) = await _repo.DesactivarAsync(id, dto.UsuarioModificacionId); // <-- CAMBIO AQUÍ

        if (ok)
        {
            return NoContent();
        }

        if (codigo == StatusCodes.Status404NotFound)
        {
            return NotFound(new { Mensaje = mensaje });
        }

        return StatusCode(codigo ?? StatusCodes.Status400BadRequest, new { Mensaje = mensaje });
    }
}