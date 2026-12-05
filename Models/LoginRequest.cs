namespace AppOdontologia.Models
{
    public class LoginRequest
    {
        public string UsuarioNombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        // P22 (S-065): comprobantes de dispositivo de confianza que guarda el navegador.
        // Opcional: el frontend viejo no lo manda. Solo se miran los primeros 5.
        public List<string>? Dispositivos { get; set; }
    }
}
