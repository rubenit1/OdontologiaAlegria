using System.ComponentModel.DataAnnotations;

namespace DTOs.PacienteSeguro;

public sealed record PacienteSeguroUpdateDto(
    int? PacienteId,
    int? AseguradoraId,
    [MaxLength(255)] string? NumeroPoliza,
    [MaxLength(255)] string? TitularPoliza,
    bool? Estado
);
