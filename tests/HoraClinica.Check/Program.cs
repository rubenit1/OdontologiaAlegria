// Fecha de Guatemala (UTC-6 fijo) para sellar receta.fecha (P11c, S-053).
// Correr: dotnet run --project tests/HoraClinica.Check   (sale con código 0 si todo cuadra)
using API.Helpers;
int fail = 0;
void Eq(string n, DateTime a, DateTime e) { var ok = a == e; if (!ok) fail++; Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {n}: {a:yyyy-MM-dd} (esperado {e:yyyy-MM-dd})"); }
DateTime U(string s) => DateTime.SpecifyKind(DateTime.Parse(s), DateTimeKind.Utc);

Eq("23:30 UTC = 17:30 GT, mismo día",       HoraClinica.HoyLocal(U("2026-11-25 23:30")), new DateTime(2026, 11, 25));
Eq("05:59 UTC = 23:59 GT del día anterior", HoraClinica.HoyLocal(U("2026-11-26 05:59")), new DateTime(2026, 11, 25));
Eq("06:00 UTC = 00:00 GT, mismo día",       HoraClinica.HoyLocal(U("2026-11-26 06:00")), new DateTime(2026, 11, 26));
Eq("01:00 UTC del 1 de enero = 31/12 GT",   HoraClinica.HoyLocal(U("2027-01-01 01:00")), new DateTime(2026, 12, 31));
// Sin hora inyectada: se acepta el día de antes o de después de la llamada (si cruza las 00:00 GT).
var antes = DateTime.UtcNow.AddHours(-6).Date; var hoy = HoraClinica.HoyLocal(); var despues = DateTime.UtcNow.AddHours(-6).Date;
{ var ok = hoy == antes || hoy == despues; if (!ok) fail++; Console.WriteLine($"{(ok ? "OK  " : "FAIL")} sin hora inyectada = hoy UTC - 6 h: {hoy:yyyy-MM-dd}"); }

// Mes de Guatemala para los reportes de gerencia (P16). Mismo borde que el criterio 7:
// un pago del día 1 a las 03:00 UTC es del mes anterior (21:00 del último día en GT).
void EqT(string n, DateTime a, DateTime e) { var ok = a == e; if (!ok) fail++; Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {n}: {a:yyyy-MM-dd HH:mm} (esperado {e:yyyy-MM-dd HH:mm})"); }
void EqM(string n, (int anio, int mes) a, (int anio, int mes) e) { var ok = a == e; if (!ok) fail++; Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {n}: {a.anio}-{a.mes:00} (esperado {e.anio}-{e.mes:00})"); }
var (eneD, eneH) = HoraClinica.RangoMesUtc(2026, 1);
EqT("enero: desde 1/1 06:00 UTC", eneD, new DateTime(2026, 1, 1, 6, 0, 0));
EqT("enero: hasta 1/2 06:00 UTC", eneH, new DateTime(2026, 2, 1, 6, 0, 0));
var (dicD, dicH) = HoraClinica.RangoMesUtc(2026, 12);
EqT("diciembre: desde 1/12 06:00 UTC", dicD, new DateTime(2026, 12, 1, 6, 0, 0));
EqT("diciembre: hasta 1/1 del año siguiente", dicH, new DateTime(2027, 1, 1, 6, 0, 0));
{ var t = U("2026-12-01 03:00"); var (nd, nh) = HoraClinica.RangoMesUtc(2026, 11); var ok = t >= nd && t < nh && !(t >= dicD); if (!ok) fail++; Console.WriteLine($"{(ok ? "OK  " : "FAIL")} pago del 1/12 03:00 UTC cae en noviembre, no en diciembre"); }
EqM("01:00 UTC del día 1 = mes anterior",      HoraClinica.MesLocal(U("2026-12-01 01:00")), (2026, 11));
EqM("06:00 UTC del día 1 = mes nuevo",          HoraClinica.MesLocal(U("2026-12-01 06:00")), (2026, 12));
EqM("01:00 UTC del 1 de enero = diciembre",     HoraClinica.MesLocal(U("2027-01-01 01:00")), (2026, 12));

Console.WriteLine(fail == 0 ? "TODO OK" : $"{fail} FALLA(S)");
return fail == 0 ? 0 : 1;
