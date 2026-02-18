using FullPos.Models;
using FullPos.Services.DTO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace FullPos.Services.Export;

public class ExportServiceCustomers
{
    public byte[] ExportCustomerInvoicesToExcel(List<CustomerWithInvoicesReportDto> customers, string userName, bool includeDetails)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("تقرير العملاء");

        int row = 1;

        // عنوان التقرير
        worksheet.Cells[row, 1].Value = "تقرير العملاء حسب الفواتير";
        worksheet.Cells[row, 1, row, 8].Merge = true;
        worksheet.Cells[row, 1, row, 8].Style.Font.Size = 16;
        worksheet.Cells[row, 1, row, 8].Style.Font.Bold = true;
        worksheet.Cells[row, 1, row, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        row++;

        worksheet.Cells[row, 1].Value = $"تاريخ التصدير: {DateTime.Now:yyyy/MM/dd HH:mm}";
        worksheet.Cells[row, 1, row, 8].Merge = true;
        worksheet.Cells[row, 1, row, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        row++;

        worksheet.Cells[row, 1].Value = $"تم التصدير بواسطة: {userName}";
        worksheet.Cells[row, 1, row, 8].Merge = true;
        worksheet.Cells[row, 1, row, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        row += 2;

        decimal totalAllTotalAmount = 0m;
        decimal totalAllPaid = 0m;
        decimal totalAllRemaining = 0m;

        foreach (var customer in customers)
        {
            // عنوان العميل
            worksheet.Cells[row, 1].Value = $"العميل: {customer.CustomerName}";
            worksheet.Cells[row, 1, row, 8].Merge = true;
            worksheet.Cells[row, 1, row, 8].Style.Font.Bold = true;
            worksheet.Cells[row, 1, row, 8].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[row, 1, row, 8].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            worksheet.Cells[row, 1, row, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            row++;

            // رؤوس الفاتورة
            worksheet.Cells[row, 1].Value = "رقم الفاتورة";
            worksheet.Cells[row, 2].Value = "تاريخ الفاتورة";
            worksheet.Cells[row, 3].Value = "الإجمالي";
            worksheet.Cells[row, 4].Value = "المدفوع";
            worksheet.Cells[row, 5].Value = "المتبقي";

            using (var header = worksheet.Cells[row, 1, row, 5])
            {
                header.Style.Font.Bold = true;
                header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                header.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
                header.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            row++;

            foreach (var invoice in customer.Invoices)
            {
                worksheet.Cells[row, 1].Value = invoice.InvoiceId;
                worksheet.Cells[row, 2].Value = invoice.Date.ToString("yyyy/MM/dd");
                worksheet.Cells[row, 3].Value = invoice.TotalAmount;
                worksheet.Cells[row, 4].Value = invoice.Paid;
                worksheet.Cells[row, 5].Value = invoice.Remaining;

                worksheet.Cells[row, 3, row, 5].Style.Numberformat.Format = "#,##0.00";
                worksheet.Cells[row, 1, row, 5].Style.Border.BorderAround(ExcelBorderStyle.Dotted);
                worksheet.Cells[row, 3, row, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                worksheet.Cells[row, 1, row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                row++;

                if (includeDetails && invoice.InvoiceItems?.Any() == true)
                {
                    // رؤوس التفاصيل
                    worksheet.Cells[row, 2].Value = "المنتج";
                    worksheet.Cells[row, 3].Value = "الكمية";
                    worksheet.Cells[row, 4].Value = "سعر الوحدة";
                    worksheet.Cells[row, 5].Value = "الإجمالي";

                    using (var itemHeader = worksheet.Cells[row, 2, row, 5])
                    {
                        itemHeader.Style.Font.Bold = true;
                        itemHeader.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        itemHeader.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 230, 241));
                        itemHeader.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        itemHeader.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    row++;

                    foreach (var item in invoice.InvoiceItems)
                    {
                        worksheet.Cells[row, 2].Value = item.Product?.Name;
                        worksheet.Cells[row, 3].Value = item.Quantity;
                        worksheet.Cells[row, 4].Value = item.UnitPrice;
                        worksheet.Cells[row, 5].Value = item.Total;

                        worksheet.Cells[row, 3, row, 5].Style.Numberformat.Format = "#,##0.00";
                        worksheet.Cells[row, 2, row, 5].Style.Border.BorderAround(ExcelBorderStyle.Dotted);
                        worksheet.Cells[row, 3, row, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        row++;
                    }
                }
            }

            // مجموعات العميل
            worksheet.Cells[row, 1].Value = "المجموع:";
            worksheet.Cells[row, 1, row, 2].Merge = true;
            worksheet.Cells[row, 1, row, 2].Style.Font.Bold = true;
            worksheet.Cells[row, 1, row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

            decimal totalAmount = customer.Invoices.Sum(i => i.TotalAmount);
            decimal totalPaid = customer.Invoices.Sum(i => i.Paid);
            decimal totalRemaining = customer.Invoices.Sum(i => i.Remaining);

            worksheet.Cells[row, 3].Value = totalAmount;
            worksheet.Cells[row, 4].Value = totalPaid;
            worksheet.Cells[row, 5].Value = totalRemaining;

            worksheet.Cells[row, 3, row, 5].Style.Numberformat.Format = "#,##0.00";
            worksheet.Cells[row, 3, row, 5].Style.Font.Bold = true;
            worksheet.Cells[row, 3, row, 5].Style.Border.Top.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[row, 3, row, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

            row += 2;

            totalAllTotalAmount += totalAmount;
            totalAllPaid += totalPaid;
            totalAllRemaining += totalRemaining;
        }

        // إجمالي الكل
        worksheet.Cells[row, 1].Value = "الإجمالي الكلي لجميع العملاء:";
        worksheet.Cells[row, 1, row, 2].Merge = true;
        worksheet.Cells[row, 1, row, 2].Style.Font.Bold = true;
        worksheet.Cells[row, 1, row, 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
        worksheet.Cells[row, 1, row, 2].Style.Fill.BackgroundColor.SetColor(Color.LightYellow);
        worksheet.Cells[row, 1, row, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

        worksheet.Cells[row, 3].Value = totalAllTotalAmount;
        worksheet.Cells[row, 4].Value = totalAllPaid;
        worksheet.Cells[row, 5].Value = totalAllRemaining;

        worksheet.Cells[row, 3, row, 5].Style.Numberformat.Format = "#,##0.00";
        worksheet.Cells[row, 3, row, 5].Style.Font.Bold = true;
        worksheet.Cells[row, 3, row, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
        worksheet.Cells[row, 3, row, 5].Style.Fill.BackgroundColor.SetColor(Color.LightYellow);
        worksheet.Cells[row, 3, row, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

        worksheet.View.RightToLeft = true;
        worksheet.Cells.AutoFitColumns();
        worksheet.PrinterSettings.Orientation = eOrientation.Landscape;
        worksheet.PrinterSettings.FitToPage = true;
        worksheet.PrinterSettings.FitToWidth = 1;

        return package.GetAsByteArray();
    }

    // The existing ExportCustomerReportToExcel method remains unchanged
    public byte[] ExportCustomerReportToExcel(List<CustomerReportDto> reports, string userName)
    {
        // Existing implementation (unchanged)
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("تقرير العملاء");

        worksheet.View.RightToLeft = true;
        worksheet.Cells.Style.Font.Name = "Arial";

        // عنوان التقرير
        worksheet.Cells["A1:E1"].Merge = true;
        worksheet.Cells["A1"].Value = "تقرير العملاء بالمشتريات والمبالغ المتبقية";
        worksheet.Cells["A1"].Style.Font.Bold = true;
        worksheet.Cells["A1"].Style.Font.Size = 18;
        worksheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        // التاريخ واسم المستخدم
        worksheet.Cells["A2:E2"].Merge = true;
        worksheet.Cells["A2"].Value = $"تاريخ التصدير: {DateTime.Now:yyyy/MM/dd hh:mm tt} ";
        worksheet.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        worksheet.Cells["A2"].Style.Font.Size = 14;

        // رؤوس الأعمدة
        int startRow = 4;
        string[] headers = { "اسم العميل", "عدد الفواتير", "إجمالي المشتريات", "إجمالي المدفوع", "المتبقي" };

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

        worksheet.View.FreezePanes(startRow + 1, 1);

        // البيانات
        int row = startRow + 1;
        foreach (var r in reports)
        {
            worksheet.Cells[row, 1].Value = r.Name;
            worksheet.Cells[row, 2].Value = r.InvoiceCount;
            worksheet.Cells[row, 3].Value = r.TotalPurchases;
            worksheet.Cells[row, 4].Value = r.TotalPaid;
            worksheet.Cells[row, 5].Value = r.RemainingAmount;

            for (int col = 1; col <= 5; col++)
            {
                var cell = worksheet.Cells[row, col];
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                if (col >= 3) // Format numeric columns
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