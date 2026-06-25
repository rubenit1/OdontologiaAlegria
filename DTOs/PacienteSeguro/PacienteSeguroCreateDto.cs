using System.ComponentModel.DataAnnotations;

namespace DTOs.PacienteSeguro;

public sealed record PacienteSeguroCreateDto(
    [Required] int PacienteId,
    [Required] int AseguradoraId,
    [Required][MaxLength(255)] string NumeroPoliza,
    [Required][MaxLength(255)] string TitularPoliza,
    bool Estado = true
);
