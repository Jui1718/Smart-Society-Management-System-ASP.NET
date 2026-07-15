using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class ResidentReportPdfHelper
    {
        public static byte[] Generate(List<Resident> residents)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text("Resident Report").FontSize(18).Bold();

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Name").Bold();
                            header.Cell().Text("Email").Bold();
                            header.Cell().Text("Flat").Bold();
                            header.Cell().Text("Type").Bold();
                            header.Cell().Text("Status").Bold();
                        });

                        foreach (var r in residents)
                        {
                            table.Cell().Text(r.FullName);
                            table.Cell().Text(r.Email);
                            table.Cell().Text(r.Flat?.FlatNumber ?? "-");
                            table.Cell().Text(r.ResidentType);
                            table.Cell().Text(r.Status);
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.Now.ToString("dd-MMM-yyyy HH:mm"));
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}