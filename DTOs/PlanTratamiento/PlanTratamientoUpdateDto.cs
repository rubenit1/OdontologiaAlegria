namespace DTOs.PlanTratamiento;
public sealed record PlanTratamientoUpdateDto(
    int? PacienteId,
    bool? Estado,
    DateTime? ValidezHasta,
    string? Notas
);
