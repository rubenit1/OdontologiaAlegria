namespace DTOs.Honorarios;

// Abono del día a una línea del presupuesto (sp_honorarios_reporte, 1er result set).
// La regla de comisión viene congelada en la línea (o del catálogo si la línea es anterior).
public sealed class HonorarioFilaRaw
{
    public int PagoId { get; set; }
    public int PlanDetalleId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string? TratamientoNombre { get; set; }
    public int Cantidad { get; set; } = 1;
    public decimal Valor { get; set; }              // subtotal de la línea (con descuento, por cantidad)
    public decimal Abono { get; set; }
    public decimal PagadoPrevio { get; set; }       // abonado a la línea en pagos anteriores
    public bool TieneDescuento { get; set; }
    public int? MetodoPagoId { get; set; }
    public string? MetodoPago { get; set; }
    public bool RequiereFactura { get; set; }       // POS / tarjeta → 12% al doctor
    public bool EsEfectivo { get; set; }
    public int? OdontologoId { get; set; }
    public string? OdontologoNombre { get; set; }
    public decimal? BaseHonorario { get; set; }     // por unidad
    public string TipoComision { get; set; } = "PORCENTAJE";
    public decimal? TxMontoDoctor { get; set; }     // monto fijo (TCR) por unidad
    public decimal? TxMontoClinica { get; set; }
    public string Modelo { get; set; } = "ESTANDAR";
    public decimal? PorcentajeDoctor { get; set; }
    public int? ReferenteOdontologoId { get; set; }
    public string? ReferenteNombre { get; set; }
    public decimal? PorcentajeReferente { get; set; }
}

// Ajuste de comisión del día registrado en una línea del presupuesto (2do result set).
public sealed class HonorarioAjusteRaw
{
    public int AjusteId { get; set; }
    public int PlanDetalleId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string? TratamientoNombre { get; set; }
    public string AjusteNombre { get; set; } = string.Empty;
    public string Aplicacion { get; set; } = "BASE";   // BASE: resta antes del % | DOCTOR: resta del líquido
    public decimal Monto { get; set; }                 // siempre positivo; se resta
    public string? Observacion { get; set; }
    public int? OdontologoId { get; set; }
    public string? OdontologoNombre { get; set; }
    public string Modelo { get; set; } = "ESTANDAR";
    public decimal? PorcentajeDoctor { get; set; }
    public int? ReferenteOdontologoId { get; set; }
    public string? ReferenteNombre { get; set; }
    public decimal? PorcentajeReferente { get; set; }
}

// Parte de un pago del día que no se aplicó a ninguna línea (3er result set):
// es de la clínica, pero cuenta en lo cobrado y en el efectivo en caja.
public sealed class HonorarioSinAplicarRaw
{
    public int PagoId { get; set; }
    public string PacienteNombre { get; set; } = string.Empty;
    public string? MetodoPago { get; set; }
    public bool EsEfectivo { get; set; }
    public decimal Monto { get; set; }
}

// Fila calculada del reporte
public sealed class HonorarioLineaDto
{
    public string Tipo { get; set; } = "COBRO";      // COBRO | AJUSTE | REFERENTE | SIN_LINEA
    public string PacienteNombre { get; set; } = string.Empty;
    public string? TratamientoNombre { get; set; }
    public string? Detalle { get; set; }
    public decimal Valor { get; set; }
    public decimal Abono { get; set; }
    public string? MetodoPago { get; set; }
    public decimal BaseDoctor { get; set; }          // lo que entra a la columna "Costo Tx y % Dra."
    public decimal MontoBruto { get; set; }          // % o monto fijo, antes de IVA
    public decimal? Iva { get; set; }
    public decimal MontoDoctor { get; set; }         // líquido
    public decimal MontoClinica { get; set; }
}

public sealed class HonorarioDoctorDto
{
    public int? OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = "—";
    public List<HonorarioLineaDto> Lineas { get; set; } = new();
    public decimal TotalBase { get; set; }
    public decimal TotalIva { get; set; }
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

    // Pie del Excel: de lo cobrado, cuánto queda en efectivo en caja
    public decimal TotalCobrado { get; set; }
    public decimal TotalNoEfectivo { get; set; }     // POS, transferencia, depósito → banco
    public decimal TotalAjustes { get; set; }        // laboratorio, envíos… (salen de caja)
    public decimal EfectivoEnCaja { get; set; }      // efectivo cobrado − líquido doctores − ajustes
}
