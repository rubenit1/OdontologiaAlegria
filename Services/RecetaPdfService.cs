using DTOs.Receta;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class RecetaPdfService
{
    public byte[] Generar(RecetaDto receta)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9));

                page.Header().Element(Header);
                page.Content().Element(c => Contenido(c, receta));
                page.Footer().Element(Footer);
            });
        }).GeneratePdf();

        static void Header(IContainer c) =>
            c.BorderBottom(1).BorderColor("#0d7377").PaddingBottom(8).Column(col =>
            {
                col.Item().AlignCenter().Text("CLÍNICAS ALEGRÍA")
                    .Bold().FontSize(16).FontColor("#0d7377");
                col.Item().AlignCenter().Text("Clínica Dental")
                    .FontSize(9).FontColor("#666666");
            });

        static void Contenido(IContainer c, RecetaDto receta) =>
            c.PaddingTop(12).Column(col =>
            {
                // Info doctor + fecha
                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(d =>
                    {
                        d.Item().Text(t =>
                        {
                            t.Span("Dr(a). ").Bold();
                            t.Span(receta.OdontologoNombre);
                        });
                        if (!string.IsNullOrWhiteSpace(receta.OdontologoMatricula))
                            d.Item().Text($"Matrícula: {receta.OdontologoMatricula}").FontColor("#555");
                    });
                    row.ConstantItem(120).AlignRight().Column(d =>
                    {
                        d.Item().Text(t =>
                        {
                            t.Span("Fecha: ").Bold();
                            t.Span(receta.Fecha.ToString("dd/MM/yyyy"));
                        });
                        d.Item().Text(t =>
                        {
                            t.Span("No. ").Bold();
                            t.Span(receta.Id.ToString("D4"));
                        });
                    });
                });

                col.Item().PaddingTop(8).BorderBottom(0.5f).BorderColor("#cccccc");

                // Paciente
                col.Item().PaddingTop(8).Row(row =>
                {
                    row.RelativeItem().Text(t =>
                    {
                        t.Span("Paciente: ").Bold();
                        t.Span(receta.PacienteNombre);
                    });
                });

                if (!string.IsNullOrWhiteSpace(receta.Diagnostico))
                    col.Item().PaddingTop(4).Text(t =>
                    {
                        t.Span("Dx: ").Bold();
                        t.Span(receta.Diagnostico);
                    });

                // Símbolo Rx
                col.Item().PaddingTop(12).Text("℞").FontSize(22).Bold().FontColor("#0d7377");

                // Medicamentos
                foreach (var item in receta.Items)
                {
                    col.Item().PaddingTop(8).Column(med =>
                    {
                        med.Item().Text($"{item.Orden}. {item.NombreMedicamento} — {item.Dosis}")
                            .Bold().FontSize(10);
                        med.Item().PaddingLeft(12).Text(
                            $"{item.Frecuencia}  ·  Duración: {item.Duracion}").FontColor("#333");
                        if (!string.IsNullOrWhiteSpace(item.Instrucciones))
                            med.Item().PaddingLeft(12).Text(item.Instrucciones).Italic().FontColor("#555");
                    });
                }

                // Indicaciones generales
                if (!string.IsNullOrWhiteSpace(receta.IndicacionesGenerales))
                {
                    col.Item().PaddingTop(14).BorderTop(0.5f).BorderColor("#cccccc").PaddingTop(8);
                    col.Item().Text(t =>
                    {
                        t.Span("Indicaciones: ").Bold();
                        t.Span(receta.IndicacionesGenerales);
                    });
                }

                // Espacio para firma
                col.Item().PaddingTop(30).AlignRight().Width(120).Column(firma =>
                {
                    firma.Item().BorderTop(0.5f).BorderColor("#333333");
                    firma.Item().AlignCenter().PaddingTop(4)
                        .Text($"Dr(a). {receta.OdontologoNombre}").FontSize(8);
                    firma.Item().AlignCenter().Text("Firma y Sello").FontSize(8).FontColor("#888");
                });

                // Código de verificación de integridad
                if (!string.IsNullOrWhiteSpace(receta.CodigoVerificacion))
                {
                    col.Item().PaddingTop(18).Background("#f0fafa").Padding(10).Row(row =>
                    {
                        row.RelativeItem().Column(v =>
                        {
                            v.Item().Text("CÓDIGO DE VERIFICACIÓN").FontSize(7).Bold().FontColor("#0d7377");
                            v.Item().Text(receta.CodigoVerificacion).FontSize(13).Bold().FontColor("#333");
                            v.Item().Text("Verifica la autenticidad en: clinicas-alegria.vercel.app/#/verificar-receta")
                                .FontSize(7).FontColor("#888");
                            v.Item().Text("Requiere este código y el DPI del paciente.")
                                .FontSize(7).FontColor("#888");
                        });
                    });
                }
            });

        static void Footer(IContainer c) =>
            c.BorderTop(0.5f).BorderColor("#cccccc").PaddingTop(4).AlignCenter()
                .Text("Este documento es válido únicamente con firma y sello del profesional.")
                .FontSize(7).FontColor("#999999");
    }
}
