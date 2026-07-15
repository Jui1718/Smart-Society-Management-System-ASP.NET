using ClosedXML.Excel;
using SmartSocietyManagementSystem.Models;

namespace SmartSocietyManagementSystem.Helpers
{
    public static class ResidentReportExcelHelper
    {
        public static byte[] Generate(List<Resident> residents)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Residents");

            worksheet.Cell(1, 1).Value = "Name";
            worksheet.Cell(1, 2).Value = "Email";
            worksheet.Cell(1, 3).Value = "Phone";
            worksheet.Cell(1, 4).Value = "Flat";
            worksheet.Cell(1, 5).Value = "Type";
            worksheet.Cell(1, 6).Value = "Status";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

            int row = 2;
            foreach (var r in residents)
            {
                worksheet.Cell(row, 1).Value = r.FullName;
                worksheet.Cell(row, 2).Value = r.Email;
                worksheet.Cell(row, 3).Value = r.PhoneNumber;
                worksheet.Cell(row, 4).Value = r.Flat?.FlatNumber ?? "-";
                worksheet.Cell(row, 5).Value = r.ResidentType;
                worksheet.Cell(row, 6).Value = r.Status;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}