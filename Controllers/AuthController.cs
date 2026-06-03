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

        public AuthController(JwtService jwtService, IConfiguration cfg)
        {
            _jwtService = jwtService;
            _cfg = cfg;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.UsuarioNombre) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Solicitud inválida.");

            try
            {
                var cs = _cfg.GetConnectionString("DefaultConnection");
                using var con = new SqlConnection(cs);

                // El SP devuelve el usuario por nombre/email (sin comparar password en SQL)
                var usuario = await con.QuerySingleOrDefaultAsync<Usuario>(
                    "dbo.sp_auth_login",
                    new { UsuarioNombre = request.UsuarioNombre },
                    commandType: CommandType.StoredProcedure
                );

                // Verificación BCrypt en C# — el SP solo filtra por nombre/estado
                if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.Password))
                    return Unauthorized("Credenciales inválidas");

                var token = _jwtService.GenerarToken(usuario);
                return Ok(new { Token = token });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error interno.");
            }
        }
    }
}
