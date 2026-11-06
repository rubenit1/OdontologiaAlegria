using DTOs.Honorarios;

// Cálculo de honorarios del día (solo lectura, fuente única de verdad).
// Replica el Excel de corte de caja de Herlinda (ver CONTEXTO_CAJAS.md):
//
//  ESTANDAR   % del doctor sobre su base ("Costo Tx y % Dra."). La base es el costo
//             para doctor por unidad × cantidad; si la línea lleva descuento, la base
//             es lo cobrado (sin pasar la base de lista). Se paga COMPLETA en el
//             primer abono de la línea.
//  MONTO_FIJO (TCR) monto fijo al doctor por unidad, completo en el primer abono.
//  DIRECTO    el doctor recibe el 100% de cada abono.
//  REFERENTE  el doctor recibe el abono menos el % del referente; ese % aparece en
//             la hoja del referente.
//
//  POS/tarjeta: a cada doctor se le descuenta el 12% de SU parte (el IVA queda en la
//  clínica, que es quien paga a SAT).
//  Ajustes (catálogo): BASE resta de la base antes del % (laboratorio), DOCTOR resta
//  del líquido del doctor (envíos). Ambos salen del efectivo en caja.
public sealed class HonorariosCalculator
{
    private const decimal IVA = 0.12m;

    public HonorariosReporteDto Calcular(
        IEnumerable<HonorarioFilaRaw> filas,
        IEnumerable<HonorarioAjusteRaw> ajustes,
        int sedeId = 0, string? sedeNombre = null, DateTime fecha = default,
        IEnumerable<HonorarioSinAplicarRaw>? sinAplicar = null)
    {
        var reporte = new HonorariosReporteDto { SedeId = sedeId, SedeNombre = sedeNombre, Fecha = fecha.Date };
        var grupos = new Dictionary<int, HonorarioDoctorDto>();

        HonorarioDoctorDto Grupo(int? id, string? nombre)
        {
            var key = id ?? 0;
            if (!grupos.TryGetValue(key, out var g))
            {
                g = new HonorarioDoctorDto { OdontologoId = id, OdontologoNombre = nombre ?? "Sin doctor asignado" };
                grupos[key] = g;
            }
            return g;
        }

        decimal efectivoCobrado = 0;

        foreach (var r in filas)
        {
            reporte.TotalCobrado += r.Abono;
            if (r.EsEfectivo) efectivoCobrado += r.Abono; else reporte.TotalNoEfectivo += r.Abono;

            var (linea, referente) = CalcularCobro(r);
            Grupo(r.OdontologoId, r.OdontologoNombre).Lineas.Add(linea);
            if (referente != null)
                Grupo(r.ReferenteOdontologoId, r.ReferenteNombre).Lineas.Add(referente);
        }

        foreach (var a in ajustes)
        {
            reporte.TotalAjustes += a.Monto;
            var (linea, referente) = CalcularAjuste(a);
            Grupo(a.OdontologoId, a.OdontologoNombre).Lineas.Add(linea);
            if (referente != null)
                Grupo(a.ReferenteOdontologoId, a.ReferenteNombre).Lineas.Add(referente);
        }

        // Cobrado sin tratamiento (pago general o reparto menor al monto): todo a la clínica
        var clinica = new HonorarioDoctorDto { OdontologoId = null, OdontologoNombre = "Clínica (cobros sin tratamiento)" };
        foreach (var x in sinAplicar ?? Enumerable.Empty<HonorarioSinAplicarRaw>())
        {
            reporte.TotalCobrado += x.Monto;
            if (x.EsEfectivo) efectivoCobrado += x.Monto; else reporte.TotalNoEfectivo += x.Monto;
            clinica.Lineas.Add(new HonorarioLineaDto
            {
                Tipo = "SIN_LINEA",
                PacienteNombre = x.PacienteNombre,
                Detalle = "Pago sin tratamiento asignado",
                Valor = x.Monto,
                Abono = x.Monto,
                MetodoPago = x.MetodoPago,
                MontoClinica = x.Monto,
            });
        }

        var ordenados = grupos.Values.OrderBy(g => g.OdontologoNombre).ToList();
        if (clinica.Lineas.Count > 0) ordenados.Add(clinica);
        foreach (var g in ordenados)
        {
            g.TotalBase = g.Lineas.Sum(l => l.BaseDoctor);
            g.TotalIva = g.Lineas.Sum(l => l.Iva ?? 0);
            g.TotalDoctor = g.Lineas.Sum(l => l.MontoDoctor);
            g.TotalClinica = g.Lineas.Sum(l => l.MontoClinica);
            reporte.Doctores.Add(g);
        }

        reporte.TotalGeneralDoctor = reporte.Doctores.Sum(d => d.TotalDoctor);
        reporte.TotalGeneralClinica = reporte.Doctores.Sum(d => d.TotalClinica);
        reporte.EfectivoEnCaja = efectivoCobrado - reporte.TotalGeneralDoctor - reporte.TotalAjustes;
        return reporte;
    }

    private static decimal R(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

    private static (HonorarioLineaDto linea, HonorarioLineaDto? referente) CalcularCobro(HonorarioFilaRaw r)
    {
        var linea = new HonorarioLineaDto
        {
            Tipo = "COBRO",
            PacienteNombre = r.PacienteNombre,
            TratamientoNombre = r.TratamientoNombre,
            Valor = r.Valor,
            Abono = r.Abono,
            MetodoPago = r.MetodoPago,
        };
        HonorarioLineaDto? lineaReferente = null;
        var primerAbono = r.PagadoPrevio <= 0;
        var cantidad = Math.Max(r.Cantidad, 1);

        if (r.Modelo == "DIRECTO")
        {
            linea.BaseDoctor = r.Abono;
            linea.MontoBruto = r.Abono;
        }
        else if (r.Modelo == "REFERENTE")
        {
            var comision = R(r.Abono * (r.PorcentajeReferente ?? 0) / 100m);
            linea.BaseDoctor = r.Abono;
            linea.MontoBruto = r.Abono - comision;

            var ivaRef = r.RequiereFactura ? R(comision * IVA) : 0m;
            lineaReferente = new HonorarioLineaDto
            {
                Tipo = "REFERENTE",
                PacienteNombre = r.PacienteNombre,
                TratamientoNombre = r.TratamientoNombre,
                Detalle = $"{r.PorcentajeReferente:0.##}% de {r.OdontologoNombre}",
                Valor = r.Valor,
                Abono = r.Abono,
                MetodoPago = r.MetodoPago,
                BaseDoctor = comision,
                MontoBruto = comision,
                Iva = r.RequiereFactura ? ivaRef : null,
                MontoDoctor = comision - ivaRef,
                MontoClinica = 0,
            };
        }
        else if (r.TipoComision == "MONTO_FIJO")
        {
            linea.Detalle = "Monto fijo";
            linea.MontoBruto = primerAbono ? R((r.TxMontoDoctor ?? 0) * cantidad) : 0m;
        }
        else // ESTANDAR, porcentaje
        {
            // Con descuento entra lo cobrado, pero nunca más que la base de la lista:
            // el descuento no puede subirle la base al doctor.
            var baseLista = r.BaseHonorario is null ? r.Valor : r.BaseHonorario.Value * cantidad;
            var baseCompleta = r.TieneDescuento ? Math.Min(r.Valor, baseLista) : baseLista;
            linea.BaseDoctor = primerAbono ? baseCompleta : 0m;
            linea.MontoBruto = R(linea.BaseDoctor * (r.PorcentajeDoctor ?? 0) / 100m);
            if (!primerAbono) linea.Detalle = "Honorario ya liquidado en el primer abono";
        }

        var iva = r.RequiereFactura ? R(linea.MontoBruto * IVA) : 0m;
        linea.Iva = r.RequiereFactura ? iva : null;
        linea.MontoDoctor = linea.MontoBruto - iva;
        linea.MontoClinica = r.Abono - linea.MontoDoctor - (lineaReferente?.MontoDoctor ?? 0);
        return (linea, lineaReferente);
    }

    private static (HonorarioLineaDto linea, HonorarioLineaDto? referente) CalcularAjuste(HonorarioAjusteRaw a)
    {
        var linea = new HonorarioLineaDto
        {
            Tipo = "AJUSTE",
            PacienteNombre = a.PacienteNombre,
            TratamientoNombre = a.TratamientoNombre,
            Detalle = string.IsNullOrWhiteSpace(a.Observacion) ? a.AjusteNombre : $"{a.AjusteNombre}: {a.Observacion}",
            Valor = -a.Monto,
            Abono = -a.Monto,
        };
        HonorarioLineaDto? lineaReferente = null;

        if (a.Aplicacion == "DOCTOR")
        {
            // Lo absorbe completo el doctor (ej. envío Guatex)
            linea.MontoDoctor = -a.Monto;
            linea.MontoClinica = 0;
            return (linea, null);
        }

        // BASE: resta antes del %; cada quien absorbe su parte (ej. laboratorio)
        decimal parteDoctor;
        switch (a.Modelo)
        {
            case "DIRECTO":
                parteDoctor = a.Monto;
                break;
            case "REFERENTE":
                var parteRef = R(a.Monto * (a.PorcentajeReferente ?? 0) / 100m);
                parteDoctor = a.Monto - parteRef;
                lineaReferente = new HonorarioLineaDto
                {
                    Tipo = "AJUSTE",
                    PacienteNombre = a.PacienteNombre,
                    TratamientoNombre = a.TratamientoNombre,
                    Detalle = $"{a.AjusteNombre} ({a.PorcentajeReferente:0.##}% de {a.OdontologoNombre})",
                    BaseDoctor = -parteRef,
                    MontoBruto = -parteRef,
                    MontoDoctor = -parteRef,
                };
                break;
            default:
                parteDoctor = R(a.Monto * (a.PorcentajeDoctor ?? 0) / 100m);
                break;
        }

        linea.BaseDoctor = -a.Monto;
        linea.MontoBruto = -parteDoctor;
        linea.MontoDoctor = -parteDoctor;
        linea.MontoClinica = -a.Monto + parteDoctor + (lineaReferente is null ? 0 : -lineaReferente.MontoDoctor);
        return (linea, lineaReferente);
    }
}
