// Sale 0 si todo pasa. dotnet run --project tests/Sesion.Check
var fallas = 0;
void Caso(string nombre, bool ok)
{
    Console.WriteLine($"{(ok ? "OK  " : "FALLA")} {nombre}");
    if (!ok) fallas++;
}

const string jwtKey = "clave-de-prueba-de-al-menos-treinta-y-dos-caracteres";
var clave = DispositivoConfiable.ClaveDesdeConfiguracion(null, jwtKey);
var d = new DispositivoConfiable(clave);
var ahora = new DateTimeOffset(2026, 12, 4, 12, 0, 0, TimeSpan.Zero);

var c = d.Emitir(1008, ahora);
Caso("formato v1.id.vence.firma", c.StartsWith("v1.1008.") && c.Split('.').Length == 4);
Caso("válido para su usuario", d.EsValido(c, 1008, ahora));
Caso("no vale para otro usuario", !d.EsValido(c, 1007, ahora));
Caso("vale el día 89", d.EsValido(c, 1008, ahora.AddDays(89)));
Caso("vencido a los 90 días", !d.EsValido(c, 1008, ahora.AddDays(90)));

var p = c.Split('.');
var firmaAlterada = p[3][..^1] + (p[3][^1] == 'A' ? 'B' : 'A');
Caso("firma alterada", !d.EsValido($"{p[0]}.{p[1]}.{p[2]}.{firmaAlterada}", 1008, ahora));
Caso("vencimiento alterado", !d.EsValido($"{p[0]}.{p[1]}.{long.Parse(p[2]) + 1}.{p[3]}", 1008, ahora));
Caso("id cambiado conservando la firma", !d.EsValido($"{p[0]}.1007.{p[2]}.{p[3]}", 1007, ahora));
Caso("versión desconocida", !d.EsValido($"v2.{p[1]}.{p[2]}.{p[3]}", 1008, ahora));
Caso("formato roto", !d.EsValido("basura", 1008, ahora) && !d.EsValido("", 1008, ahora) && !d.EsValido(null, 1008, ahora));
Caso("id con signo o espacios", !d.EsValido($"{p[0]}.+1008.{p[2]}.{p[3]}", 1008, ahora));
Caso("demasiado largo", !d.EsValido(c + new string('x', 300), 1008, ahora));

var otraClave = new DispositivoConfiable(DispositivoConfiable.ClaveDesdeConfiguracion(null, jwtKey + "-otra"));
Caso("firmado con otra clave no vale", !otraClave.EsValido(c, 1008, ahora));
Caso("clave derivada estable",
    new DispositivoConfiable(DispositivoConfiable.ClaveDesdeConfiguracion(null, jwtKey)).EsValido(c, 1008, ahora));
var propia = new string('k', 40);
Caso("clave propia distinta de la derivada",
    !DispositivoConfiable.ClaveDesdeConfiguracion(propia, jwtKey).SequenceEqual(clave));
Caso("clave propia corta se ignora",
    DispositivoConfiable.ClaveDesdeConfiguracion("corta", jwtKey).SequenceEqual(clave));

var lista = new List<string> { "basura", d.Emitir(1007, ahora), c };
Caso("ElValido elige el del usuario", d.ElValido(lista, 1008, ahora) == c);
Caso("ElValido sin ninguno", d.ElValido(new[] { "x", "y" }, 1008, ahora) is null && d.ElValido(null, 1008, ahora) is null);
var seis = Enumerable.Range(0, 5).Select(_ => "x").Append(c).ToList();
Caso("ElValido mira solo los 5 primeros", d.ElValido(seis, 1008, ahora) is null);
Caso("llave de contador no contiene el comprobante",
    !DispositivoConfiable.LlaveContador(c).Contains(p[3]) && DispositivoConfiable.LlaveContador(c) == DispositivoConfiable.LlaveContador(c));

Console.WriteLine(fallas == 0 ? "Todo bien." : $"{fallas} falla(s).");
return fallas == 0 ? 0 : 1;
