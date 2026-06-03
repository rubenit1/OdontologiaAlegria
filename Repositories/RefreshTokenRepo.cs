using Dapper;
using System.Data;

namespace AppOdontologia.Repositories;

public sealed class RefreshTokenRepo
{
    private readonly IDbConnection _db;

    public RefreshTokenRepo(IDbConnection db)
    {
        _db = db;
    }

    /// <summary>
    /// Guarda un nuevo refresh token (ya hasheado) para el usuario.
    /// </summary>
    public async Task GuardarAsync(int usuarioId, string tokenHash, DateTime expiraEn)
    {
        const string sql = """
            INSERT INTO dbo.refresh_token (usuario_id, token_hash, expira_en)
            VALUES (@UsuarioId, @TokenHash, @ExpiraEn)
            """;
        await _db.ExecuteAsync(sql, new { UsuarioId = usuarioId, TokenHash = tokenHash, ExpiraEn = expiraEn });
    }

    /// <summary>
    /// Valida el hash y retorna el usuarioId si el token es válido, no expirado y no revocado.
    /// </summary>
    public async Task<int?> ValidarYObtenerUsuarioAsync(string tokenHash)
    {
        const string sql = """
            SELECT usuario_id
            FROM dbo.refresh_token
            WHERE token_hash = @TokenHash
              AND revocado = 0
              AND expira_en > GETUTCDATE()
            """;
        var result = await _db.QuerySingleOrDefaultAsync<int?>(sql, new { TokenHash = tokenHash });
        return result;
    }

    /// <summary>
    /// Revoca un refresh token específico por su hash.
    /// </summary>
    public async Task RevocarAsync(string tokenHash)
    {
        const string sql = """
            UPDATE dbo.refresh_token
            SET revocado = 1
            WHERE token_hash = @TokenHash
            """;
        await _db.ExecuteAsync(sql, new { TokenHash = tokenHash });
    }

    /// <summary>
    /// Revoca todos los refresh tokens de un usuario (para cambio de contraseña).
    /// </summary>
    public async Task RevocarTodosDeUsuarioAsync(int usuarioId)
    {
        const string sql = """
            UPDATE dbo.refresh_token
            SET revocado = 1
            WHERE usuario_id = @UsuarioId
            """;
        await _db.ExecuteAsync(sql, new { UsuarioId = usuarioId });
    }
}
