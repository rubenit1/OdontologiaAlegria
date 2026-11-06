using System.Security.Claims;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;

namespace API.Helpers;

// Exige que el ROL del usuario tenga asignado el permiso de menú con esa URL
// (tablas Permisos + Roles_Permisos, las mismas que arman el menú). El menú solo
// oculta la pantalla; esto cierra la API para quien no debe ver o cambiar dinero.
//   [RequierePermiso("/inicio/comisiones")]
// Si el usuario tiene cualquiera de las URLs indicadas, pasa.
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class RequierePermisoAttribute : TypeFilterAttribute
{
    public RequierePermisoAttribute(params string[] urls) : base(typeof(RequierePermisoFilter))
        => Arguments = new object[] { urls };
}

public sealed class RequierePermisoFilter : IAsyncAuthorizationFilter
{
    private readonly string[] _urls;
    private readonly string _cs;

    public RequierePermisoFilter(string[] urls, IConfiguration cfg)
    {
        _urls = urls;
        _cs = cfg.GetConnectionString("DefaultConnection")!;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var rol = context.HttpContext.User.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(rol))
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "sesión no válida" });
            return;
        }

        using var conn = new SqlConnection(_cs);
        var tiene = await conn.ExecuteScalarAsync<int>(@"
            SELECT COUNT(*)
            FROM dbo.rol r
            INNER JOIN dbo.Roles_Permisos rp ON rp.RolID = r.id
            INNER JOIN dbo.Permisos p        ON p.Id = rp.PermisosID
            WHERE r.nombre = @rol AND r.estado = 1 AND p.Url IN @urls",
            new { rol, urls = _urls });

        if (tiene == 0)
            context.Result = new ObjectResult(new { mensaje = "no tienes permiso para esta sección" }) { StatusCode = 403 };
    }
}
