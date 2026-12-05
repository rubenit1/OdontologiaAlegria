using AppOdontologia.Models;
using AppOdontologia.Repositories;
using AppOdontologia.Services;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Security.Claims;
using System.Security.Cryptography;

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

        private readonly DispositivoConfiable _dispositivo;
        private readonly IMemoryCache _cache;
        private readonly ColaRestablecerContrasena _colaRestablecer;

        // P22 (S-065): fallos por comprobante de dispositivo antes de bloquearlo, y por cuánto.
        private const int FallosPorDispositivo = 5;
        private static readonly TimeSpan BloqueoDispositivo = TimeSpan.FromMinutes(15);

        public AuthController(JwtService jwtService, RefreshTokenRepo refreshRepo, IConfiguration cfg,
            DispositivoConfiable dispositivo, IMemoryCache cache, ColaRestablecerContrasena colaRestablecer)
        {
            _jwtService = jwtService;
            _refreshRepo = refreshRepo;
            _cfg = cfg;
            _dispositivo = dispositivo;
            _cache = cache;
            _colaRestablecer = colaRestablecer;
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

                // P22 (S-065): con un comprobante de dispositivo válido para este usuario no se
                // mira el bloqueo de la cuenta (que cualquiera puede disparar). Los fallos se
                // cuentan por comprobante, en memoria, y no suben el contador de la cuenta.
                var comprobante = _dispositivo.ElValido(request.Dispositivos, usuario.Id, DateTimeOffset.UtcNow);
                if (comprobante is not null)
                    return await LoginConDispositivo(con, usuario, request.Password, comprobante);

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
                    // Incrementar intentos fallidos y bloquear si llega a 5.
                    // Si el bloqueo anterior ya venció, el conteo empieza de nuevo (P15):
                    // antes, un solo fallo tras el bloqueo volvía a bloquear 15 minutos.
                    await con.ExecuteAsync("""
                        UPDATE dbo.usuario
                        SET intentos_fallidos = CASE WHEN bloqueado_hasta IS NOT NULL AND bloqueado_hasta <= GETUTCDATE()
                                                     THEN 1 ELSE intentos_fallidos + 1 END,
                            bloqueado_hasta   = CASE WHEN (CASE WHEN bloqueado_hasta IS NOT NULL AND bloqueado_hasta <= GETUTCDATE()
                                                               THEN 1 ELSE intentos_fallidos + 1 END) >= 5
                                                     THEN DATEADD(MINUTE, 15, GETUTCDATE()) ELSE NULL END
                        WHERE id = @Id
                        """, new { Id = usuario.Id });

                    return Unauthorized(new { error = "Credenciales inválidas." });
                }

                return await LoginCorrecto(con, usuario);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Error interno." });
            }
        }

        // P22 (S-065): login desde un dispositivo de confianza.
        private async Task<IActionResult> LoginConDispositivo(SqlConnection con, Usuario usuario, string password, string comprobante)
        {
            var llave = DispositivoConfiable.LlaveContador(comprobante);
            var estado = _cache.Get<FallosDispositivo>(llave);

            if (estado?.BloqueadoHasta is { } hasta && hasta > DateTimeOffset.UtcNow)
            {
                var restante = (int)(hasta - DateTimeOffset.UtcNow).TotalMinutes + 1;
                return StatusCode(StatusCodes.Status429TooManyRequests,
                    new { error = $"Cuenta bloqueada temporalmente. Intenta en {restante} minuto(s)." });
            }

            if (!BCrypt.Net.BCrypt.Verify(password, usuario.Password))
            {
                var fallos = (estado?.BloqueadoHasta is not null ? 0 : estado?.Fallos ?? 0) + 1;
                var nuevo = fallos >= FallosPorDispositivo
                    ? new FallosDispositivo(fallos, DateTimeOffset.UtcNow.Add(BloqueoDispositivo))
                    : new FallosDispositivo(fallos, null);
                _cache.Set(llave, nuevo, BloqueoDispositivo);
                return Unauthorized(new { error = "Credenciales inválidas." });
            }

            _cache.Remove(llave);
            return await LoginCorrecto(con, usuario);
        }

        // Login exitoso: resetear intentos de la cuenta, emitir tokens y un comprobante de dispositivo nuevo.
        private async Task<IActionResult> LoginCorrecto(SqlConnection con, Usuario usuario)
        {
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
                expiresIn = 900,
                dispositivo = _dispositivo.Emitir(usuario.Id, DateTimeOffset.UtcNow)   // P22 (S-065)
            });
        }

        private sealed record FallosDispositivo(int Fallos, DateTimeOffset? BloqueadoHasta);

        // ──────────────────────────────────────────────────────────
        // POST /api/auth/refresh
        // ──────────────────────────────────────────────────────────
        [HttpPost("refresh")]
        [EnableRateLimiting("refresh")]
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
        // POST /api/auth/forgot-password
        // ──────────────────────────────────────────────────────────
        [HttpPost("forgot-password")]
        [EnableRateLimiting("forgot")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Email))
                return BadRequest(new { error = "Correo requerido." });

            // P22 (S-070): no se toca la BD ni el correo aquí. El pedido va a una cola y lo
            // procesa RestablecerContrasenaBackgroundService (con tope por cuenta y hora).
            // Así la respuesta es la misma, y tarda lo mismo, exista o no el correo.
            var correo = request.Email.Trim().ToLowerInvariant();
            if (correo.Length <= 254)
                _colaRestablecer.Encolar(correo);

            return Ok(new { message = "Si el correo existe en el sistema, recibirás un enlace para restablecer tu contraseña." });
        }

        // ──────────────────────────────────────────────────────────
        // POST /api/auth/reset-password
        // ──────────────────────────────────────────────────────────
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Token) || string.IsNullOrWhiteSpace(request?.NuevoPassword))
                return BadRequest(new { error = "Datos incompletos." });

            if (!EsPasswordValido(request.NuevoPassword))
                return BadRequest(new { error = "La contraseña debe tener mínimo 8 caracteres, una mayúscula, un número y un carácter especial." });

            try
            {
                var cs = _cfg.GetConnectionString("DefaultConnection");
                using var con = new SqlConnection(cs);

                var prt = await con.QuerySingleOrDefaultAsync<(int Id, int UsuarioId, DateTime ExpiraEn, bool Usado)>(
                    "SELECT Id, UsuarioId, ExpiraEn, Usado FROM dbo.password_reset_tokens WHERE Token = @Token",
                    new { Token = request.Token });

                if (prt.Id == 0)
                    return BadRequest(new { error = "El enlace no es válido." });

                if (prt.Usado)
                    return BadRequest(new { error = "Este enlace ya fue utilizado." });

                if (prt.ExpiraEn < DateTime.UtcNow)
                    return BadRequest(new { error = "El enlace ha expirado. Solicitá uno nuevo." });

                var nuevoHash = BCrypt.Net.BCrypt.HashPassword(request.NuevoPassword, workFactor: 12);

                await con.OpenAsync();   // BeginTransaction exige la conexión abierta (P15)
                using var tx = con.BeginTransaction();
                await con.ExecuteAsync(
                    // Al restablecer: desbloquea la cuenta y cierra todas las sesiones abiertas,
                    // como CambiarPassword; si no, quien robó la cuenta sigue dentro (P15, revisión I-1).
                    """
                    UPDATE dbo.usuario
                    SET password_hash = @Hash, intentos_fallidos = 0, bloqueado_hasta = NULL
                    WHERE id = @Id;
                    UPDATE dbo.refresh_token SET revocado = 1 WHERE usuario_id = @Id;
                    """,
                    new { Hash = nuevoHash, Id = prt.UsuarioId }, tx);
                await con.ExecuteAsync(
                    "UPDATE dbo.password_reset_tokens SET Usado = 1 WHERE Id = @Id",
                    new { Id = prt.Id }, tx);
                tx.Commit();

                return Ok(new { message = "Contraseña actualizada. Ya podés iniciar sesión." });
            }
            catch
            {
                return StatusCode(500, new { error = "Error interno. Intentá de nuevo." });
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

    public sealed class ForgotPasswordRequest
    {
        public string Email { get; set; } = string.Empty;
    }

    public sealed class ResetPasswordRequest
    {
        public string Token { get; set; } = string.Empty;
        public string NuevoPassword { get; set; } = string.Empty;
    }
}
