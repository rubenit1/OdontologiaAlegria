namespace DTOs.Honorarios;

// Fila cruda devuelta por sp_honorarios_reporte (entrada al cálculo)
public sealed class HonorarioFilaRaw
{
    public int PagoId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public int? TratamientoId { get; set; }
    public string? TratamientoNombre { get; set; }
    public decimal Valor { get; set; }
    public decimal Abono { get; set; }
    public decimal PagadoPrevio { get; set; }   // abonado a la línea en pagos anteriores
    public int? MetodoPagoId { get; set; }
    public string? MetodoPago { get; set; }
    public int? OdontologoId { get; set; }
    public string? OdontologoNombre { get; set; }
    public decimal? Precio { get; set; }
    public decimal? BaseHonorario { get; set; }
    public string TipoComision { get; set; } = "PORCENTAJE";
    public decimal? TxMontoDoctor { get; set; }
    public decimal? TxMontoClinica { get; set; }
    public string Modelo { get; set; } = "ESTANDAR";
    public decimal? PorcentajeDoctor { get; set; }
    public int? ReferenteOdontologoId { get; set; }
    public decimal? PorcentajeReferente { get; set; }
}

// Fila calculada del reporte
public sealed class HonorarioLineaDto
{
    public string PacienteNombre { get; set; } = string.Empty;
    public string? TratamientoNombre { get; set; }
    public decimal Valor { get; set; }
    public decimal Abono { get; set; }
    public string? MetodoPago { get; set; }
    public decimal MontoDoctor { get; set; }
    public decimal MontoClinica { get; set; }
    public decimal? Iva { get; set; }
    public decimal? ComisionReferente { get; set; }
}

public sealed class HonorarioDoctorDto
{
    public int? OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "—";
    public List<HonorarioLineaDto> Lineas { get; set; } = new();
    public decimal TotalDoctor { get; set; }
    public decimal TotalClinica { get; set; }
}

public sealed class HonorariosReporteDto
{
    public int SedeId { get; set; }
    public string? SedeNombre { get; set; }
    public DateTime Fecha { get; set; }
    public List<HonorarioDoctorDto> Doctores { get; set; } = new();
    public decimal TotalGeneralDoctor { get; set; }
    public decimal TotalGeneralClinica { get; set; }
}
