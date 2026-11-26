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
Eq("sin hora inyectada = hoy UTC - 6 h",    HoraClinica.HoyLocal(), DateTime.UtcNow.AddHours(-6).Date);

Console.WriteLine(fail == 0 ? "TODO OK" : $"{fail} FALLA(S)");
return fail == 0 ? 0 : 1;
