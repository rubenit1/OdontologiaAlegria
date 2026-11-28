using DTOs.CierreCaja;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class CierreCajaPdfService
{
    public byte[] Generar(CierreCajaDto c)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                page.Header().Element(Header);
                page.Content().Element(cnt => Contenido(cnt, c));
                page.Footer().Element(Footer);
            });
        }).GeneratePdf();

        static void Header(IContainer cnt) =>
            cnt.BorderBottom(1).BorderColor("#0d7377").PaddingBottom(10).Column(col =>
            {
                col.Item().AlignCenter().Text("CLÍNICAS ALEGRÍA")
                    .Bold().FontSize(18).FontColor("#0d7377");
                col.Item().AlignCenter().Text("Clínica Dental")
                    .FontSize(10).FontColor("#666666");
                col.Item().AlignCenter().PaddingTop(6)
                    .Text("CIERRE DE CAJA")
                    .Bold().FontSize(13).FontColor("#333333");
            });

        static void Contenido(IContainer cnt, CierreCajaDto c) =>
            cnt.PaddingTop(16).Column(col =>
            {
                col.Item().PaddingBottom(3).Text(t => { t.Span("Fecha del corte: ").Bold(); t.Span(c.Fecha.ToString("dd/MM/yyyy")); });
                col.Item().PaddingBottom(3).Text(t => { t.Span("Cerrado por: ").Bold(); t.Span(c.UsuarioNombre); });
                col.Item().PaddingBottom(12).Text(t => { t.Span("Fecha de cierre: ").Bold(); t.Span(c.FechaCierre.ToString("dd/MM/yyyy HH:mm")); });

                // Total general
                col.Item().PaddingBottom(14).Background("#f0fafa").Padding(12).Row(row =>
                {
                    row.RelativeItem().Column(x =>
                    {
                        x.Item().Text("Total recaudado").FontSize(9).FontColor("#555");
                        x.Item().Text($"Q {c.TotalGeneral:N2}").Bold().FontSize(15).FontColor("#0d7377");
                    });
                    row.RelativeItem().Column(x =>
                    {
                        x.Item().Text("Cantidad de pagos").FontSize(9).FontColor("#555");
                        x.Item().Text($"{c.CantidadPagos}").Bold().FontSize(15);
                    });
                });

                // Desglose por método
                col.Item().PaddingBottom(6).Text("Desglose por método de pago").Bold().FontSize(11).FontColor("#0d7377");
                col.Item().PaddingBottom(14).Table(t =>
                {
                    t.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(3);
                        cols.RelativeColumn(1.5f);
                        cols.RelativeColumn(2);
                    });
                    foreach (var h in new[] { "Método", "Pagos", "Total" })
                        t.Cell().Background("#0d7377").Padding(5).Text(h).Bold().FontColor("#fff").FontSize(9);

                    foreach (var d in c.Desglose)
                    {
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(d.MetodoPago).FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text($"{d.Cantidad}").FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text($"Q {d.Total:N2}").FontSize(9);
                    }
                    if (c.Desglose.Count == 0)
                        t.Cell().ColumnSpan(3).Padding(8).Text("Sin pagos en la fecha.").FontSize(9).FontColor("#888");
                });

                // Arqueo de efectivo
                col.Item().PaddingBottom(6).Text("Arqueo de efectivo").Bold().FontSize(11).FontColor("#0d7377");
                col.Item().Border(1).BorderColor("#ddd").Padding(12).Column(x =>
                {
                    // Desglose de salidas (cierres desde V5)
                    if (c.EfectivoRecibido is decimal recibido)
                    {
                        void L(string t, decimal v) => x.Item().PaddingBottom(4).Row(r =>
                        {
                            r.RelativeItem().Text(t).FontSize(10);
                            r.ConstantItem(110).AlignRight().Text($"Q {v:N2}").FontSize(10);
                        });
                        L("Efectivo recibido:", recibido);
                        L("(−) Pagado a doctores:", c.PagadoDoctores ?? 0);
                        L("(−) Ajustes pagados (laboratorio, envíos):", c.PagadoAjustes ?? 0);
                    }
                    x.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Efectivo esperado (sistema):").FontSize(10);
                        r.ConstantItem(110).AlignRight().Text($"Q {c.EfectivoEsperado:N2}").FontSize(10);
                    });
                    x.Item().PaddingTop(4).Row(r =>
                    {
                        r.RelativeItem().Text("Efectivo contado (físico):").FontSize(10);
                        r.ConstantItem(110).AlignRight().Text($"Q {c.EfectivoContado:N2}").FontSize(10);
                    });
                    x.Item().PaddingTop(6).BorderTop(0.5f).BorderColor("#ccc").PaddingTop(6).Row(r =>
                    {
                        r.RelativeItem().Text("Diferencia:").Bold().FontSize(10);
                        r.ConstantItem(110).AlignRight().Text($"Q {c.Diferencia:N2}").Bold().FontSize(10)
                            .FontColor(c.Diferencia == 0 ? "#16A34A" : (c.Diferencia < 0 ? "#DC2626" : "#D97706"));
                    });
                });

                if (!string.IsNullOrWhiteSpace(c.Observaciones))
                {
                    col.Item().PaddingTop(14).Text("Observaciones").Bold().FontSize(10).FontColor("#0d7377");
                    col.Item().PaddingTop(3).Text(c.Observaciones).FontSize(9).FontColor("#444");
                }

                // Volver a cerrar (P18): el motivo ya sale en Observaciones
                if (c.VecesReemplazado > 0)
                    col.Item().PaddingTop(6).Text($"Este cierre reemplaza a uno anterior ({c.VecesReemplazado}).")
                        .FontSize(9).FontColor("#444");

                // Firma
                col.Item().PaddingTop(40).AlignCenter().Width(220).Column(f =>
                {
                    f.Item().BorderTop(1).BorderColor("#333").PaddingTop(4)
                        .AlignCenter().Text(c.UsuarioNombre).FontSize(9);
                    f.Item().AlignCenter().Text("Responsable del cierre").FontSize(8).FontColor("#888");
                });
            });

        static void Footer(IContainer cnt) =>
            cnt.BorderTop(1).BorderColor("#ddd").PaddingTop(8).AlignCenter()
                .Text($"Documento generado el {DateTime.Now:dd/MM/yyyy HH:mm}")
                .FontSize(8).FontColor("#999");
    }
}
