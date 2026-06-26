using DTOs.Liquidacion;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class LiquidacionPdfService
{
    private const string Teal = "#0d7377";

    public byte[] Generar(LiquidacionDto liq)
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
                    col.Item().Text($"Liquidación de Caja — {liq.SedeNombre}").FontSize(10);
                    col.Item().Text($"Fecha: {liq.Fecha:dd/MM/yyyy}   ·   Estado: {liq.Estado}").FontSize(9).FontColor(Colors.Grey.Darken1);
                    col.Item().PaddingTop(4).LineHorizontal(1).LineColor(Teal);
                });

                page.Content().PaddingVertical(8).Column(col =>
                {
                    var grupos = liq.Detalles
                        .GroupBy(d => d.OdontologoNombre ?? "—")
                        .OrderBy(g => g.Key);

                    foreach (var g in grupos)
                    {
                        col.Item().PaddingTop(8).Text($"Dr(a). {g.Key}").Bold().FontColor(Teal);
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(3); // paciente
                                c.RelativeColumn(3); // tratamiento
                                c.RelativeColumn(2); // valor
                                c.RelativeColumn(2); // abono
                                c.RelativeColumn(2); // pago
                                c.RelativeColumn(2); // doctor
                                c.RelativeColumn(2); // clinica
                            });

                            void Head(string t) => table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(t).Bold().FontSize(8);
                            Head("Paciente"); Head("Tratamiento"); Head("Valor"); Head("Abono"); Head("Pago"); Head("Doctor"); Head("Clínica");

                            foreach (var d in g)
                            {
                                table.Cell().Padding(3).Text(d.PacienteNombre).FontSize(8);
                                table.Cell().Padding(3).Text(d.TratamientoDesc ?? "—").FontSize(8);
                                table.Cell().Padding(3).Text(Q(d.Valor)).FontSize(8);
                                table.Cell().Padding(3).Text(Q(d.Abono)).FontSize(8);
                                table.Cell().Padding(3).Text(d.MetodoPago ?? "—").FontSize(8);
                                table.Cell().Padding(3).Text(Q(d.MontoDoctor)).FontSize(8);
                                table.Cell().Padding(3).Text(Q(d.MontoClinica)).FontSize(8);
                            }

                            // Subtotal por doctor
                            table.Cell().ColumnSpan(5).Padding(3).AlignRight().Text("Total doctor / clínica:").Bold().FontSize(8);
                            table.Cell().Padding(3).Text(Q(g.Sum(x => x.MontoDoctor))).Bold().FontSize(8).FontColor(Teal);
                            table.Cell().Padding(3).Text(Q(g.Sum(x => x.MontoClinica))).Bold().FontSize(8).FontColor(Teal);
                        });
                    }

                    // Resumen de caja
                    col.Item().PaddingTop(16).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                    col.Item().PaddingTop(6).Row(r =>
                    {
                        r.RelativeItem();
                        r.ConstantItem(220).Column(box =>
                        {
                            Linea(box, "Total general:", Q(liq.TotalGeneral));
                            Linea(box, "Efectivo esperado:", Q(liq.EfectivoEsperado));
                            if (liq.EfectivoContado.HasValue) Linea(box, "Efectivo contado:", Q(liq.EfectivoContado.Value));
                            if (liq.Diferencia.HasValue) Linea(box, "Diferencia:", Q(liq.Diferencia.Value));
                        });
                    });
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Generado por el sistema Clínicas Alegría — ").FontSize(7).FontColor(Colors.Grey.Medium);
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
