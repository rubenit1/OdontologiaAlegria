using System.ComponentModel.DataAnnotations;

namespace DTOs.DentalAI;

public class IAFeedbackCreateDto
{
    [Required]
    public int RadiografiaId { get; set; }

    [Required]
    public string ClaseModelo { get; set; } = "";

    [Range(0, 100)]
    public double Confianza { get; set; }

    public int? BboxX1 { get; set; }
    public int? BboxY1 { get; set; }
    public int? BboxX2 { get; set; }
    public int? BboxY2 { get; set; }

    // CORRECTO | FALSO_POSITIVO | CORREGIDO
    [Required]
    public string Veredicto { get; set; } = "";

    // Solo cuando Veredicto == CORREGIDO
    public string? ClaseReal { get; set; }
}

public class IAFeedbackStatsDto
{
    public int Total { get; set; }
    public int Correctos { get; set; }
    public int FalsosPositivos { get; set; }
    public int Corregidos { get; set; }
    public double TasaAciertoPct { get; set; }
}
