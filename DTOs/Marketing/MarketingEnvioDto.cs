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
