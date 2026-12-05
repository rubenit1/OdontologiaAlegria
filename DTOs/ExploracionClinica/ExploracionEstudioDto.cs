using System.ComponentModel.DataAnnotations;

namespace DTOs.ExploracionClinica;

/// <summary>
/// Estudio complementario marcado en una exploración (P19, S-021 sin cobro).
/// EnClinica: true = se hace en la clínica, false = orden de referencia, null = sin indicar.
/// </summary>
public sealed class ExploracionEstudioDto
{
    [Range(1, int.MaxValue)]
    public int EstudioComplementarioId { get; set; }
    public bool? EnClinica { get; set; }
    [Range(1, 32)]
    public int Cantidad { get; set; } = 1;
}
