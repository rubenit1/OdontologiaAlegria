// Marketing desactivado por decisión de Rubén (26/11/2026): el módulo no se usará más.
// Se conserva el código sin compilar. Para reactivarlo, definir el símbolo MARKETING en el .csproj.
#if MARKETING
namespace DTOs.Marketing;

public sealed class MarketingAudienciaDto
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Genero { get; set; } = string.Empty;
    public string EstadoCivil { get; set; } = string.Empty;
    public bool TieneHijos { get; set; }
}
#endif
