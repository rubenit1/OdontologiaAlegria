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
