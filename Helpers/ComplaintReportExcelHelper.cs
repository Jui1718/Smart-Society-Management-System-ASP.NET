using ClosedXML.Excel;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class ComplaintReportExcelHelper
    {
        public static byte[] Generate(List<Complaint> complaints)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Complaints");

            worksheet.Cell(1, 1).Value = "Title";
            worksheet.Cell(1, 2).Value = "Category";
            worksheet.Cell(1, 3).Value = "Raised By";
            worksheet.Cell(1, 4).Value = "Status";
            worksheet.Cell(1, 5).Value = "Raised Date";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

            int row = 2;
            foreach (var c in complaints)
            {
                worksheet.Cell(row, 1).Value = c.Title;
                worksheet.Cell(row, 2).Value = c.Category;
                worksheet.Cell(row, 3).Value = c.Resident?.FullName ?? "-";
                worksheet.Cell(row, 4).Value = c.Status;
                worksheet.Cell(row, 5).Value = c.RaisedDate.ToString("dd-MMM-yyyy");
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}