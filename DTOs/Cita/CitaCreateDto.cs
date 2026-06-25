// DTOs/Cita/CitaCreateDto.cs

using System.ComponentModel.DataAnnotations;

namespace DTOs.Cita
{
    public class CitaCreateDto
    {
        [Required] public int PacienteId { get; set; }
        [Required] public int OdontologoId { get; set; }
        [Required] public int SedeId { get; set; }
        [Required] public int ConsultorioId { get; set; }
        [Required] public DateTime FechaHoraInicio { get; set; }
        [Required] public DateTime FechaHoraFin { get; set; }
        [Required] public int MotivoId { get; set; }
        [Required] public int EstadoId { get; set; }
        public int? CreadaPorUsuarioId { get; set; }
        public string? GcalEventId { get; set; }
        public string? Notas { get; set; }
    }
}
