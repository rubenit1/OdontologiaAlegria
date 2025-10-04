using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Cita;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class CitaController : ControllerBase
{
    private readonly CitaRepo _repo;
    public CitaController(CitaRepo repo) => _repo = repo;

    // GET /api/cita
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CitaDto>>> Get(
        [FromQuery] int? id,
        [FromQuery] int? paciente_id,
        [FromQuery] int? odontologo_id,
        [FromQuery] int? sede_id)
        => Ok(await _repo.ListarAsync(id, paciente_id, odontologo_id, sede_id));

    // GET /api/cita/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CitaDto>> Get(int id)
        => (await _repo.ObtenerAsync(id)) is { } x ? Ok(x) : NotFound();

    // POST /api/cita
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CitaCreateDto dto)
    {
        // El Repositorio debe devolver: (ok, mensaje, ID_O_CODIGO_ERROR)
        var (ok, msg, idOrCode) = await _repo.CrearAsync(dto);

        if (ok && idOrCode.HasValue)
        {
            // 201 create
            return CreatedAtAction(nameof(Get), new { id = idOrCode.Value }, new { mensaje = msg, id = idOrCode.Value });
        }

        // falla se usa el heper
        return ToHttp(idOrCode, msg);
    }

    // PUT /api/cita/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CitaUpdateDto dto)
    {
        var (ok, msg, code) = await _repo.ActualizarAsync(id, dto);

        return ok ? NoContent()
                  : ToHttp(code, msg);
    }

    // DELETE /api/cita/{id} (Cancelar/Soft Delete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, msg, code) = await _repo.CancelarAsync(id);

        return ok ? NoContent()
                  : ToHttp(code, msg);
    }

    // Helper para mapear el código de error/negocio del SP al resultado HTTP
    private ObjectResult ToHttp(int? codigo, string mensaje) => codigo switch
    {
        // 404 Not Found: El recurso no existe (ej. ID de cita incorrecto)
        404 => NotFound(new { mensaje }),

        // 409 Conflict: Error de negocio (ej. Traslape de horario, odontólogo ocupado)
        409 => Conflict(new { mensaje }),

        // 500 Internal Server Error: Error inesperado de SQL/servidor
        500 => StatusCode(500, new { mensaje }),

        // Por defecto: 400 Bad Request (Para cualquier otro error de validación/lógica)
        _ => BadRequest(new { mensaje })
    };
}