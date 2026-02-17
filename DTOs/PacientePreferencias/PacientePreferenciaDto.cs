namespace DTOs.PacientePreferencias;
public sealed record PacientePreferenciaDto(
    int PacienteId,
    int PreferenciaId,
    string Nombre, // Mapea a pc.nombre as Nombre
    string? Nota,
    bool Estado
);