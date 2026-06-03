using System.Security.Cryptography;
using System.Text;

namespace AppOdontologia.Services;

public static class RefreshTokenHelper
{
    /// <summary>
    /// Genera un token opaco de 32 bytes aleatorios codificado en Base64.
    /// Este valor se envía al cliente (44 chars).
    /// </summary>
    public static string GenerarToken()
    {
        var bytes = new byte[32];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Hashea el token con SHA-256 para almacenarlo en BD.
    /// Retorna 64 chars hex lowercase.
    /// </summary>
    public static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash).ToLower();
    }
}
