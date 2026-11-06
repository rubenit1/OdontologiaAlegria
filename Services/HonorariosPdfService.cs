using DTOs.Honorarios;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class HonorariosPdfService
{
    private const string Teal = "#0d7377";

    public byte[] Generar(HonorariosReporteDto rep)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(t => t.FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Text("CLÍNICAS ALEGRÍA").FontSize(15).Bold().FontColor(Teal);
                    col.Item().Text($"Honorarios por doctor · {rep.SedeNombre}").FontSize(10);
                    col.Item().Text($"Fecha: {rep.Fecha:dd/MM/yyyy}").FontSize(9).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(4).LineHorizontal(1).LineColor(Teal);
                });

                page.Content().PaddingVertical(8).Column(col =>
                {
                    foreach (var d in rep.Doctores)
                    {
                        col.Item().PaddingTop(8).Text(d.OdontologoId is null ? d.OdontologoNombre : $"Dr(a). {d.OdontologoNombre}").Bold().FontColor(Teal);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3); c.RelativeColumn(4);
                                c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2);
                                c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2);
                            });
                            void H(string t) => table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(t).Bold().FontSize(8);
                            void HR(string t) => table.Cell().Background(Colors.Grey.Lighten3).Padding(3).AlignRight().Text(t).Bold().FontSize(8);
                            void C(string t) => table.Cell().Padding(3).Text(t).FontSize(8);
                            void N(decimal? n) => table.Cell().Padding(3).AlignRight().Text(n is null ? "—" : Q(n.Value)).FontSize(8);
                            H("Paciente"); H("Tratamiento"); HR("Valor"); HR("Abono"); H("Pago");
                            HR("Base Dra."); HR("12% Factura"); HR("Doctor"); HR("Clínica");
                            foreach (var l in d.Lineas)
                            {
                                C(l.PacienteNombre);
                                C(string.IsNullOrEmpty(l.Detalle) ? (l.TratamientoNombre ?? "—") : $"{l.TratamientoNombre ?? ""} · {l.Detalle}");
                                N(l.Valor); N(l.Abono); C(l.MetodoPago ?? (l.Tipo == "AJUSTE" ? "Ajuste" : "—"));
                                N(l.BaseDoctor); N(l.Iva); N(l.MontoDoctor); N(l.MontoClinica);
                            }
                            table.Cell().ColumnSpan(5).Padding(3).AlignRight().Text("Totales:").Bold().FontSize(8);
                            N(d.TotalBase); N(d.TotalIva);
                            table.Cell().Padding(3).AlignRight().Text(Q(d.TotalDoctor)).Bold().FontSize(8).FontColor(Teal);
                            table.Cell().Padding(3).AlignRight().Text(Q(d.TotalClinica)).Bold().FontSize(8).FontColor(Teal);
                        });
                        // Los doctores firman de recibido su hoja del día
                        if (d.OdontologoId is not null)
                        col.Item().PaddingTop(18).Row(r =>
                        {
                            r.RelativeItem();
                            r.ConstantItem(220).Column(f =>
                            {
                                f.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Darken1);
                                f.Item().AlignCenter().Text($"Recibí conforme: Dr(a). {d.OdontologoNombre}, {Q(d.TotalDoctor)}").FontSize(7);
                            });
                        });
                    }

                    col.Item().PaddingTop(14).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                    col.Item().PaddingTop(6).Row(r =>
                    {
                        r.RelativeItem();
                        r.ConstantItem(300).Column(box =>
                        {
                            Linea(box, "Total cobrado:", Q(rep.TotalCobrado));
                            Linea(box, "Total líquido doctores:", Q(rep.TotalGeneralDoctor));
                            Linea(box, "Total líquido clínica:", Q(rep.TotalGeneralClinica));
                            Linea(box, "(−) POS / transferencia / depósito:", Q(rep.TotalNoEfectivo));
                            Linea(box, "(−) Ajustes pagados (laboratorio, envíos):", Q(rep.TotalAjustes));
                            Linea(box, "Efectivo que debe quedar en caja:", Q(rep.EfectivoEnCaja));
                        });
                    });
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Reporte de honorarios · Clínicas Alegría · ").FontSize(7).FontColor(Colors.Grey.Medium);
                    t.Span($"{DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(7).FontColor(Colors.Grey.Medium);
                });
            });
        }).GeneratePdf();
    }

    private static void Linea(ColumnDescriptor box, string label, string valor)
        => box.Item().Row(r =>
        {
            r.RelativeItem().Text(label).FontSize(9);
            r.ConstantItem(90).AlignRight().Text(valor).Bold().FontSize(9);
        });

    private static string Q(decimal n) => $"Q {n:N2}";
}
