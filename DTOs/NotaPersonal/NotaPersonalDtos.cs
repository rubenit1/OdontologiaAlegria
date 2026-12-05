using System.ComponentModel.DataAnnotations;

namespace DTOs.NotaPersonal;

public class NotaPersonalDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string Texto { get; set; } = "";
    public int CreadaPorUsuarioId { get; set; }
    public string CreadaPor { get; set; } = "";
    public DateTime FechaCreacion { get; set; }
}

public class NotaPersonalCreateDto
{
    [Required, Range(1, int.MaxValue)]
    public int PacienteId { get; set; }

    [Required(ErrorMessage = "escriba la nota")]
    [StringLength(1000, ErrorMessage = "la nota admite hasta 1000 caracteres")]
    public string Texto { get; set; } = "";
}
