using System.Threading.Channels;

// P22 (S-070). "Olvidé mi contraseña" solo deja el correo aquí y responde en seguida:
// así el tiempo de respuesta es el mismo exista o no el correo. El trabajo lo hace
// RestablecerContrasenaBackgroundService. Vive en memoria: si la API se reinicia con
// correos pendientes, esos no salen y el usuario vuelve a pedirlo.
public sealed class ColaRestablecerContrasena
{
    private readonly Channel<string> _canal = Channel.CreateBounded<string>(
        new BoundedChannelOptions(200)
        {
            // Wait + TryWrite: si está llena, TryWrite devuelve false (con DropWrite devolvería true).
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true
        });

    // false si la cola está llena (el correo se descarta; la respuesta al usuario es la misma).
    public bool Encolar(string correoNormalizado) => _canal.Writer.TryWrite(correoNormalizado);

    public ChannelReader<string> Lector => _canal.Reader;
}
