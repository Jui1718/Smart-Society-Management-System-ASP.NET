using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class ReceiptPdfHelper
    {
        public static byte[] GenerateReceipt(MaintenancePayment payment)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text("Smart Society Management System")
                        .FontSize(18).Bold().FontColor(Colors.Blue.Darken2);

                    page.Content().PaddingVertical(15).Column(column =>
                    {
                        column.Item().Text("Maintenance Payment Receipt").FontSize(14).Bold();
                        column.Item().PaddingTop(10);

                        column.Item().Text($"Receipt No: {payment.PaymentId}");
                        column.Item().Text($"Resident Name: {payment.Resident?.FullName}");
                        column.Item().Text($"Flat Number: {payment.Resident?.Flat?.FlatNumber}");
                        column.Item().Text($"Billing Month: {payment.BillingMonth}");
                        column.Item().Text($"Amount Paid: Rs. {payment.Amount:N2}");
                        column.Item().Text($"Payment Date: {payment.PaymentDate:dd-MMM-yyyy}");
                        column.Item().Text($"Status: {payment.Status}");

                        column.Item().PaddingTop(20).Text("Thank you for your payment.")
                            .Italic().FontColor(Colors.Grey.Darken1);
                    });

                    page.Footer().AlignCenter().Text("This is a system-generated receipt.")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });

            return document.GeneratePdf();
        }
    }
}