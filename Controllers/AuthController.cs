using AppOdontologia.Models;
using AppOdontologia.Services;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AppOdontologia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly IConfiguration _cfg;
        private readonly List<Usuario> _usuarios;

        public AuthController(JwtService jwtService, IConfiguration cfg)
        {
            _jwtService = jwtService;
            _cfg = cfg;

            // Hash BCrypt leído desde configuración — nunca credenciales en texto plano en código fuente
            var adminHash = cfg["Auth:AdminPasswordHash"];
            _usuarios = string.IsNullOrEmpty(adminHash)
                ? new List<Usuario>()
                : new List<Usuario>
                {
                    new Usuario { Id = 1, UsuarioNombre = "Usuario1", Password = adminHash, Rol = "Administrador" }
                };
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.UsuarioNombre) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Solicitud inválida.");

            // 1) Intento con la lista en memoria — comparación con BCrypt
            var usuario = _usuarios.SingleOrDefault(u =>
                u.UsuarioNombre.Equals(request.UsuarioNombre, StringComparison.OrdinalIgnoreCase)
                && BCrypt.Net.BCrypt.Verify(request.Password, u.Password));

            // 2) Si no está en memoria, consultamos la BD mediante el SP
            if (usuario is null)
            {
                try
                {
                    var cs = _cfg.GetConnectionString("DefaultConnection");
                    using var con = new SqlConnection(cs);

                    usuario = await con.QuerySingleOrDefaultAsync<Usuario>(
                        "dbo.sp_auth_login",
                        new
                        {
                            UsuarioNombre = request.UsuarioNombre,
                            Password = request.Password
                        },
                        commandType: CommandType.StoredProcedure
                    );
                }
                catch
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Error interno.");
                }
            }

            // 3) Generar token si hay usuario
            if (usuario != null)
            {
                var token = _jwtService.GenerarToken(usuario);
                return Ok(new { Token = token });
            }

            return Unauthorized("Credenciales inválidas");
        }
    }
}
