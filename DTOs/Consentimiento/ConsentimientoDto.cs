namespace DTOs.Consentimiento;

public class ConsentimientoTipoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string TextoLegal { get; set; } = "";
}

public class ConsentimientoDto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public string PacienteNombre { get; set; } = "";
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "";
    public int TipoId { get; set; }
    public string TipoNombre { get; set; } = "";
    public int? CitaId { get; set; }
    public DateTime Fecha { get; set; }
    public string? Observaciones { get; set; }
    public string Estado { get; set; } = "FIRMADO";
    public string FirmaBase64 { get; set; } = "";
}

public class ConsentimientoCreateDto
{
    public int PacienteId { get; set; }
    public int OdontologoId { get; set; }
    public int TipoId { get; set; }
    public int? CitaId { get; set; }
    public string FirmaBase64 { get; set; } = "";
    public string? Observaciones { get; set; }
}
