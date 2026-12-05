using System.Security.Cryptography;
using Dapper;
using Microsoft.Data.SqlClient;

// P22 (S-070). Tope de correos de restablecer por cuenta y hora (RateLimits:ForgotPorCuentaHora).
public sealed record LimiteRestablecer(int PorCuentaHora);

// P22 (S-070). Procesa los pedidos de "Olvidé mi contraseña" fuera de la petición:
// busca el usuario, aplica el tope por cuenta, crea el token y manda el correo.
// Nunca escribe en el log el correo ni el token; solo el id del usuario.
public sealed class RestablecerContrasenaBackgroundService : BackgroundService
{
    private readonly ColaRestablecerContrasena _cola;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _cfg;
    private readonly LimiteRestablecer _limite;
    private readonly ILogger<RestablecerContrasenaBackgroundService> _logger;

    public RestablecerContrasenaBackgroundService(
        ColaRestablecerContrasena cola,
        IServiceScopeFactory scopeFactory,
        IConfiguration cfg,
        LimiteRestablecer limite,
        ILogger<RestablecerContrasenaBackgroundService> logger)
    {
        _cola = cola;
        _scopeFactory = scopeFactory;
        _cfg = cfg;
        _limite = limite;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        try
        {
            await foreach (var correo in _cola.Lector.ReadAllAsync(ct))
            {
                try
                {
                    await ProcesarAsync(correo, ct);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Sin el mensaje de la excepción: el de SMTP puede traer la dirección.
                    _logger.LogError("Restablecer contraseña: falló un pedido ({Tipo}).", ex.GetType().Name);
                }
            }
        }
        catch (OperationCanceledException) { /* la API se está deteniendo */ }
    }

    private async Task ProcesarAsync(string correo, CancellationToken ct)
    {
        using var con = new SqlConnection(_cfg.GetConnectionString("DefaultConnection"));

        var usuario = await con.QuerySingleOrDefaultAsync<(int Id, string Nombre)>(
            "SELECT id, nombre_usuario FROM dbo.usuario WHERE email = @Email AND estado = 1",
            new { Email = correo });
        if (usuario.Id <= 0) return;   // no existe: nada que hacer

        var recientes = await con.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM dbo.password_reset_tokens WHERE UsuarioId = @Id AND CreadoEn >= DATEADD(HOUR, -1, GETUTCDATE())",
            new { Id = usuario.Id });
        if (recientes >= _limite.PorCuentaHora)
        {
            _logger.LogInformation("Restablecer contraseña: usuario {UsuarioId} alcanzó el tope de {Tope} por hora; no se envía.",
                usuario.Id, _limite.PorCuentaHora);
            return;
        }

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLower();
        await con.ExecuteAsync(
            "INSERT INTO dbo.password_reset_tokens (UsuarioId, Token, ExpiraEn) VALUES (@UsuarioId, @Token, @ExpiraEn)",
            new { UsuarioId = usuario.Id, Token = token, ExpiraEn = DateTime.UtcNow.AddHours(1) });

        var frontendUrl = _cfg["App:FrontendUrl"] ?? "http://localhost:4200";
        var resetUrl = $"{frontendUrl}/#/auth/reset-password?token={token}";

        using var scope = _scopeFactory.CreateScope();
        var mail = scope.ServiceProvider.GetRequiredService<MailService>();
        try
        {
            await mail.SendPasswordResetAsync(correo, usuario.Nombre, resetUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError("Restablecer contraseña: no se pudo enviar el correo al usuario {UsuarioId} ({Tipo}).",
                usuario.Id, ex.GetType().Name);
        }
    }
}
