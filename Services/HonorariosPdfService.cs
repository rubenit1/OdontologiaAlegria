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
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(t => t.FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Text("CLÍNICAS ALEGRÍA").FontSize(15).Bold().FontColor(Teal);
                    col.Item().Text($"Honorarios por Doctor — {rep.SedeNombre}").FontSize(10);
                    col.Item().Text($"Fecha: {rep.Fecha:dd/MM/yyyy}").FontSize(9).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(4).LineHorizontal(1).LineColor(Teal);
                });

                page.Content().PaddingVertical(8).Column(col =>
                {
                    foreach (var d in rep.Doctores)
                    {
                        col.Item().PaddingTop(8).Text($"Dr(a). {d.OdontologoNombre}").Bold().FontColor(Teal);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3); c.RelativeColumn(3);
                                c.RelativeColumn(2); c.RelativeColumn(2);
                                c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(2);
                            });
                            void H(string t) => table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(t).Bold().FontSize(8);
                            H("Paciente"); H("Tratamiento"); H("Valor"); H("Abono"); H("Pago"); H("Doctor"); H("Clínica");
                            foreach (var l in d.Lineas)
                            {
                                table.Cell().Padding(3).Text(l.PacienteNombre).FontSize(8);
                                table.Cell().Padding(3).Text(l.TratamientoNombre ?? "—").FontSize(8);
                                table.Cell().Padding(3).Text(Q(l.Valor)).FontSize(8);
                                table.Cell().Padding(3).Text(Q(l.Abono)).FontSize(8);
                                table.Cell().Padding(3).Text(l.MetodoPago ?? "—").FontSize(8);
                                table.Cell().Padding(3).Text(Q(l.MontoDoctor)).FontSize(8);
                                table.Cell().Padding(3).Text(Q(l.MontoClinica)).FontSize(8);
                            }
                            table.Cell().ColumnSpan(5).Padding(3).AlignRight().Text("Total líquido doctor / clínica:").Bold().FontSize(8);
                            table.Cell().Padding(3).Text(Q(d.TotalDoctor)).Bold().FontSize(8).FontColor(Teal);
                            table.Cell().Padding(3).Text(Q(d.TotalClinica)).Bold().FontSize(8).FontColor(Teal);
                        });
                    }

                    col.Item().PaddingTop(14).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                    col.Item().PaddingTop(6).Row(r =>
                    {
                        r.RelativeItem();
                        r.ConstantItem(240).Column(box =>
                        {
                            Linea(box, "Total doctores:", Q(rep.TotalGeneralDoctor));
                            Linea(box, "Total clínica:", Q(rep.TotalGeneralClinica));
                        });
                    });
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Reporte de honorarios — Clínicas Alegría — ").FontSize(7).FontColor(Colors.Grey.Medium);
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
