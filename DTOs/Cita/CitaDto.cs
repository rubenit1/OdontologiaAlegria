// DTOs/Cita/CitaDto.cs

namespace DTOs.Cita
{
    public class CitaDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public string? NombrePaciente { get; set; }
        public int OdontologoId { get; set; }
        public string? NombreOdontologo { get; set; }
        public int SedeId { get; set; }
        public string? NombreSede { get; set; }
        public int ConsultorioId { get; set; }
        public string? NombreConsultorio { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraFin { get; set; }
        public int? MotivoId { get; set; }
        public int EstadoId { get; set; }
        public string? EstadoCita { get; set; }
        public string? Notas { get; set; }
        public string? GcalEventId { get; set; }
        public string? EstadoSeguimiento { get; set; }
        public string? NotasSeguimiento { get; set; }
    }
}
