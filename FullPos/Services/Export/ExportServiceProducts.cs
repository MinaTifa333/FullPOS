using FullPos.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;

namespace FullPos.Services.Export
{
    public class ExportServiceProducts
    {
        public byte[] ExportProductsToExcel(List<Product> products, string userName)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("تقرير المنتجات");

            worksheet.View.RightToLeft = true;
            worksheet.Cells.Style.Font.Name = "Arial";

            // عنوان التقرير
            worksheet.Cells["A1:H1"].Merge = true;
            worksheet.Cells["A1"].Value = "تقرير المنتجات";
            worksheet.Cells["A1"].Style.Font.Bold = true;
            worksheet.Cells["A1"].Style.Font.Size = 18;
            worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // التاريخ (بالعربية)
            worksheet.Cells["A2:H2"].Merge = true;
            worksheet.Cells["A2"].Value = $"تاريخ التصدير: {DateTime.Now.ToString("yyyy/MM/dd hh:mm tt", new System.Globalization.CultureInfo("ar-EG"))}";
            worksheet.Cells["A2"].Style.Font.Size = 12;
            worksheet.Cells["A2"].Style.Font.Italic = true;
            worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // اسم المستخدم
            worksheet.Cells["A3:H3"].Merge = true;
            worksheet.Cells["A3"].Value = $"تم التصدير بواسطة: {userName}";
            worksheet.Cells["A3"].Style.Font.Size = 12;
            worksheet.Cells["A3"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // رؤوس الأعمدة
            int startRow = 5;
            string[] headers = { "الاسم", "الباركود", "التصنيف", "سعر الشراء", "سعر الجملة", "سعر القطاعي", "الكمية الإجمالية", "تفاصيل الفروع" };
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[startRow, i + 1];
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Size = 12;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(91, 155, 213)); // أزرق
                cell.Style.Font.Color.SetColor(Color.White); // خط أبيض
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            // تفعيل الفلاتر
            worksheet.Cells[startRow, 1, startRow, headers.Length].AutoFilter = true;

            worksheet.View.FreezePanes(startRow + 1, 1);

            // البيانات
            int row = startRow + 1;
            foreach (var p in products)
            {
                worksheet.Cells[row, 1].Value = p.Name;
                worksheet.Cells[row, 2].Value = p.Barcode;
                worksheet.Cells[row, 3].Value = p.Category?.Name ?? "بدون تصنيف";
                worksheet.Cells[row, 4].Value = p.PurchasePrice;
                worksheet.Cells[row, 5].Value = p.WholesalePrice;
                worksheet.Cells[row, 6].Value = p.RetailPrice;
                worksheet.Cells[row, 7].Value = p.QuantityInStock;
                var stockDetails = p.ProductStocks?.Any() == true
                    ? string.Join(" | ", p.ProductStocks.Select(s => $"{s.Outlet?.Name}: {s.Quantity}"))
                    : "لا يوجد";
                worksheet.Cells[row, 8].Value = stockDetails;

                for (int col = 1; col <= headers.Length; col++)
                {
                    var cell = worksheet.Cells[row, col];
                    cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    if (col is 4 or 5 or 6)
                        cell.Style.Numberformat.Format = "#,##0.00";
                    else if (col == 7)
                        cell.Style.Numberformat.Format = "#,##0";
                }

                // تمييز الكميات = 0 باللون الأحمر
                if (p.ProductStocks?.Any(s => s.Quantity == 0) == true)
                {
                    worksheet.Cells[row, 8].Style.Font.Color.SetColor(Color.Red);
                }

                // صفوف متدرجة
                if (row % 2 == 0)
                {
                    worksheet.Cells[row, 1, row, headers.Length].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[row, 1, row, headers.Length].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(221, 235, 247)); // صف أزرق فاتح
                }
                else
                {
                    worksheet.Cells[row, 1, row, headers.Length].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[row, 1, row, headers.Length].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(242, 242, 242)); // رمادي خفيف
                }

                worksheet.Row(row).Height = 22;
                row++;
            }

            // إجمالي المنتجات
            worksheet.Cells[row, 1, row, 6].Merge = true;
            worksheet.Cells[row, 1].Value = "إجمالي المنتجات:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

            worksheet.Cells[row, 7].Value = products.Sum(p => p.QuantityInStock);
            worksheet.Cells[row, 7].Style.Font.Bold = true;
            worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";
            worksheet.Cells[row, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells[row, 1, row, headers.Length].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[row, 1, row, headers.Length].Style.Fill.BackgroundColor.SetColor(Color.LightYellow);
            worksheet.Cells[row, 1, row, headers.Length].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            // التنسيق النهائي
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // إعدادات الطباعة
            worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
            worksheet.PrinterSettings.PaperSize = ePaperSize.A4;
            worksheet.PrinterSettings.FitToPage = true;
            worksheet.PrinterSettings.FitToWidth = 1;
            worksheet.PrinterSettings.FitToHeight = 0;

            // Margins
            worksheet.PrinterSettings.TopMargin = 0.5M;
            worksheet.PrinterSettings.BottomMargin = 0.5M;
            worksheet.PrinterSettings.LeftMargin = 0.5M;
            worksheet.PrinterSettings.RightMargin = 0.5M;

            // ترويسة وتذييل
            worksheet.HeaderFooter.OddHeader.RightAlignedText = "تقرير المنتجات";
            worksheet.HeaderFooter.OddFooter.LeftAlignedText = $"المستخدم: {userName}";
            worksheet.HeaderFooter.OddFooter.CenteredText = "صفحة &P من &N";
            worksheet.HeaderFooter.OddFooter.RightAlignedText = $"التاريخ: {DateTime.Now:yyyy/MM/dd}";

            return package.GetAsByteArray();
        }
    }
}
