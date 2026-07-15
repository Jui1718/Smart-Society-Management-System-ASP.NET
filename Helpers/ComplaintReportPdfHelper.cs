using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class ComplaintReportPdfHelper
    {
        public static byte[] Generate(List<Complaint> complaints)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.Header().Text("Complaint Report").FontSize(18).Bold();

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Title").Bold();
                            header.Cell().Text("Category").Bold();
                            header.Cell().Text("Raised By").Bold();
                            header.Cell().Text("Status").Bold();
                        });

                        foreach (var c in complaints)
                        {
                            table.Cell().Text(c.Title);
                            table.Cell().Text(c.Category);
                            table.Cell().Text(c.Resident?.FullName ?? "-");
                            table.Cell().Text(c.Status);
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