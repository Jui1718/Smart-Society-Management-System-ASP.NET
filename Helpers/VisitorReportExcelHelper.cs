using ClosedXML.Excel;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class VisitorReportExcelHelper
    {
        public static byte[] Generate(List<Visitor> visitors)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Visitors");

            worksheet.Cell(1, 1).Value = "Visitor Name";
            worksheet.Cell(1, 2).Value = "Phone";
            worksheet.Cell(1, 3).Value = "Purpose";
            worksheet.Cell(1, 4).Value = "Flat";
            worksheet.Cell(1, 5).Value = "Status";
            worksheet.Cell(1, 6).Value = "Entry Time";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

            int row = 2;
            foreach (var v in visitors)
            {
                worksheet.Cell(row, 1).Value = v.VisitorName;
                worksheet.Cell(row, 2).Value = v.PhoneNumber;
                worksheet.Cell(row, 3).Value = v.Purpose;
                worksheet.Cell(row, 4).Value = v.Flat?.FlatNumber ?? "-";
                worksheet.Cell(row, 5).Value = v.Status;
                worksheet.Cell(row, 6).Value = v.EntryTime?.ToString("dd-MMM-yyyy hh:mm tt") ?? "-";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}