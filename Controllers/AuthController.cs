using AppOdontologia.Models;
using AppOdontologia.Repositories;
using AppOdontologia.Services;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace AppOdontologia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly RefreshTokenRepo _refreshRepo;
        private readonly IConfiguration _cfg;

        // Hash dummy BCrypt (work factor 12) para anti-timing attack cuando el usuario no existe
        private const string DummyHash = "$2a$12$WNuGpFIl9FUm2rq.f7OiPuH6JlhTm7.d8zCRDW5N1DqgqE7G2OmWy";

        public AuthController(JwtService jwtService, RefreshTokenRepo refreshRepo, IConfiguration cfg)
        {
            _jwtService = jwtService;
            _refreshRepo = refreshRepo;
            _cfg = cfg;
        }

        // ──────────────────────────────────────────────────────────
        // POST /api/auth/login
        // ──────────────────────────────────────────────────────────
        [HttpPost("login")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.UsuarioNombre) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { error = "Solicitud inválida." });

            try
            {
                var cs = _cfg.GetConnectionString("DefaultConnection");
                using var con = new SqlConnection(cs);

                var usuario = await con.QuerySingleOrDefaultAsync<Usuario>(
                    "dbo.sp_auth_login",
                    new { UsuarioNombre = request.UsuarioNombre },
                    commandType: CommandType.StoredProcedure
                );

                // Anti-timing: si el usuario no existe, verificar contra hash dummy
                if (usuario is null)
                {
                    BCrypt.Net.BCrypt.Verify(request.Password, DummyHash);
                    return Unauthorized(new { error = "Credenciales inválidas." });
                }

                // Verificar lockout
                if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta.Value > DateTime.UtcNow)
                {
                    var restante = (int)(usuario.BloqueadoHasta.Value - DateTime.UtcNow).TotalMinutes + 1;
                    return StatusCode(StatusCodes.Status429TooManyRequests,
                        new { error = $"Cuenta bloqueada temporalmente. Intenta en {restante} minuto(s)." });
                }

                // Verificar password
                if (!BCrypt.Net.BCrypt.Verify(request.Password, usuario.Password))
                {
                    // Incrementar intentos fallidos y bloquear si llega a 5
                    await con.ExecuteAsync("""
                        UPDATE dbo.usuario
                        SET intentos_fallidos = intentos_fallidos + 1,
                            bloqueado_hasta = CASE
                                WHEN intentos_fallidos + 1 >= 5
                                THEN DATEADD(MINUTE, 15, GETUTCDATE())
                                ELSE NULL
                            END
                        WHERE id = @Id
                        """, new { Id = usuario.Id });

                    return Unauthorized(new { error = "Credenciales inválidas." });
                }

                // Login exitoso: resetear intentos
                await con.ExecuteAsync("""
                    UPDATE dbo.usuario
                    SET intentos_fallidos = 0,
                        bloqueado_hasta   = NULL
                    WHERE id = @Id
                    """, new { Id = usuario.Id });

                // Generar access token (15 min) + refresh token (7 días)
                var (accessToken, _) = _jwtService.GenerarToken(usuario);
                var rawRefresh = RefreshTokenHelper.GenerarToken();
                var refreshHash = RefreshTokenHelper.HashToken(rawRefresh);
                var refreshExpiry = DateTime.UtcNow.AddDays(7);

                await _refreshRepo.GuardarAsync(usuario.Id, refreshHash, refreshExpiry);

                return Ok(new
                {
                    token = accessToken,
                    refreshToken = rawRefresh,
                    expiresIn = 900
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Error interno." });
            }
        }

        // ──────────────────────────────────────────────────────────
        // POST /api/auth/refresh
        // ──────────────────────────────────────────────────────────
        [HttpPost("refresh")]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(new { error = "Refresh token requerido." });

            try
            {
                var tokenHash = RefreshTokenHelper.HashToken(request.RefreshToken);
                var usuarioId = await _refreshRepo.ValidarYObtenerUsuarioAsync(tokenHash);

                if (usuarioId is null)
                    return Unauthorized(new { error = "Refresh token inválido o expirado." });

                // Revocar el token anterior (rotación)
                await _refreshRepo.RevocarAsync(tokenHash);

                // Obtener datos del usuario para generar nuevo access token
                var cs = _cfg.GetConnectionString("DefaultConnection");
                using var con = new SqlConnection(cs);

                var usuario = await con.QuerySingleOrDefaultAsync<Usuario>(
                    "SELECT u.id, u.nombre_usuario AS UsuarioNombre, u.password_hash AS [Password], r.nombre AS Rol " +
                    "FROM dbo.usuario u " +
                    "INNER JOIN dbo.rol r ON r.id = u.rol_id " +
                    "WHERE u.id = @Id AND u.estado = 1",
                    new { Id = usuarioId.Value }
                );

                if (usuario is null)
                    return Unauthorized(new { error = "Usuario no encontrado." });

                var (accessToken, _) = _jwtService.GenerarToken(usuario);
                var rawRefresh = RefreshTokenHelper.GenerarToken();
                var refreshHash = RefreshTokenHelper.HashToken(rawRefresh);
                var refreshExpiry = DateTime.UtcNow.AddDays(7);

                await _refreshRepo.GuardarAsync(usuario.Id, refreshHash, refreshExpiry);

                return Ok(new
                {
                    token = accessToken,
                    refreshToken = rawRefresh,
                    expiresIn = 900
                });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Error interno." });
            }
        }

        // ──────────────────────────────────────────────────────────
        // POST /api/auth/logout
        // ──────────────────────────────────────────────────────────
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(new { error = "Refresh token requerido." });

            var tokenHash = RefreshTokenHelper.HashToken(request.RefreshToken);
            await _refreshRepo.RevocarAsync(tokenHash);
            return NoContent();
        }

        // ──────────────────────────────────────────────────────────
        // PUT /api/auth/password
        // ──────────────────────────────────────────────────────────
        [HttpPut("password")]
        [Authorize]
        public async Task<IActionResult> CambiarPassword([FromBody] ChangePasswordRequest request)
        {
            if (request is null
                || string.IsNullOrWhiteSpace(request.PasswordActual)
                || string.IsNullOrWhiteSpace(request.PasswordNuevo))
                return BadRequest(new { error = "Datos incompletos." });

            // Validar complejidad del nuevo password
            if (!EsPasswordValido(request.PasswordNuevo))
                return BadRequest(new { error = "El nuevo password debe tener mínimo 8 caracteres, una mayúscula, un número y un carácter especial." });

            // Obtener usuarioId del JWT
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var usuarioId))
                return Unauthorized(new { error = "Token inválido." });

            try
            {
                var cs = _cfg.GetConnectionString("DefaultConnection");
                using var con = new SqlConnection(cs);

                // Obtener datos del usuario (incluyendo hash actual)
                var usuario = await con.QuerySingleOrDefaultAsync<Usuario>(
                    "SELECT u.id, u.nombre_usuario AS UsuarioNombre, u.password_hash AS [Password], r.nombre AS Rol " +
                    "FROM dbo.usuario u " +
                    "INNER JOIN dbo.rol r ON r.id = u.rol_id " +
                    "WHERE u.id = @Id AND u.estado = 1",
                    new { Id = usuarioId }
                );

                if (usuario is null)
                    return Unauthorized(new { error = "Usuario no encontrado." });

                // Verificar password actual
                if (!BCrypt.Net.BCrypt.Verify(request.PasswordActual, usuario.Password))
                    return Unauthorized(new { error = "Password actual incorrecto." });

                // Hashear nuevo password (work factor 12)
                var nuevoHash = BCrypt.Net.BCrypt.HashPassword(request.PasswordNuevo, workFactor: 12);

                await con.ExecuteAsync(
                    "UPDATE dbo.usuario SET password_hash = @NuevoHash WHERE id = @Id",
                    new { NuevoHash = nuevoHash, Id = usuarioId }
                );

                // Revocar todos los refresh tokens (fuerza re-login en otros dispositivos)
                await _refreshRepo.RevocarTodosDeUsuarioAsync(usuarioId);

                return Ok(new { message = "Password actualizado exitosamente." });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Error interno." });
            }
        }

        // ──────────────────────────────────────────────────────────
        // HELPERS
        // ──────────────────────────────────────────────────────────
        private static bool EsPasswordValido(string password)
        {
            if (password.Length < 8) return false;
            if (!password.Any(char.IsUpper)) return false;
            if (!password.Any(char.IsDigit)) return false;
            if (!password.Any(c => !char.IsLetterOrDigit(c))) return false;
            return true;
        }
    }

    // ──────────────────────────────────────────────────────────
    // DTOs locales
    // ──────────────────────────────────────────────────────────
    public sealed class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
    }

    public sealed class ChangePasswordRequest
    {
        public string PasswordActual { get; set; } = string.Empty;
        public string PasswordNuevo { get; set; } = string.Empty;
    }
}
