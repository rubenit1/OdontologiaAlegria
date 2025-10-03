using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Paciente;

[ApiController]
    [Route("api/pacientes")]
    [Authorize] 
    public sealed class PacientesController : ControllerBase
    {
        private readonly PacienteRepo _repo;
        public PacientesController(PacienteRepo repo)
        {
            _repo = repo;
        }

        // GET /api/pacientes
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PacienteDto>))]
        public async Task<ActionResult<IEnumerable<PacienteDto>>> Get()
        {
            var pacientes = await _repo.ListarActivosAsync();
            return Ok(pacientes);
        }

        // GET /api/pacientes/id

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PacienteDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PacienteDto>> Get(int id)
        {
            var paciente = await _repo.ObtenerAsync(id);

            if (paciente is null)
            {
                return NotFound($"Paciente con ID {id} no encontrado.");
            }

            return Ok(paciente);
        }

        // POST /api/pacientes
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PacienteDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
        public async Task<ActionResult> Post(PacienteCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var (ok, mensaje, id) = await _repo.CrearAsync(dto);


            if (ok && id.HasValue)
            {
                var nuevoPaciente = await _repo.ObtenerAsync(id.Value);
                return CreatedAtAction(nameof(Get), new { id = id.Value }, nuevoPaciente);
            }
            else if (!ok && id.HasValue) 
            {
                return StatusCode(id.Value, mensaje);
            }
            else 
            {
                return BadRequest(mensaje);
            }
        }

        // PUT /api/pacientes/5
 
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
        public async Task<ActionResult> Put(int id, PacienteUpdateDto dto)
        {

            var (ok, mensaje, codigo) = await _repo.ActualizarAsync(id, dto);

            if (ok)
            {
                return NoContent();
            }

            if (codigo == 404)
            {
                return NotFound(mensaje);
            }
            return StatusCode(codigo ?? StatusCodes.Status400BadRequest, mensaje);
        }

        // DELETE /api/pacientes/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            var (ok, mensaje, codigo) = await _repo.DesactivarAsync(id);

            if (ok)
            {
                return NoContent(); 
            }

            if (codigo == 404)
            {
                return NotFound(mensaje);
            }

            return StatusCode(codigo ?? StatusCodes.Status400BadRequest, mensaje);
        }
    }