// Casos tomados de las capturas del Excel de corte de caja de Sololá (CONTEXTO_CAJAS.md).
// Correr: dotnet run --project tests/Honorarios.Check   (sale con código 0 si todo cuadra)
using DTOs.Honorarios;
var c = new HonorariosCalculator(); int fail = 0;
void Eq(string n, decimal a, decimal e){ var ok = a==e; if(!ok) fail++; Console.WriteLine($"{(ok?"OK  ":"FAIL")} {n}: {a:0.00} (Excel {e:0.00})"); }
HonorarioFilaRaw Est(string pac, string tx, decimal valor, decimal abono, decimal? baseU, int cant, bool pos, decimal pct, bool ef=true, decimal prev=0, int doc=1, string docN="Dra. Danna")
 => new(){PacienteNombre=pac,TratamientoNombre=tx,Valor=valor,Abono=abono,BaseHonorario=baseU,Cantidad=cant,RequiereFactura=pos,EsEfectivo=ef&&!pos,PorcentajeDoctor=pct,PagadoPrevio=prev,OdontologoId=doc,OdontologoNombre=docN};
HonorarioFilaRaw Tcr(string pac, decimal valor, decimal doctor, decimal pct, int doc, string docN)
 => new(){PacienteNombre=pac,TratamientoNombre="TCR",Valor=valor,Abono=valor,TipoComision="MONTO_FIJO",TxMontoDoctor=doctor,TxMontoClinica=valor-doctor,EsEfectivo=true,PorcentajeDoctor=pct,OdontologoId=doc,OdontologoNombre=docN};

Console.WriteLine("== Dra. Danna 1/06/2026 (40%)");
var danna = new List<HonorarioFilaRaw>{
  Est("Sakura Fukuda","Limpieza",375,375,325,1,true,40),
  Est("Santos Pérez","Rec. con pin",650,650,525,1,false,40),
  Tcr("Santos Pérez",950,400,40,1,"Dra. Danna"),
  Est("Sonia Clemente","Relleno x4",1140,1140,225,4,false,40),
  Est("Sonia Clemente","Limpieza",375,260,325,1,false,40),   // abono parcial: base completa
  Est("Ericka Chiroy","3 Rellenos + 1 Sellante",1030,1030,825,1,true,40),
  Est("Carlos Ernesto Pablo","1 Reconstrucción",525,525,490,1,false,40)};
var r = c.Calcular(danna, new List<HonorarioAjusteRaw>());
var d = r.Doctores.Single();
Eq("Base Dra. (Costo Tx y % Dra.)", d.TotalBase, 3390); Eq("IVA 12% factura", d.TotalIva, 55.20m);
Eq("TOTAL LÍQUIDO DRA.", d.TotalDoctor, 1700.80m); Eq("TOTAL LÍQUIDO CLÍNICA", d.TotalClinica, 3229.20m);
Eq("(-) Pago POS", r.TotalNoEfectivo, 1405); Eq("Efectivo en caja", r.EfectivoEnCaja, 1824.20m);

Console.WriteLine("== Dra. Danya 17/06/2026 (45%) con laboratorios");
var danya = new List<HonorarioFilaRaw>{
  Est("Irene Tiu","Cementación",1052,1052,null,1,false,45,doc:2,docN:"Dra. Danya"),
  Est("Lourdes Pérez","1 Relleno",285,285,225,1,false,45,doc:2,docN:"Dra. Danya"),
  Est("Lucrecia Velasquez","2 Rellenos",570,570,225,2,false,45,doc:2,docN:"Dra. Danya"),
  Est("María Sicay Pérez","1 Rec. + 1 Relleno",810,810,715,1,false,45,doc:2,docN:"Dra. Danya"),
  Tcr("María Sicay Pérez",900,400,45,2,"Dra. Danya"),
  Est("Santos Chumil","1 Relleno",285,285,225,1,false,45,doc:2,docN:"Dra. Danya"),
  Est("Eimy Ixcoy","2 Rellenos",570,570,225,2,false,45,doc:2,docN:"Dra. Danya"),
  Est("Rodrigo Poz","5 Sellantes + Limpieza",1100,1100,925,1,false,45,doc:2,docN:"Dra. Danya"),
  Est("Marta Angelica Ajcalon","Cementación",2000,2000,null,1,false,45,ef:false,doc:2,docN:"Dra. Danya")};
var labs = new List<HonorarioAjusteRaw>{
  new(){PacienteNombre="Irene Tiu",AjusteNombre="Laboratorio",Aplicacion="BASE",Monto=500,PorcentajeDoctor=45,OdontologoId=2,OdontologoNombre="Dra. Danya"},
  new(){PacienteNombre="Marta Angelica Ajcalon",AjusteNombre="Laboratorio",Aplicacion="BASE",Monto=350,PorcentajeDoctor=45,OdontologoId=2,OdontologoNombre="Dra. Danya"}};
r = c.Calcular(danya, labs); d = r.Doctores.Single();
Eq("Base Dra. (neto de laboratorio)", d.TotalBase, 5192);
Eq("TOTAL LÍQUIDO DRA.", d.TotalDoctor, 2736.40m); Eq("TOTAL LÍQUIDO CLÍNICA", d.TotalClinica, 3985.60m);
Eq("Efectivo en caja (sin el POS de ortodoncia de otra hoja: 868 + 1117.60)", r.EfectivoEnCaja, 1985.60m);

Console.WriteLine("== Dra. Luisa 3/06 (referente 20% → Dr. Contreras) y su efecto en Contreras");
HonorarioFilaRaw Orto(string pac, decimal abono, bool pos) => new(){PacienteNombre=pac,TratamientoNombre="Control Ortodoncia",Valor=abono,Abono=abono,Modelo="REFERENTE",PorcentajeReferente=20,RequiereFactura=pos,EsEfectivo=!pos,OdontologoId=3,OdontologoNombre="Dra. Luisa",ReferenteOdontologoId=4,ReferenteNombre="Dr. José Contreras"};
var luisa = new List<HonorarioFilaRaw>{ Orto("Erberth Magzul",300,false), Orto("Elmar Estrada",300,true), Orto("Juan Carlos Tuy",400,true), Orto("Maria Mercedes Cosigua",300,true)};
r = c.Calcular(luisa, new List<HonorarioAjusteRaw>());
var lu = r.Doctores.Single(x=>x.OdontologoId==3); var jc = r.Doctores.Single(x=>x.OdontologoId==4);
Eq("Luisa: Total Erberth (efectivo)", lu.Lineas[0].MontoDoctor, 240);
Eq("Luisa: 12% POS Elmar (columna J)", lu.Lineas[1].Iva!.Value, 28.80m);
Eq("Luisa: 12% POS Juan Carlos", lu.Lineas[2].Iva!.Value, 38.40m);
Eq("Contreras: % orto de estos 4", jc.TotalBase, 260);
Eq("Contreras: (-) IVA por pago POS de su % orto (Excel 3/06 = 24.00)", jc.TotalIva, 24);
Eq("Cuadre: doctores + clínica = cobrado", r.TotalGeneralDoctor + r.TotalGeneralClinica, r.TotalCobrado);

Console.WriteLine("== Reglas");
var seg = c.Calcular(new List<HonorarioFilaRaw>{ Est("Sonia","Limpieza (2do abono)",375,115,325,1,false,40,prev:260)}, new List<HonorarioAjusteRaw>());
Eq("Segundo abono de la línea: doctor 0 (ya se pagó completo)", seg.Doctores[0].TotalDoctor, 0);
Eq("Segundo abono: todo a clínica", seg.Doctores[0].TotalClinica, 115);
var desc = c.Calcular(new List<HonorarioFilaRaw>{ Est("Px","Limpieza con descuento",300,300,325,1,false,40) }, new List<HonorarioAjusteRaw>());
var dl = new HonorarioFilaRaw{PacienteNombre="Px",Valor=300,Abono=300,BaseHonorario=325,TieneDescuento=true,PorcentajeDoctor=40,EsEfectivo=true};
Eq("Con descuento: base = lo cobrado (300 × 40%)", c.Calcular(new[]{dl}, Array.Empty<HonorarioAjusteRaw>()).Doctores[0].TotalDoctor, 120);
var gt = new HonorarioAjusteRaw{AjusteNombre="Envío Guatex",Aplicacion="DOCTOR",Monto=51,Modelo="DIRECTO",OdontologoId=4,OdontologoNombre="Dr. José Contreras"};
var ct = new HonorarioFilaRaw{PacienteNombre="Px orto",Valor=1345,Abono=1345,Modelo="DIRECTO",EsEfectivo=true,OdontologoId=4,OdontologoNombre="Dr. José Contreras"};
Eq("Contreras directo 1345 − Guatex 51 (sin el IVA 24 de arriba)", c.Calcular(new[]{ct}, new[]{gt}).Doctores[0].TotalDoctor, 1294);
// Revisión: el descuento no puede subir la base (Q375 → 5% = Q356.25 cobrado, base de lista Q325)
var d5 = new HonorarioFilaRaw{PacienteNombre="Px",Valor=356.25m,Abono=356.25m,BaseHonorario=325,TieneDescuento=true,PorcentajeDoctor=40,EsEfectivo=true};
Eq("Descuento chico: base = min(cobrado, lista) = 325 × 40%", c.Calcular(new[]{d5}, Array.Empty<HonorarioAjusteRaw>()).Doctores[0].TotalDoctor, 130);
// Revisión: un pago sin tratamiento cuenta en lo cobrado y en caja, y es todo de la clínica
var sa = c.Calcular(Array.Empty<HonorarioFilaRaw>(), Array.Empty<HonorarioAjusteRaw>(), sinAplicar: new[]{ new HonorarioSinAplicarRaw{PacienteNombre="Px",Monto=500,EsEfectivo=true} });
Eq("Pago sin tratamiento: cobrado", sa.TotalCobrado, 500); Eq("Pago sin tratamiento: efectivo en caja", sa.EfectivoEnCaja, 500); Eq("Pago sin tratamiento: clínica", sa.TotalGeneralClinica, 500);
Console.WriteLine(fail==0?"TODO OK":$"{fail} FALLAS"); return fail;
