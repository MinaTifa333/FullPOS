namespace FullPos.Services.DTO
{
    public class DailySales
    {
        public string Date { get; set; } = "";
        public decimal Total { get; set; }
    }


    public class TopProductDto
    {
        public string ProductName { get; set; }
        public int QuantitySold { get; set; }
    }

    public class OutletWeeklySales
    {
        public string OutletName { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class LowStockProductDto
    {
        public string ProductName { get; set; } = "";
        public int QuantityInStock { get; set; }
        public List<string> OutletDetails { get; set; } = new(); // ⬅️ اسماء الفروع مع الكميات
    }


    public class CustomerReportDto
    {
        public string Name { get; set; } = string.Empty;
        public int InvoiceCount { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal RemainingAmount => TotalPurchases - TotalPaid;
    }

    // DTO/CustomerWithInvoicesReportDto.cs
    public class CustomerWithInvoicesReportDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<InvoiceReportDto> Invoices { get; set; } = new();
    }

    public class InvoiceDetailDto
    {
        public int InvoiceId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Paid { get; set; }

        // ✅ أضف هذا السطر:
        public decimal Remaining => TotalAmount - Paid;

        public List<InvoiceItemDto>? InvoiceItems { get; set; }
    }


    public class InvoiceItemDto
    {
        public ProductDto? Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }

    public class ProductDto
    {
        public string Name { get; set; } = string.Empty;
    }

   
    public class InvoiceReportDto
    {
        public int InvoiceId { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Paid { get; set; }   
        public decimal Remaining => TotalAmount - Paid;

        public List<InvoiceItemDto>? InvoiceItems { get; set; }
    }




    public class SalesKpiDto
    {
        public decimal TotalSales { get; set; }
        public int InvoiceCount { get; set; }
        public decimal AvgInvoice { get; set; }
    }

    public class SalesChartDto
    {
        public string Label { get; set; } = "";
        public decimal Total { get; set; }
    }

    public class OutletSalesDto
    {
        public string OutletName { get; set; } = "";
        public decimal TotalSales { get; set; }
    }

    public class PurchaseKpiDto
    {
        public decimal TotalPurchases { get; set; }
        public int InvoiceCount { get; set; }
        public decimal AvgInvoice { get; set; }
    }

    public class PurchaseChartDto
    {
        public string Label { get; set; } = "";
        public decimal Total { get; set; }
    }

    public class SupplierPurchaseDto
    {
        public string SupplierName { get; set; } = "";
        public decimal TotalPurchases { get; set; }
    }
    public class OutletPurchaseDto
    {
        public int OutletId { get; set; }
        public string OutletName { get; set; } = string.Empty;
        public decimal TotalPurchases { get; set; }
    }
}
