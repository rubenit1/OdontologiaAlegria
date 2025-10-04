using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DTOs.PacienteAlergiaMed;


namespace AppOdontologia.Controllers
{
    [ApiController]
    [Route("api/pacientes/{pacienteId}/alergias")]
    [Authorize]
    public sealed class PacienteAlergiaMedController : ControllerBase
    {
        private readonly PacienteAlergiaMedRepo _repo;

        public PacienteAlergiaMedController(PacienteAlergiaMedRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        // Se usa PacienteAlergiaMedDto para el listado
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PacienteAlergiaMedDto>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<PacienteAlergiaMedDto>>> Get(int pacienteId)
        {
            if (pacienteId <= 0) return BadRequest("El ID del paciente es inválido.");

            var alergias = await _repo.ListarPorPacienteAsync(pacienteId);

            return Ok(alergias);
        }

        [HttpPost]
        // Se usa PacienteAlergiaMedCreateDto para la creación
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<ActionResult> Post(int pacienteId, PacienteAlergiaMedCreateDto dto)
        {
            if (pacienteId != dto.PacienteId)
            {
                return BadRequest("El ID del paciente en la URL no coincide con el ID del cuerpo.");
            }

            var (ok, mensaje, codigo) = await _repo.CrearAsync(dto);

            if (ok)
            {
                return StatusCode(StatusCodes.Status201Created, mensaje);
            }

            return StatusCode(codigo ?? StatusCodes.Status400BadRequest, mensaje);
        }

        [HttpPut("{medicamentoId}")]
        // Se usa PacienteAlergiaMedUpdateDto para la actualización
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<ActionResult> Put(int pacienteId, int medicamentoId, PacienteAlergiaMedUpdateDto dto)
        {
            var (ok, mensaje, codigo) = await _repo.ActualizarAsync(pacienteId, medicamentoId, dto);

            if (ok)
            {
                return NoContent();
            }

            return StatusCode(codigo ?? StatusCodes.Status400BadRequest, mensaje);
        }

        [HttpDelete("{medicamentoId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<ActionResult> Delete(int pacienteId, int medicamentoId)
        {
            var (ok, mensaje, codigo) = await _repo.DesactivarAsync(pacienteId, medicamentoId);

            if (ok)
            {
                return NoContent();
            }

            return StatusCode(codigo ?? StatusCodes.Status400BadRequest, mensaje);
        }
    }
}