namespace DTOs.PlanTratamiento;

public sealed record PlanTratamientoDto(
    int Id,
    int PacienteId,
    string NombrePaciente,
    int CreadoPorUsuarioId,
    string NombreUsuarioCreador,
    DateTime FechaCreacion,
    bool Estado,
    string EstadoDescripcion,
    DateTime? ValidezHasta,
    string? Notas
);
