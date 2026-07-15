using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class MaintenanceReportPdfHelper
    {
        public static byte[] Generate(List<MaintenancePayment> payments)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));
                    page.Header().Text("Maintenance Report").FontSize(18).Bold();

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
                            header.Cell().Text("Resident").Bold();
                            header.Cell().Text("Billing Month").Bold();
                            header.Cell().Text("Amount").Bold();
                            header.Cell().Text("Status").Bold();
                            header.Cell().Text("Due Date").Bold();
                        });

                        foreach (var p in payments)
                        {
                            table.Cell().Text(p.Resident?.FullName ?? "-");
                            table.Cell().Text(p.BillingMonth);
                            table.Cell().Text($"Rs. {p.Amount:N2}");
                            table.Cell().Text(p.Status);
                            table.Cell().Text(p.DueDate.ToString("dd-MMM-yyyy"));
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