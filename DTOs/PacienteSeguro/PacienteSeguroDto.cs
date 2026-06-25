namespace DTOs.PacienteSeguro;

public sealed record PacienteSeguroDto(
    int Id,
    int PacienteId,
    int AseguradoraId,
    string AseguradoraNombre,
    string NumeroPoliza,
    string TitularPoliza,
    bool Estado
);
