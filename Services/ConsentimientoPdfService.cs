using DTOs.Consentimiento;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class ConsentimientoPdfService
{
    public byte[] Generar(ConsentimientoDto c, string textoLegal)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));

                page.Header().Element(Header);
                page.Content().Element(cnt => Contenido(cnt, c, textoLegal));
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
                    .Text("CONSENTIMIENTO INFORMADO")
                    .Bold().FontSize(13).FontColor("#333333");
            });

        static void Contenido(IContainer cnt, ConsentimientoDto c, string textoLegal) =>
            cnt.PaddingTop(16).Column(col =>
            {
                // Info paciente y doctor
                col.Item().Table(t =>
                {
                    t.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn();
                        cols.RelativeColumn();
                    });

                    t.Cell().PaddingBottom(4).Column(d =>
                    {
                        d.Item().Text("Paciente:").Bold().FontSize(9).FontColor("#555");
                        d.Item().Text(c.PacienteNombre).FontSize(11).Bold();
                    });

                    t.Cell().PaddingBottom(4).AlignRight().Column(d =>
                    {
                        d.Item().Text("Fecha:").Bold().FontSize(9).FontColor("#555");
                        d.Item().Text(c.Fecha.ToString("dd 'de' MMMM 'de' yyyy",
                            new System.Globalization.CultureInfo("es-GT")));
                    });

                    t.Cell().Column(d =>
                    {
                        d.Item().Text("Odontólogo(a):").Bold().FontSize(9).FontColor("#555");
                        d.Item().Text(c.OdontologoNombre);
                    });

                    t.Cell().AlignRight().Column(d =>
                    {
                        d.Item().Text("Tipo:").Bold().FontSize(9).FontColor("#555");
                        d.Item().Text(c.TipoNombre).Bold().FontColor("#0d7377");
                    });
                });

                col.Item().PaddingTop(12).BorderBottom(0.5f).BorderColor("#cccccc");

                // Texto legal
                col.Item().PaddingTop(14).Text(textoLegal)
                    .FontSize(10).LineHeight(1.5f);

                // Observaciones
                if (!string.IsNullOrWhiteSpace(c.Observaciones))
                {
                    col.Item().PaddingTop(12).Column(obs =>
                    {
                        obs.Item().Text("Observaciones del profesional:").Bold().FontSize(9).FontColor("#555");
                        obs.Item().Text(c.Observaciones).Italic();
                    });
                }

                col.Item().PaddingTop(20).BorderTop(0.5f).BorderColor("#cccccc");

                // Firma
                col.Item().PaddingTop(16).Row(row =>
                {
                    // Firma del paciente (imagen canvas)
                    row.RelativeItem().Column(firma =>
                    {
                        if (!string.IsNullOrWhiteSpace(c.FirmaBase64))
                        {
                            var dataUrl = c.FirmaBase64;
                            var base64 = dataUrl.Contains(',')
                                ? dataUrl.Split(',')[1]
                                : dataUrl;
                            try
                            {
                                var firmaBytes = Convert.FromBase64String(base64);
                                firma.Item().Height(80).Image(firmaBytes).FitArea();
                            }
                            catch
                            {
                                firma.Item().Height(60);
                            }
                        }
                        else
                        {
                            firma.Item().Height(60);
                        }

                        firma.Item().BorderTop(0.5f).BorderColor("#333333");
                        firma.Item().PaddingTop(4).Text(c.PacienteNombre).FontSize(9);
                        firma.Item().Text("Firma del Paciente").FontSize(8).FontColor("#888");
                    });

                    row.ConstantItem(40);

                    // Espacio firma doctor
                    row.RelativeItem().Column(firma =>
                    {
                        firma.Item().Height(60);
                        firma.Item().BorderTop(0.5f).BorderColor("#333333");
                        firma.Item().PaddingTop(4).Text(c.OdontologoNombre).FontSize(9);
                        firma.Item().Text("Firma del Profesional").FontSize(8).FontColor("#888");
                    });
                });

                // No. documento
                col.Item().PaddingTop(12).AlignRight()
                    .Text($"Documento No. {c.Id:D6}")
                    .FontSize(8).FontColor("#aaa");
            });

        static void Footer(IContainer cnt) =>
            cnt.BorderTop(0.5f).BorderColor("#cccccc").PaddingTop(4).AlignCenter()
                .Text("Este consentimiento fue firmado digitalmente en Clínicas Alegría.")
                .FontSize(7).FontColor("#999999");
    }
}
