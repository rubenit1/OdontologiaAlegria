using DTOs.Honorarios;

// Cálculo de honorarios por fila (solo lectura, fuente única de verdad).
// Re-crea la lógica del Excel de Herlinda: % sobre base, IVA 12% POS al doctor,
// monto fijo (TCR), modelos ESTANDAR / DIRECTO / REFERENTE.
//
// Cada fila es UN abono (pago_aplicacion) a una línea del presupuesto. El honorario
// se calcula sobre la línea completa y se le asigna a este abono el tramo que cubre:
// acumulado(PagadoPrevio + Abono) − acumulado(PagadoPrevio). Así, un tratamiento
// pagado en varios abonos le genera al doctor exactamente su honorario total (sin
// perder ni sobrar centavos), repartido entre los días de cobro, y
// doctor + clínica = Abono (lo que entró ese día).
public sealed class HonorariosCalculator
{
    private const decimal IVA = 0.12m;
    private const int MetodoPos = 1;   // Pos bac → genera factura/IVA

    public HonorarioLineaDto Calcular(HonorarioFilaRaw r)
    {
        var linea = new HonorarioLineaDto
        {
            PacienteNombre = r.PacienteNombre,
            TratamientoNombre = r.TratamientoNombre,
            Valor = r.Valor,
            Abono = r.Abono,
            MetodoPago = r.MetodoPago,
        };

        // Parte de un total de la línea que corresponde a este abono (sin valor → completo)
        decimal Tramo(decimal total)
        {
            if (r.Valor <= 0) return Math.Round(total, 2);
            decimal Acum(decimal pagado) => Math.Round(total * Math.Min(pagado, r.Valor) / r.Valor, 2);
            return Acum(r.PagadoPrevio + r.Abono) - Acum(r.PagadoPrevio);
        }

        var baseHon = r.BaseHonorario ?? r.Precio ?? r.Valor;
        var requiereFactura = r.MetodoPagoId == MetodoPos;

        if (r.TipoComision == "MONTO_FIJO")
        {
            linea.MontoDoctor = Tramo(r.TxMontoDoctor ?? 0);
            linea.MontoClinica = r.Abono - linea.MontoDoctor;
            return linea;
        }

        switch (r.Modelo)
        {
            case "DIRECTO":
                linea.MontoDoctor = r.Abono;
                linea.MontoClinica = 0;
                break;

            case "REFERENTE":
                linea.ComisionReferente = Math.Round(r.Abono * (r.PorcentajeReferente ?? 0) / 100m, 2);
                linea.MontoDoctor = 0;
                linea.MontoClinica = r.Abono - linea.ComisionReferente.Value;
                break;

            default: // ESTANDAR
                var bruto = Tramo(baseHon * (r.PorcentajeDoctor ?? 0) / 100m);
                var iva = requiereFactura ? Math.Round(bruto * IVA, 2) : 0m;
                linea.Iva = requiereFactura ? iva : null;
                linea.MontoDoctor = bruto - iva;          // el doctor absorbe el 12% de su parte
                linea.MontoClinica = r.Abono - linea.MontoDoctor; // la clínica se queda con el resto (incl. IVA)
                break;
        }

        return linea;
    }
}
