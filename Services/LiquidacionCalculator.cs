using DTOs.Liquidacion;

// Resultado del cálculo de una fila de liquidación.
public sealed class LiquidacionCalculo
{
    public decimal Saldo { get; set; }
    public decimal BaseHonorario { get; set; }
    public decimal MontoDoctor { get; set; }
    public decimal MontoClinica { get; set; }
    public decimal? ComisionReferente { get; set; }
    public decimal? MontoFactura { get; set; }
}

// Fuente única de verdad del cálculo de honorarios.
// El frontend espeja esta lógica solo para preview; el servidor manda.
public sealed class LiquidacionCalculator
{
    private const decimal IVA = 0.12m;

    public LiquidacionCalculo Calcular(
        decimal valor, decimal abono, bool requiereFactura,
        TratamientoComisionDto? tx, OdontologoLiquidacionDto cfg,
        decimal? baseOverride, decimal? montoDoctorOverride, decimal? montoClinicaOverride)
    {
        var r = new LiquidacionCalculo { Saldo = valor - abono };

        var baseHon = baseOverride ?? tx?.BaseHonorario ?? tx?.Precio ?? valor;
        r.BaseHonorario = baseHon;

        if (tx is not null && tx.TipoComision == "MONTO_FIJO")
        {
            // TCR / canales: split fijo, no entra al porcentaje ni al IVA
            r.MontoDoctor = tx.MontoDoctor ?? 0;
            r.MontoClinica = tx.MontoClinica ?? 0;
        }
        else
        {
            switch (cfg.Modelo)
            {
                case "DIRECTO":
                    r.MontoDoctor = valor;
                    r.MontoClinica = 0;
                    break;

                case "REFERENTE":
                    r.ComisionReferente = Math.Round(valor * (cfg.PorcentajeReferente ?? 0) / 100m, 2);
                    r.MontoDoctor = 0;
                    r.MontoClinica = valor - r.ComisionReferente.Value;
                    break;

                default: // ESTANDAR
                    var pct = (cfg.PorcentajeDoctor ?? 0) / 100m;
                    var bruto = Math.Round(baseHon * pct, 2);
                    var iva = requiereFactura ? Math.Round(bruto * IVA, 2) : 0m;
                    r.MontoFactura = requiereFactura ? iva : null;
                    r.MontoDoctor = bruto - iva;        // doctor absorbe el 12% de su parte
                    r.MontoClinica = valor - r.MontoDoctor; // la clínica se queda con el resto (incl. IVA)
                    break;
            }
        }

        // Overrides manuales para casos especiales (combos, ajustes de recepción)
        if (montoDoctorOverride.HasValue) r.MontoDoctor = montoDoctorOverride.Value;
        if (montoClinicaOverride.HasValue) r.MontoClinica = montoClinicaOverride.Value;

        return r;
    }
}
