using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DTOs.RolPermisos;

[ApiController]
[Route("api/roles")]
[Authorize] // opcional pero recomendado
public sealed class RolesPermisosController : ControllerBase
{
    private readonly RolesPermisosRepo _repo;
    public RolesPermisosController(RolesPermisosRepo repo) => _repo = repo;

    // PUT existente: sincronizar por rolId
    [HttpPut("{rolId:int}/permisos")]
    public async Task<IActionResult> Put(int rolId, [FromBody] PermisosRequest body)
    {
        var dto = new RolPermisosUpdateDto
        {
            RolId = rolId,
            PermisosIds = (body?.PermisosIds ?? new List<int>()).Distinct().ToArray()
        };

        var (ok, msg, code) = await _repo.SincronizarAsync(dto);
        return ok ? Ok(new { mensaje = msg, codigo = code ?? 200 })
                  : ToHttp(code, msg);
    }

    // GET nuevo: permisos por nombre de rol
    [HttpGet("{rolNombre}/permisos")]
    public async Task<IActionResult> GetByRolNombre(string rolNombre)
    {
        if (string.IsNullOrWhiteSpace(rolNombre))
            return BadRequest(new { mensaje = "El nombre del rol es requerido." });

        var permisos = (await _repo.ObtenerPermisosPorNombreRolAsync(rolNombre)).ToList();

        if (!permisos.Any())
            return NotFound(new { mensaje = $"No se encontraron permisos para el rol '{rolNombre}'." });

        return Ok(permisos);
    }

    private ObjectResult ToHttp(int? codigo, string mensaje) => codigo switch
    {
        404 => NotFound(new { mensaje }),
        409 => Conflict(new { mensaje }),
        500 => StatusCode(500, new { mensaje }),
        _   => BadRequest(new { mensaje })
    };
}