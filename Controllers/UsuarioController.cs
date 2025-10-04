using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.Usuario;

[ApiController]
[Route("api/usuarios")]
[Authorize]
public sealed class UsuariosController : ControllerBase
{
    private readonly UsuarioRepo _repo;
    public UsuariosController(UsuarioRepo repo) => _repo = repo;

    // Helper para mapear el código de error/negocio del SP al resultado HTTP
    private ObjectResult ToHttp(int? codigo, string mensaje) => codigo switch
    {
        // 404 Not Found: El recurso no existe
        404 => NotFound(new { mensaje }),

        // 409 Conflict: Error de negocio (ej. Nombre de usuario/Email duplicado)
        409 => Conflict(new { mensaje }),

        // 500 Internal Server Error: Error inesperado de SQL/servidor
        500 => StatusCode(500, new { mensaje }),

        // Por defecto: 400 Bad Request
        _ => BadRequest(new { mensaje })
    };

    // R: GET /api/usuarios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UsuarioListDto>>> Get()
        => Ok(await _repo.ListarActivosAsync());

    // I: GET /api/usuarios/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioDetailDto>> Get(int id)
        // Usa el patrón C# para devolver 404 si es nulo
        => (await _repo.ObtenerAsync(id)) is { } x ? Ok(x) : NotFound();

    // C: POST /api/usuarios
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] UsuarioCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (ok, msg, idOrCode) = await _repo.CrearAsync(dto);

        if (ok && idOrCode.HasValue)
        {
            // ÉXITO: 201 Created. idOrCode es el nuevo ID. Se obtiene y devuelve el detalle.
            var nuevoUsuario = await _repo.ObtenerAsync(idOrCode.Value);
            return CreatedAtAction(nameof(Get), new { id = idOrCode.Value }, nuevoUsuario);
        }

        // FALLO: idOrCode es el código de error.
        return ToHttp(idOrCode, msg);
    }

    // U: PUT /api/usuarios/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] UsuarioUpdateDto dto)
    {
        var (ok, msg, code) = await _repo.ActualizarAsync(id, dto);

        // Actualización exitosa: 204 No Content
        return ok ? NoContent() : ToHttp(code, msg);
    }

    // D: DELETE /api/usuarios/{id} (Desactivación Lógica)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (ok, msg, code) = await _repo.DesactivarAsync(id);

        // Desactivación exitosa: 204 No Content
        return ok ? NoContent() : ToHttp(code, msg);
    }
}