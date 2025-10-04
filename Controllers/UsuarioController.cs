using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Usuario;

[ApiController]
[Route("api/[controller]")]
[Authorize] // si usas JWT
public sealed class UsuarioController : ControllerBase
{
    private readonly UsuarioRepo _repo;
    public UsuarioController(UsuarioRepo repo) => _repo = repo;

    [HttpGet] // activos
    public async Task<ActionResult<IEnumerable<UsuarioListDto>>> GetActivos()
        => Ok(await _repo.ListarActivosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioDetailDto>> Get(int id)
        => (await _repo.ObtenerAsync(id)) is { } x ? Ok(x) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] UsuarioCreateDto dto)
    {
        var (ok, msg, nuevoId) = await _repo.CrearAsync(dto);
        return ok
            ? CreatedAtAction(nameof(Get), new { id = nuevoId }, new { id = nuevoId, mensaje = msg })
            : BadRequest(new { mensaje = msg });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] UsuarioUpdateDto dto)
    {
        var (ok, msg) = await _repo.ActualizarAsync(id, dto);
        return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, msg) = await _repo.DesactivarAsync(id);
        return ok ? Ok(new { mensaje = msg }) : BadRequest(new { mensaje = msg });
    }
}