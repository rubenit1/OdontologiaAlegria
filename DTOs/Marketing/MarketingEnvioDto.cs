// Marketing desactivado por decisión de Rubén (26/11/2026): el módulo no se usará más.
// Se conserva el código sin compilar. Para reactivarlo, definir el símbolo MARKETING en el .csproj.
#if MARKETING
using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace DTOs.Marketing;

public sealed class MarketingEnvioDto
{
    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("pacientes")]
    public List<int> Pacientes { get; set; } = new();

    [JsonPropertyName("bannerUrl")]
    public string? BannerUrl { get; set; }
}
#endif
