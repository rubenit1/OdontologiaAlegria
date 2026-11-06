using System.ComponentModel.DataAnnotations;

namespace DTOs.Comisiones;

// ---------- Regla por doctor (OdontologoLiquidacion) ----------
public sealed class ComisionDoctorDto
{
    public int OdontologoId { get; set; }
    public string OdontologoNombre { get; set; } = string.Empty;
    public int? ConfigId { get; set; }
    public string Modelo { get; set; } = "ESTANDAR";
    public decimal? PorcentajeDoctor { get; set; }
    public int? ReferenteOdontologoId { get; set; }
    public string? ReferenteNombre { get; set; }
    public decimal? PorcentajeReferente { get; set; }
}

public sealed class ComisionDoctorUpdateDto
{
    [Required, RegularExpression("^(ESTANDAR|DIRECTO|REFERENTE)$", ErrorMessage = "modelo inválido")]
    public string Modelo { get; set; } = "ESTANDAR";

    [Range(0, 100)]
    public decimal? PorcentajeDoctor { get; set; }

    public int? ReferenteOdontologoId { get; set; }

    [Range(0, 100)]
    public decimal? PorcentajeReferente { get; set; }
}

// ---------- Regla por tratamiento (tratamiento_catalogo) ----------
public sealed class ComisionTratamientoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? CategoriaNombre { get; set; }
    public decimal? Precio { get; set; }
    public string TipoComision { get; set; } = "PORCENTAJE";
    public decimal? BaseHonorario { get; set; }
    public decimal? MontoDoctor { get; set; }
    public decimal? MontoClinica { get; set; }
}

public sealed class ComisionTratamientoUpdateDto
{
    [Required, RegularExpression("^(PORCENTAJE|MONTO_FIJO)$", ErrorMessage = "tipoComision inválido")]
    public string TipoComision { get; set; } = "PORCENTAJE";

    [Range(0, 999999)]
    public decimal? BaseHonorario { get; set; }

    [Range(0, 999999)]
    public decimal? MontoDoctor { get; set; }

    [Range(0, 999999)]
    public decimal? MontoClinica { get; set; }
}

// ---------- Catálogo de ajustes ----------
public sealed class AjusteComisionDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Aplicacion { get; set; } = "BASE";
    public string? Descripcion { get; set; }
    public bool Estado { get; set; }
}

public sealed class AjusteComisionSaveDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required, RegularExpression("^(BASE|DOCTOR)$", ErrorMessage = "aplicacion debe ser BASE o DOCTOR")]
    public string Aplicacion { get; set; } = "BASE";

    [StringLength(255)]
    public string? Descripcion { get; set; }
}

// ---------- Ajuste aplicado a una línea del presupuesto ----------
public sealed class PlanDetalleAjusteDto
{
    public int Id { get; set; }
    public int PlanDetalleId { get; set; }
    public int AjusteComisionId { get; set; }
    public string AjusteNombre { get; set; } = string.Empty;
    public string Aplicacion { get; set; } = "BASE";
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public int SedeId { get; set; }
    public string? SedeNombre { get; set; }
    public string? Observacion { get; set; }
}

public sealed class PlanDetalleAjusteCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "elige el tipo de ajuste")]
    public int AjusteComisionId { get; set; }

    [Required, Range(0.01, 999999)]
    public decimal Monto { get; set; }

    [Required]
    public DateTime Fecha { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "elige la sede")]
    public int SedeId { get; set; }

    [StringLength(255)]
    public string? Observacion { get; set; }
}
