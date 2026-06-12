namespace DTOs.Paciente;

// Solicitud de fusión de expedientes: se conserva uno y se absorbe (y elimina) el otro.
public sealed class FusionarPacienteDto
{
    public int ConservarId { get; set; }
    public int AbsorberId { get; set; }
}
