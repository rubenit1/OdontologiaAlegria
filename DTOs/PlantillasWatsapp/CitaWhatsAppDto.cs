namespace DTOs.PlantillasWatsapp;
public class CitaWhatsAppDto
{
    public string paciente_nombre { get; set; } = "";
    public string paciente_telefono { get; set; } = "";
    public string? paciente_pais_codigo { get; set; } = "502";
    public string odontologo_nombre { get; set; } = "";
    public DateTime fecha_hora { get; set; }          // viene de fecha_hora_inicio
    public string sede_nombre { get; set; } = "";
    public string sede_ubicacion { get; set; } = "";
}
