using FullPos.Data;
using FullPos.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using FullPos.Services.DTO;
using System.Threading.Tasks;

namespace FullPos.Services
{
    public class InvoiceService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InvoiceService(IDbContextFactory<ApplicationDbContext> contextFactory, IHttpContextAccessor httpContextAccessor)
        {
            _contextFactory = contextFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApplicationDbContext> GetDbContextAsync()
        {
            return await _contextFactory.CreateDbContextAsync();
        }

        public async Task<List<Customer>> GetCustomesAsync()
        {
            using var db = await GetDbContextAsync();
            return await db.Customers.ToListAsync();
        }

        public async Task<List<Invoice>> GetInvoicesAsync()
        {
            using var db = await GetDbContextAsync();
            return await db.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Payments)
                .Include(i => i.InvoiceItems).ThenInclude(ii => ii.Product)
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();
        }

        public async Task<Invoice> GetInvoiceByIdAsync(int id)
        {
            using var db = await GetDbContextAsync();
            return await db.Invoices
                .AsNoTracking()
                .Include(i => i.Customer)
                .Include(i => i.Payments)
                .Include(i => i.InvoiceItems).ThenInclude(ii => ii.Product)
                .Include(i => i.Outlet)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);
        }

        public async Task<decimal> GetTodayTotalSalesAsync()
        {
            using var db = await GetDbContextAsync();
            var today = DateTime.Today;

            return await db.Invoices
                .Where(i => i.InvoiceDate.Date == today)
                .SumAsync(i => i.TotalAmount);
        }

        public async Task<List<TopProductDto>> GetTopSellingProductsAsync(int top = 5)
        {
            using var db = await GetDbContextAsync();
            return await db.InvoiceItems
                .Include(ii => ii.Product)
                .GroupBy(ii => ii.Product!.Name)
                .Select(g => new TopProductDto
                {
                    ProductName = g.Key,
                    QuantitySold = g.Sum(ii => ii.Quantity)
                })
                .OrderByDescending(g => g.QuantitySold)
                .Take(top)
                .ToListAsync();
        }

        public async Task<List<OutletWeeklySales>> GetWeeklySalesByOutletAsync()
        {
            using var db = await GetDbContextAsync();
            var fromDate = DateTime.Today.AddDays(-6);

            return await db.Invoices
                .Where(i => i.InvoiceDate.Date >= fromDate)
                .GroupBy(i => new { i.Outlet.Name, Date = i.InvoiceDate.Date })
                .Select(g => new OutletWeeklySales
                {
                    OutletName = g.Key.Name,
                    Date = g.Key.Date,
                    TotalSales = g.Sum(i => i.TotalAmount)
                })
                .OrderBy(g => g.Date)
                .ToListAsync();
        }

        public async Task<List<DailySales>> GetSalesForPeriodAsync(int days)
        {
            using var db = await GetDbContextAsync();
            var startDate = DateTime.Today.AddDays(-days + 1);

            var rawSales = await db.Invoices
                .Where(i => i.InvoiceDate.Date >= startDate)
                .GroupBy(i => i.InvoiceDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Total = g.Sum(i => i.TotalAmount)
                })
                .OrderBy(g => g.Date)
                .ToListAsync();

            var sales = rawSales.Select(x => new DailySales
            {
                Date = x.Date.ToString("yyyy/MM/dd"),
                Total = x.Total
            }).ToList();

            return sales;
        }

        public async Task AddPaymentAsync(int invoiceId, decimal amount)
        {
            using var db = await GetDbContextAsync();
            using var transaction = await db.Database.BeginTransactionAsync();

            try
            {
                var invoice = await db.Invoices
                    .Include(i => i.Payments)
                    .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);

                if (invoice == null)
                    throw new Exception("Invoice not found.");

                var totalPaid = invoice.Payments?.Sum(p => p.Amount) ?? 0;
                if (totalPaid + amount > invoice.NetAmount)
                    throw new Exception("المبلغ المدفوع يتجاوز إجمالي الفاتورة.");

                var payment = new Payment
                {
                    InvoiceId = invoiceId,
                    Amount = amount,
                    PaymentType = "Cash",
                    PaymentDate = DateTime.UtcNow
                };

                db.Payments.Add(payment);
                await db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateInvoiceAsync(Invoice updatedInvoice)
        {
            using var db = await GetDbContextAsync();
            using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                var existingInvoice = await db.Invoices
                    .Include(i => i.InvoiceItems)
                    .FirstOrDefaultAsync(i => i.InvoiceId == updatedInvoice.InvoiceId);

                if (existingInvoice == null)
                    throw new Exception("الفاتورة غير موجودة");

                if (!existingInvoice.OutletId.HasValue)
                    throw new InvalidOperationException("لا يمكن تعديل الفاتورة: الفرع غير محدد.");

                int outletId = existingInvoice.OutletId.Value; // الآن آمن

                // 1. الأصناف المحذوفة → إعادة الكمية إلى المخزون
                var itemsToDelete = existingInvoice.InvoiceItems
                    .Where(ei => !updatedInvoice.InvoiceItems.Any(ui => ui.InvoiceItemId == ei.InvoiceItemId))
                    .ToList();

                foreach (var item in itemsToDelete)
                {
                    var stock = await db.ProductStocks
                        .FirstOrDefaultAsync(ps => ps.ProductId == item.ProductId && ps.OutletId == outletId);

                    if (stock != null)
                    {
                        stock.Quantity += item.Quantity;
                    }
                }

                // 2. الأصناف الجديدة → خصم الكمية
                var itemsToAdd = updatedInvoice.InvoiceItems
                    .Where(ui => ui.InvoiceItemId == 0)
                    .ToList();

                foreach (var item in itemsToAdd)
                {
                    var stock = await db.ProductStocks
                        .FirstOrDefaultAsync(ps => ps.ProductId == item.ProductId && ps.OutletId == outletId);

                    if (stock == null || stock.Quantity < item.Quantity)
                        throw new Exception($"الكمية غير متوفرة للمنتج: {item.Product?.Name ?? item.ProductId.ToString()}");

                    stock.Quantity -= item.Quantity;
                    item.InvoiceId = updatedInvoice.InvoiceId;
                    db.InvoiceItems.Add(item);
                }

                // 3. الأصناف المعدلة → إعادة الكمية القديمة ثم خصم الجديدة
                foreach (var updatedItem in updatedInvoice.InvoiceItems.Where(ui => ui.InvoiceItemId != 0))
                {
                    var existingItem = existingInvoice.InvoiceItems
                        .FirstOrDefault(ei => ei.InvoiceItemId == updatedItem.InvoiceItemId);

                    if (existingItem != null)
                    {
                        var stock = await db.ProductStocks
                            .FirstOrDefaultAsync(ps => ps.ProductId == updatedItem.ProductId && ps.OutletId == outletId);

                        if (stock != null)
                        {
                            // إعادة الكمية القديمة أولاً
                            stock.Quantity += existingItem.Quantity;

                            // التحقق من توفر الكمية الجديدة
                            if (stock.Quantity < updatedItem.Quantity)
                                throw new Exception($"الكمية غير متوفرة بعد التعديل للمنتج: {updatedItem.Product?.Name}");

                            // خصم الكمية الجديدة
                            stock.Quantity -= updatedItem.Quantity;
                        }

                        // تحديث بيانات الصنف
                        existingItem.Quantity = updatedItem.Quantity;
                        existingItem.UnitPrice = updatedItem.UnitPrice;
                        existingItem.Total = updatedItem.Quantity * updatedItem.UnitPrice;
                    }
                }

                // حذف الأصناف القديمة التي لم تعد موجودة
                db.InvoiceItems.RemoveRange(itemsToDelete);

                // تحديث بيانات الفاتورة الرئيسية
                existingInvoice.InvoiceDate = updatedInvoice.InvoiceDate;
                existingInvoice.TotalAmount = updatedInvoice.InvoiceItems.Sum(ii => ii.Total);
                existingInvoice.CustomerId = updatedInvoice.CustomerId;
                existingInvoice.Notes = updatedInvoice.Notes;
                existingInvoice.SaleType = updatedInvoice.SaleType;
                existingInvoice.IsCredit = updatedInvoice.IsCredit;
                existingInvoice.DueDate = updatedInvoice.DueDate;
                existingInvoice.DiscountPercent = updatedInvoice.DiscountPercent;
                existingInvoice.DiscountAmount = updatedInvoice.DiscountAmount;
                existingInvoice.TaxPercent = updatedInvoice.TaxPercent;

                await db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception($"فشل تحديث الفاتورة: {ex.Message}", ex);
            }
        }
        public async Task DeleteInvoiceAsync(int invoiceId)
        {
            using var db = await GetDbContextAsync();
            using var transaction = await db.Database.BeginTransactionAsync();
            try
            {
                var invoice = await db.Invoices
     .Include(i => i.InvoiceItems)
     .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);

                if (invoice == null) return;

                if (!invoice.OutletId.HasValue)
                    throw new InvalidOperationException("لا يمكن حذف الفاتورة: الفرع غير محدد.");

                int outletId = invoice.OutletId.Value; // الآن آمن

                foreach (var item in invoice.InvoiceItems)
                {
                    var stock = await db.ProductStocks
                        .FirstOrDefaultAsync(ps => ps.ProductId == item.ProductId && ps.OutletId == outletId);

                    if (stock != null)
                    {
                        stock.Quantity += item.Quantity; // إعادة الكمية إلى المخزون في الفرع الصحيح
                    }
                    else
                    {
                        // اختياري: إنشاء سجل مخزون إذا لم يكن موجودًا (نادرًا)
                        db.ProductStocks.Add(new ProductStock
                        {
                            ProductId = item.ProductId,
                            OutletId = outletId,
                            Quantity = item.Quantity
                        });
                    }
                }

                var payments = await db.Payments.Where(p => p.InvoiceId == invoiceId).ToListAsync();
                if (payments.Any())
                    db.Payments.RemoveRange(payments);

                db.InvoiceItems.RemoveRange(invoice.InvoiceItems);
                db.Invoices.Remove(invoice);

                await db.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task DeletePaymentAsync(int paymentId)
        {
            using var db = await GetDbContextAsync();
            var payment = await db.Payments.FindAsync(paymentId);
            if (payment == null)
                throw new Exception("لم يتم العثور على الدفعة.");

            db.Payments.Remove(payment);
            await db.SaveChangesAsync();
        }


        public async Task<SalesKpiDto> GetSalesKpiAsync(
    DateTime from,
    DateTime to,
    int? outletId = null)
        {
            using var db = await GetDbContextAsync();

            var q = db.Invoices
                .Where(i => i.InvoiceDate >= from && i.InvoiceDate <= to);

            if (outletId.HasValue)
                q = q.Where(i => i.OutletId == outletId);

            var total = await q.SumAsync(i => (decimal?)i.TotalAmount) ?? 0;
            var count = await q.CountAsync();

            return new SalesKpiDto
            {
                TotalSales = total,
                InvoiceCount = count,
                AvgInvoice = count == 0 ? 0 : total / count
            };
        }




        public async Task<List<SalesChartDto>> GetDailySalesAsync(
            DateTime from,
            DateTime to,
            int? outletId = null)
        {
            using var db = await GetDbContextAsync();

            var q = db.Invoices
                .Where(i => i.InvoiceDate >= from && i.InvoiceDate <= to);

            if (outletId.HasValue)
                q = q.Where(i => i.OutletId == outletId);

            // 1️⃣ Execute in DB
            var rawData = await q
                .GroupBy(i => i.InvoiceDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Total = g.Sum(x => x.TotalAmount)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            // 2️⃣ Format in Memory
            return rawData
                .Select(x => new SalesChartDto
                {
                    Label = x.Date.ToString("dd/MM"),
                    Total = x.Total
                })
                .ToList();
        }




        public async Task<List<OutletSalesDto>> GetSalesByOutletAsync(
    DateTime from,
    DateTime to)
        {
            using var db = await GetDbContextAsync();

            return await db.Invoices
                .Where(i => i.InvoiceDate >= from && i.InvoiceDate <= to)
                .GroupBy(i => i.Outlet!.Name)
                .Select(g => new OutletSalesDto
                {
                    OutletName = g.Key,
                    TotalSales = g.Sum(x => x.TotalAmount)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToListAsync();
        }








    }
}
