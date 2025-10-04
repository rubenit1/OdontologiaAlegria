// Controllers/CitaController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Cita;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Requiere autenticación para todos los endpoints
public sealed class CitaController : ControllerBase
{
    private readonly CitaRepo _repo;
    public CitaController(CitaRepo repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CitaDto>>> Get(
        [FromQuery] int? id,
        [FromQuery] int? paciente_id,
        [FromQuery] int? odontologo_id,
        [FromQuery] int? sede_id)
        => Ok(await _repo.ListarAsync(id, paciente_id, odontologo_id, sede_id));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CitaDto>> Get(int id)
        => (await _repo.ObtenerAsync(id)) is { } x ? Ok(x) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CitaCreateDto dto)
    {
        var (ok, msg, id) = await _repo.CrearAsync(dto);
        // El SP devuelve el nuevo ID en el campo "Codigo" del mensaje.
        return ok ? CreatedAtAction(nameof(Get), new { id }, new { mensaje = msg, id }) 
                  : ToHttp(id, msg);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] CitaUpdateDto dto)
    {
        var (ok, msg, code) = await _repo.ActualizarAsync(id, dto);
        return ok ? Ok(new { mensaje = msg })
                  : ToHttp(code, msg);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, msg, code) = await _repo.CancelarAsync(id);
        return ok ? Ok(new { mensaje = msg })
                  : ToHttp(code, msg);
    }

    private ObjectResult ToHttp(int? codigo, string mensaje) => codigo switch
    {
        404 => NotFound(new { mensaje }),
        409 => Conflict(new { mensaje }),
        500 => StatusCode(500, new { mensaje }),
        _   => BadRequest(new { mensaje })
    };
}