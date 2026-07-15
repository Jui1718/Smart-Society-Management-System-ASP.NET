using ClosedXML.Excel;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class MaintenanceReportExcelHelper
    {
        public static byte[] Generate(List<MaintenancePayment> payments)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Maintenance");

            worksheet.Cell(1, 1).Value = "Resident";
            worksheet.Cell(1, 2).Value = "Billing Month";
            worksheet.Cell(1, 3).Value = "Amount";
            worksheet.Cell(1, 4).Value = "Status";
            worksheet.Cell(1, 5).Value = "Due Date";
            worksheet.Cell(1, 6).Value = "Payment Date";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

            int row = 2;
            foreach (var p in payments)
            {
                worksheet.Cell(row, 1).Value = p.Resident?.FullName ?? "-";
                worksheet.Cell(row, 2).Value = p.BillingMonth;
                worksheet.Cell(row, 3).Value = p.Amount;
                worksheet.Cell(row, 4).Value = p.Status;
                worksheet.Cell(row, 5).Value = p.DueDate.ToString("dd-MMM-yyyy");
                worksheet.Cell(row, 6).Value = p.PaymentDate?.ToString("dd-MMM-yyyy") ?? "-";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}