using FullPos.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace FullPos.Services.Export;

public class ExportServiceChecks
{
    public byte[] ExportUnpaidChecksToExcel(List<Payment> checks, string userName)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("الشيكات غير المدفوعة");

        worksheet.View.RightToLeft = true;
        worksheet.Cells.Style.Font.Name = "Arial";

        // عنوان التقرير
        worksheet.Cells["A1:G1"].Merge = true;
        worksheet.Cells["A1"].Value = "تقرير الشيكات غير المدفوعة";
        worksheet.Cells["A1"].Style.Font.Bold = true;
        worksheet.Cells["A1"].Style.Font.Size = 18;
        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        // التاريخ واسم المستخدم
        worksheet.Cells["A2:G2"].Merge = true;
        worksheet.Cells["A2"].Value = $"تاريخ التصدير: {DateTime.Now.ToString("yyyy/MM/dd hh:mm tt", new System.Globalization.CultureInfo("ar-EG"))}";
        worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        worksheet.Cells["A2"].Style.Font.Size = 18;



        // رؤوس الأعمدة
        int startRow = 5;
        string[] headers = { "رقم الشيك", "تاريخ الاستحقاق", "المبلغ", "الحالة", "اسم العميل", "رقم الفاتورة", "تاريخ الفاتورة" };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cells[startRow, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(91, 155, 213));
            cell.Style.Font.Color.SetColor(Color.White);
            cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
        }

        worksheet.Cells[startRow, 1, startRow, headers.Length].AutoFilter = true;
        worksheet.View.FreezePanes(startRow + 1, 1);

        // البيانات
        int row = startRow + 1;
        foreach (var check in checks)
        {
            worksheet.Cells[row, 1].Value = check.ChequeNumber ?? "-";
            worksheet.Cells[row, 2].Value = check.ChequeDueDate?.ToString("yyyy/MM/dd") ?? "-";
            worksheet.Cells[row, 3].Value = check.Amount;
            worksheet.Cells[row, 4].Value = check.IsPaid ? "مدفوع" : "غير مدفوع";
            worksheet.Cells[row, 5].Value = check.Invoice?.Customer?.Name ?? "غير معروف";
            worksheet.Cells[row, 6].Value = check.InvoiceId;
            worksheet.Cells[row, 7].Value = check.Invoice?.InvoiceDate.ToString("yyyy/MM/dd") ?? "-";

            for (int col = 1; col <= headers.Length; col++)
            {
                var cell = worksheet.Cells[row, col];
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                if (col == 3)
                    cell.Style.Numberformat.Format = "#,##0.00";
            }

            row++;
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
        worksheet.PrinterSettings.FitToPage = true;
        worksheet.PrinterSettings.FitToWidth = 1;

        return package.GetAsByteArray();
    }
}

