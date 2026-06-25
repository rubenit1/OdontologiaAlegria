// DTOs/Cita/CitaUpdateDto.cs

namespace DTOs.Cita
{
    public class CitaUpdateDto
    {
        public int? PacienteId { get; set; }
        public int? OdontologoId { get; set; }
        public int? SedeId { get; set; }
        public int? ConsultorioId { get; set; }
        public DateTime? FechaHoraInicio { get; set; }
        public DateTime? FechaHoraFin { get; set; }
        public int? MotivoId { get; set; }
        public int? EstadoId { get; set; }
        public string? GcalEventId { get; set; }
        public string? Notas { get; set; }
    }
}
