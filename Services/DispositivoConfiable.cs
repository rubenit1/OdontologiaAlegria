using System.Globalization;
using System.Security.Cryptography;
using System.Text;

// Comprobante de "dispositivo de confianza" (P22, S-065; patrón "device cookies" de OWASP).
// Al iniciar sesión bien, el navegador recibe "v1.{usuarioId}.{venceUnix}.{firma}".
// Con un comprobante válido para ese usuario, el login no mira el bloqueo de la cuenta:
// quien bloquea la cuenta de otro adivinando contraseñas no deja fuera al dueño en su
// navegador de siempre. No sirve para entrar: sin la contraseña no da nada.
// Clase pura (sin BD); se prueba con tests/Sesion.Check.
public sealed class DispositivoConfiable
{
    public const int MaxComprobantes = 5;
    public const int MaxLargo = 200;
    public static readonly TimeSpan Vigencia = TimeSpan.FromDays(90);

    private const string Version = "v1";
    private readonly byte[] _clave;

    public DispositivoConfiable(byte[] clave)
    {
        if (clave is null || clave.Length < 32)
            throw new ArgumentException("La clave del comprobante de dispositivo debe tener al menos 32 bytes.");
        _clave = clave;
    }

    // Clave propia (Auth:ClaveDispositivo, ≥ 32 caracteres) o, si no hay, derivada de Jwt:Key
    // con una etiqueta propia: así no hace falta configurar nada nuevo en Azure.
    public static byte[] ClaveDesdeConfiguracion(string? clavePropia, string jwtKey)
    {
        if (!string.IsNullOrWhiteSpace(clavePropia) && clavePropia.Length >= 32)
            return Encoding.UTF8.GetBytes(clavePropia);
        using var h = new HMACSHA256(Encoding.UTF8.GetBytes(jwtKey));
        return h.ComputeHash(Encoding.UTF8.GetBytes("alegria-dispositivo-v1"));
    }

    public string Emitir(int usuarioId, DateTimeOffset ahora)
    {
        var vence = ahora.Add(Vigencia).ToUnixTimeSeconds();
        var cuerpo = $"{Version}.{usuarioId.ToString(CultureInfo.InvariantCulture)}.{vence.ToString(CultureInfo.InvariantCulture)}";
        return $"{cuerpo}.{Firmar(cuerpo)}";
    }

    public bool EsValido(string? comprobante, int usuarioId, DateTimeOffset ahora)
    {
        if (string.IsNullOrEmpty(comprobante) || comprobante.Length > MaxLargo) return false;

        var partes = comprobante.Split('.');
        if (partes.Length != 4 || partes[0] != Version) return false;
        if (!int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id != usuarioId) return false;
        if (!long.TryParse(partes[2], NumberStyles.None, CultureInfo.InvariantCulture, out var vence)) return false;
        if (vence <= ahora.ToUnixTimeSeconds()) return false;

        var esperada = Encoding.ASCII.GetBytes(Firmar($"{partes[0]}.{partes[1]}.{partes[2]}"));
        var recibida = Encoding.ASCII.GetBytes(partes[3]);
        return CryptographicOperations.FixedTimeEquals(esperada, recibida);
    }

    // ¿Alguno de los comprobantes que mandó el navegador vale para este usuario? Devuelve ese.
    public string? ElValido(IEnumerable<string>? comprobantes, int usuarioId, DateTimeOffset ahora)
    {
        if (comprobantes is null) return null;
        foreach (var c in comprobantes.Take(MaxComprobantes))
            if (EsValido(c, usuarioId, ahora)) return c;
        return null;
    }

    // Llave para contar fallos por comprobante sin guardar el comprobante.
    public static string LlaveContador(string comprobante) =>
        "disp:" + Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(comprobante)));

    private string Firmar(string cuerpo)
    {
        using var h = new HMACSHA256(_clave);
        var firma = h.ComputeHash(Encoding.ASCII.GetBytes(cuerpo));
        return Convert.ToBase64String(firma).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}
