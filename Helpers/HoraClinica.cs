namespace API.Helpers;

// Las fechas sellados con GETDATE() (ej. pago.fecha_pago) quedan en la hora del
// servidor de BD. Azure SQL corre en UTC, así que un cobro de las 19:00 en
// Guatemala queda guardado como 01:00 del día siguiente.
// Guatemala es UTC-6 todo el año (no tiene horario de verano desde 2006), por eso
// se usa un desfase fijo en vez de depender de nombres de zona del sistema operativo.
public static class HoraClinica
{
    public static readonly TimeSpan DesfaseUtc = TimeSpan.FromHours(-6);

    // Rango [desde, hasta) en UTC que corresponde al día calendario de Guatemala
    public static (DateTime desdeUtc, DateTime hastaUtc) RangoDiaUtc(DateTime diaLocal)
    {
        var desde = diaLocal.Date - DesfaseUtc;   // 00:00 GT = 06:00 UTC
        return (desde, desde.AddDays(1));
    }

    // Día calendario de Guatemala (para sellar fechas tipo DATE como receta.fecha).
    // utcAhora es opcional para poder probarlo con horas fijas.
    public static DateTime HoyLocal(DateTime? utcAhora = null) => (utcAhora ?? DateTime.UtcNow).Add(DesfaseUtc).Date;

    // Rango [desde, hasta) en UTC que corresponde al mes calendario de Guatemala.
    // Los SP sp_gerencia_* arman el mismo rango en SQL: si cambia uno, cambia el otro.
    public static (DateTime desdeUtc, DateTime hastaUtc) RangoMesUtc(int anio, int mes)
    {
        var desde = new DateTime(anio, mes, 1) - DesfaseUtc;   // día 1 00:00 GT = 06:00 UTC
        return (desde, desde.AddMonths(1));
    }

    // Mes calendario de Guatemala en este momento. utcAhora es opcional para probarlo.
    public static (int anio, int mes) MesLocal(DateTime? utcAhora = null)
    {
        var hoy = HoyLocal(utcAhora);
        return (hoy.Year, hoy.Month);
    }

    // Fecha guardada en UTC → hora local de la clínica (para mostrar)
    public static DateTime? ALocal(DateTime? utc) => utc?.Add(DesfaseUtc);
}
