using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class VisitorReportPdfHelper
    {
        public static byte[] Generate(List<Visitor> visitors)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.Header().Text("Visitor Report").FontSize(18).Bold();

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Visitor Name").Bold();
                            header.Cell().Text("Phone").Bold();
                            header.Cell().Text("Purpose").Bold();
                            header.Cell().Text("Flat").Bold();
                            header.Cell().Text("Status").Bold();
                        });

                        foreach (var v in visitors)
                        {
                            table.Cell().Text(v.VisitorName);
                            table.Cell().Text(v.PhoneNumber);
                            table.Cell().Text(v.Purpose);
                            table.Cell().Text(v.Flat?.FlatNumber ?? "-");
                            table.Cell().Text(v.Status);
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