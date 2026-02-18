using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using DTOs.ExploracionClinica;
using Services;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Asegúrate de tener JWT configurado
    public sealed class ExploracionClinicaController : ControllerBase
    {
        private readonly ExploracionClinicaRepo _repo;
        private readonly IBlobStorageService _blobService;

        public ExploracionClinicaController(ExploracionClinicaRepo repo, IBlobStorageService blobService)
        {
            _repo = repo;
            _blobService = blobService;
        }

        // ==========================
        // Helper para obtener userId
        // ==========================
        private int? GetUserIdFromToken()
        {
            // Cambia ClaimTypes.NameIdentifier si usas otro claim (p.ej. "usuario_id")
            var usuarioIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(usuarioIdStr, out var id))
            {
                return id;
            }
            return null;
        }

        // ==========================
        // GET simple por ID
        // ==========================
        // GET /api/exploracionclinica/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExploracionClinicaDto>> Get(int id)
        {
            var dto = await _repo.ObtenerAsync(id);
            if (dto is null)
            {
                return NotFound(new { Mensaje = "Exploración clínica no encontrada." });
            }

            return Ok(dto);
        }

        // ==========================
        // GET completa (con odontograma, etc.)
        // ==========================
        // GET /api/exploracionclinica/5/completa
        [HttpGet("{id:int}/completa")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExploracionClinicaRepo.ExploracionCompletaResult>> GetCompleta(int id)
        {
            var result = await _repo.ObtenerCompletaAsync(id);
            if (result is null)
            {
                return NotFound(new { Mensaje = "Exploración clínica no encontrada." });
            }

            // Generar URLs temporales (SAS Token) para las imágenes
            foreach (var radio in result.Radiografias)
            {
                if (!string.IsNullOrWhiteSpace(radio.BlobName))
                {
                    try
                    {
                        radio.ArchivoUrl = await _blobService.ObtenerUrlTemporalAsync(radio.BlobName);
                    }
                    catch (Exception)
                    {
                        // Si falla (ej. archivo no encontrado en Blob), dejamos la URL en nulo o vacío
                        // para que el front muestre un placeholder o error controlado
                        radio.ArchivoUrl = null;
                    }
                }
            }

            return Ok(result);
        }

        // ==========================
        // GET por paciente
        // ==========================
        // GET /api/exploracionclinica/paciente/5
        [HttpGet("paciente/{pacienteId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ExploracionClinicaDto>>> GetByPaciente(int pacienteId)
        {
            var exploraciones = await _repo.ListarPorPacienteAsync(pacienteId);
            return Ok(exploraciones);
        }

        // ==========================
        // GET por cita (filtro de seguridad)
        // ==========================
        // GET /api/exploracionclinica/cita/5
        [HttpGet("cita/{citaId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExploracionClinicaDto>> GetByCita(int citaId)
        {
            var exploracion = await _repo.ObtenerPorCitaAsync(citaId);
            if (exploracion is null)
            {
                return NotFound(new { Mensaje = "No existe una exploración clínica para esta cita." });
            }

            return Ok(exploracion);
        }

        // ==========================
        // POST (CREATE)
        // ==========================
        // POST /api/exploracionclinica
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Post([FromBody] ExploracionClinicaCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserIdFromToken();
            if (userId is null)
            {
                return Unauthorized(new { Mensaje = "Token de usuario inválido." });
            }

            // Ignoramos lo que venga del front y forzamos el usuario del token
            dto.CreadoPorUsuarioId = userId.Value;

            // Nota: el tercer parámetro de CrearAsync es ID en éxito y CÓDIGO de error en fallo
            var (ok, mensaje, idOCode) = await _repo.CrearAsync(dto);

            if (!ok)
            {
                var status = idOCode ?? StatusCodes.Status400BadRequest;
                return StatusCode(status, new { Mensaje = mensaje });
            }

            // idOCode aquí es el ID de la exploración creada
            return CreatedAtAction(
                nameof(Get),
                new { id = idOCode },
                new { Id = idOCode, Mensaje = mensaje }
            );
        }

        // ==========================
        // POST (INIT/CLONE FROM CITA)
        // ==========================
        // POST /api/exploracionclinica/init/5
        [HttpPost("init/{citaId:int}")]
        public async Task<ActionResult> InitFromCita(int citaId)
        {
            try
            {
                var userId = GetUserIdFromToken();
                if (userId is null)
                {
                    return Unauthorized(new { Mensaje = "Token de usuario inválido." });
                }

                var (tipo, exploracionId) = await _repo.InicializarDesdeCitaAsync(citaId, userId.Value);

                if (tipo == "ERROR")
                {
                    return BadRequest(new { Mensaje = "No se pudo inicializar la exploración. La base de datos no devolvió un resultado válido." });
                }

                return Ok(new { Tipo = tipo, ExploracionId = exploracionId });
            }
            catch (Exception ex)
            {
                // Devolver el error exacto para debugging
                return StatusCode(StatusCodes.Status500InternalServerError, new 
                { 
                    Mensaje = "Error crítico al inicializar exploración", 
                    Error = ex.Message,
                    Detalle = ex.ToString() 
                });
            }
        }

        // ==========================
        // PUT (UPDATE)
        // ==========================
        // PUT /api/exploracionclinica/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Put(int id, [FromBody] ExploracionClinicaUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetUserIdFromToken();
            if (userId is null)
            {
                return Unauthorized(new { Mensaje = "Token de usuario inválido." });
            }

            // IMPORTANTE:
            // 1. No confiamos en el valor que venga en el DTO
            // 2. Sobrescribimos con el ID que viene del token
            dto.ModificadoPorUsuarioId = userId.Value;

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

        // ==========================
        // DELETE (Soft delete)
        // ==========================
        // DELETE /api/exploracionclinica/5
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            var userId = GetUserIdFromToken();
            if (userId is null)
            {
                return Unauthorized(new { Mensaje = "Token de usuario inválido." });
            }

            // Aquí ya NO recibimos DTO en el body.
            var (ok, mensaje, codigo) = await _repo.DesactivarAsync(id, userId.Value);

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
}
