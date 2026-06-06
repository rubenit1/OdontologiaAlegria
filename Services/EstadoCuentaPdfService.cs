using DTOs.EstadoCuenta;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class EstadoCuentaPdfService
{
    public byte[] Generar(EstadoCuentaDto c)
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
                    .Text("ESTADO DE CUENTA")
                    .Bold().FontSize(13).FontColor("#333333");
            });

        static void Contenido(IContainer cnt, EstadoCuentaDto c) =>
            cnt.PaddingTop(16).Column(col =>
            {
                col.Item().PaddingBottom(4).Text(t =>
                {
                    t.Span("Paciente: ").Bold();
                    t.Span(c.PacienteNombre);
                });
                col.Item().PaddingBottom(12).Text(t =>
                {
                    t.Span("Fecha de emisión: ").Bold();
                    t.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                });

                // Resumen
                col.Item().PaddingBottom(14).Background("#f0fafa").Padding(12).Row(row =>
                {
                    row.RelativeItem().Column(x =>
                    {
                        x.Item().Text("Total facturado").FontSize(9).FontColor("#555");
                        x.Item().Text($"Q {c.TotalFacturado:N2}").Bold().FontSize(13);
                    });
                    row.RelativeItem().Column(x =>
                    {
                        x.Item().Text("Total pagado").FontSize(9).FontColor("#555");
                        x.Item().Text($"Q {c.TotalPagado:N2}").Bold().FontSize(13).FontColor("#16A34A");
                    });
                    row.RelativeItem().Column(x =>
                    {
                        x.Item().Text("Saldo pendiente").FontSize(9).FontColor("#555");
                        x.Item().Text($"Q {c.SaldoPendiente:N2}").Bold().FontSize(13)
                            .FontColor(c.SaldoPendiente > 0 ? "#DC2626" : "#16A34A");
                    });
                });

                // Planes
                col.Item().PaddingBottom(6).Text("Planes de tratamiento").Bold().FontSize(11).FontColor("#0d7377");
                col.Item().PaddingBottom(14).Table(t =>
                {
                    t.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(3);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1.3f);
                        cols.RelativeColumn(1.3f);
                        cols.RelativeColumn(1.3f);
                    });

                    foreach (var h in new[] { "Plan", "Estatus", "Total", "Pagado", "Saldo" })
                        t.Cell().Background("#0d7377").Padding(5).Text(h).Bold().FontColor("#fff").FontSize(9);

                    foreach (var p in c.Planes)
                    {
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(p.NombrePlan).FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(p.Estatus).FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text($"Q {p.TotalFinal:N2}").FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text($"Q {p.Pagado:N2}").FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text($"Q {p.Saldo:N2}").FontSize(9);
                    }

                    if (c.Planes.Count == 0)
                        t.Cell().ColumnSpan(5).Padding(8).Text("Sin planes facturables.").FontSize(9).FontColor("#888");
                });

                // Pagos
                col.Item().PaddingBottom(6).Text("Historial de pagos").Bold().FontSize(11).FontColor("#0d7377");
                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(1.6f);
                        cols.RelativeColumn(2);
                        cols.RelativeColumn(1.5f);
                        cols.RelativeColumn(1.5f);
                        cols.RelativeColumn(1.4f);
                    });

                    foreach (var h in new[] { "Fecha", "Plan", "Método", "Estado", "Monto" })
                        t.Cell().Background("#0d7377").Padding(5).Text(h).Bold().FontColor("#fff").FontSize(9);

                    foreach (var p in c.Pagos)
                    {
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(p.FechaPago?.ToString("dd/MM/yyyy") ?? "—").FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(p.NombrePlan ?? "General").FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(p.MetodoPago).FontSize(9);
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text(p.Estado).FontSize(9)
                            .FontColor(p.Estado == "Anulado" ? "#DC2626" : "#333");
                        t.Cell().BorderBottom(0.5f).BorderColor("#ddd").Padding(5).Text($"Q {p.Monto:N2}").FontSize(9);
                    }

                    if (c.Pagos.Count == 0)
                        t.Cell().ColumnSpan(5).Padding(8).Text("Sin pagos registrados.").FontSize(9).FontColor("#888");
                });
            });

        static void Footer(IContainer cnt) =>
            cnt.BorderTop(1).BorderColor("#ddd").PaddingTop(8).Row(row =>
            {
                row.RelativeItem().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}")
                    .FontSize(8).FontColor("#999");
                row.RelativeItem().AlignRight().Text(t =>
                {
                    t.Span("Página ").FontSize(8).FontColor("#999");
                    t.CurrentPageNumber().FontSize(8).FontColor("#999");
                    t.Span(" de ").FontSize(8).FontColor("#999");
                    t.TotalPages().FontSize(8).FontColor("#999");
                });
            });
    }
}
