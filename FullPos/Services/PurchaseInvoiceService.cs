// Services/PurchaseInvoiceService.cs
using FullPos.Data;
using FullPos.Models;
using FullPos.Services.DTO;
using Microsoft.EntityFrameworkCore;

namespace FullPos.Services
{
    public class PurchaseInvoiceService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

        public PurchaseInvoiceService(IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<PurchaseInvoice>> GetPurchaseInvoicesAsync()
        {
            await using var ctx = _dbFactory.CreateDbContext();
            return await ctx.PurchaseInvoices
                .Include(pi => pi.Supplier)
                .Include(pi => pi.Outlet)
                .Include(pi => pi.Payments)                    // ← أضف هذا السطر
                .Include(pi => pi.PurchaseInvoiceItems).ThenInclude(i => i.Product)
                .OrderByDescending(pi => pi.InvoiceDate)
                .ToListAsync();
        }

        // لا نحتاج .Include(pi => pi.Payments) لأنها غير موجودة في الموديل
        public async Task<PurchaseInvoice?> GetByIdAsync(int id)
        {
            await using var ctx = _dbFactory.CreateDbContext();
            return await ctx.PurchaseInvoices
                .Include(pi => pi.Supplier)
                .Include(pi => pi.Outlet)
                .Include(pi => pi.Payments)
                .Include(pi => pi.PurchaseInvoiceItems).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(p => p.PurchaseInvoiceId == id);
        }

        public async Task<int> CreateAsync(PurchaseInvoice invoice)
        {
            await using var ctx = _dbFactory.CreateDbContext();
            ctx.PurchaseInvoices.Add(invoice);
            await ctx.SaveChangesAsync();
            return invoice.PurchaseInvoiceId;
        }

        public async Task UpdateAsync(PurchaseInvoice updatedInvoice)
        {
            await using var ctx = _dbFactory.CreateDbContext();

            // جلب الفاتورة الأصلية مع العناصر القديمة
            var originalInvoice = await ctx.PurchaseInvoices
                .Include(pi => pi.PurchaseInvoiceItems)
                .FirstOrDefaultAsync(pi => pi.PurchaseInvoiceId == updatedInvoice.PurchaseInvoiceId);

            if (originalInvoice == null)
                throw new Exception("فاتورة الشراء غير موجودة");

            // التأكد من أن الفرع محدد في الفاتورة المحدثة
            if (!updatedInvoice.OutletId.HasValue)
                throw new Exception("يجب اختيار الفرع قبل حفظ التعديلات");

            int outletId = updatedInvoice.OutletId.Value; // تحويل آمن من int? إلى int

            // جمع الكميات القديمة (من الفاتورة الأصلية)
            var oldQuantities = originalInvoice.PurchaseInvoiceItems
                .ToDictionary(i => i.ProductId, i => i.Quantity);

            // جمع الكميات الجديدة (من الفاتورة المحدثة التي جاءت من الصفحة)
            var newQuantities = updatedInvoice.PurchaseInvoiceItems
                .ToDictionary(i => i.ProductId, i => i.Quantity);

            // جميع المنتجات المتأثرة (قديمة أو جديدة أو محذوفة)
            var allProductIds = oldQuantities.Keys.Union(newQuantities.Keys).Distinct().ToList();

            // جلب سجلات المخزون للفرع الحالي فقط لهذه المنتجات
            var stocks = await ctx.ProductStocks
                .Where(ps => ps.OutletId == outletId && allProductIds.Contains(ps.ProductId))
                .ToDictionaryAsync(ps => ps.ProductId, ps => ps);

            // حساب الفرق (delta) وتحديث المخزون
            foreach (var productId in allProductIds)
            {
                int oldQty = oldQuantities.GetValueOrDefault(productId, 0);
                int newQty = newQuantities.GetValueOrDefault(productId, 0);
                int delta = newQty - oldQty; // إذا سالب → نقص المخزون (رد مشتريات)

                if (delta != 0)
                {
                    ProductStock? stock = stocks.GetValueOrDefault(productId);

                    if (stock == null)
                    {
                        // إنشاء سجل مخزون جديد إذا لم يكن موجوداً
                        stock = new ProductStock
                        {
                            ProductId = productId,
                            OutletId = outletId,
                            Quantity = 0
                        };
                        ctx.ProductStocks.Add(stock);
                        stocks[productId] = stock; // للرجوع إليه لاحقاً إن لزم
                    }

                    stock.Quantity += delta;

                    // منع الكمية من السالب (يمكنك تعطيل هذا الشرط إذا كنت تسمح بالسالب)
                    if (stock.Quantity < 0)
                    {
                        var productName = (await ctx.Products.FindAsync(productId))?.Name ?? productId.ToString();
                        throw new Exception($"لا يمكن أن تكون كمية المنتج '{productName}' في المخزون سالبة.");
                    }
                }
            }

            // تحديث الحقول الأساسية للفاتورة
            originalInvoice.InvoiceDate = updatedInvoice.InvoiceDate;
            originalInvoice.SupplierId = updatedInvoice.SupplierId;
            originalInvoice.OutletId = updatedInvoice.OutletId.Value; // آمن الآن
            originalInvoice.DiscountPercent = updatedInvoice.DiscountPercent;
            originalInvoice.DiscountAmount = updatedInvoice.DiscountAmount;
            originalInvoice.TaxPercent = updatedInvoice.TaxPercent;
            originalInvoice.TotalAmount = updatedInvoice.TotalAmount;

            // حذف جميع العناصر القديمة
            ctx.PurchaseInvoiceItems.RemoveRange(originalInvoice.PurchaseInvoiceItems);

            // إضافة العناصر الجديدة مع ربطها بالفاتورة
            foreach (var item in updatedInvoice.PurchaseInvoiceItems)
            {
                item.PurchaseInvoiceId = originalInvoice.PurchaseInvoiceId;
                ctx.PurchaseInvoiceItems.Add(item);
            }

            // حفظ كل التغييرات دفعة واحدة
            await ctx.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            await using var ctx = _dbFactory.CreateDbContext();
            var ent = await ctx.PurchaseInvoices.FindAsync(id);
            if (ent != null)
            {
                ctx.PurchaseInvoices.Remove(ent);
                await ctx.SaveChangesAsync();
            }
        }

        public async Task AddPaymentAsync(
      int purchaseInvoiceId,
      decimal amount,
      string paymentType,
      string? chequeNumber = null,
      DateOnly? chequeDueDate = null)
        {
            await using var ctx = _dbFactory.CreateDbContext();

            var payment = new Payment
            {
                // لا تملأ InvoiceId إطلاقاً عند الدفع لفاتورة شراء
                InvoiceId = null,                    // مهم جداً: null
                PurchaseInvoiceId = purchaseInvoiceId, // هذا هو الصحيح
                Amount = amount,
                PaymentDate = DateTime.Now,
                PaymentType = paymentType,
                ChequeNumber = paymentType == "شيك" ? chequeNumber : null,
                ChequeDueDate = paymentType == "شيك" ? chequeDueDate : null,
                IsPaid = true
            };

            ctx.Payments.Add(payment);
            await ctx.SaveChangesAsync();
        }


        public async Task<PurchaseKpiDto> GetPurchaseKpiAsync(
    DateTime from, DateTime to, int? outletId)
        {
            await using var ctx = _dbFactory.CreateDbContext();

            var q = ctx.PurchaseInvoices
                .Where(p => p.InvoiceDate >= from && p.InvoiceDate <= to);

            if (outletId.HasValue)
                q = q.Where(p => p.OutletId == outletId);

            var total = await q.SumAsync(x => (decimal?)x.TotalAmount) ?? 0;
            var count = await q.CountAsync();

            return new PurchaseKpiDto
            {
                TotalPurchases = total,
                InvoiceCount = count,
                AvgInvoice = count == 0 ? 0 : total / count
            };
        }



        public async Task<List<PurchaseChartDto>> GetDailyPurchasesAsync(
    DateTime from, DateTime to, int? outletId)
        {
            await using var ctx = _dbFactory.CreateDbContext();

            var q = ctx.PurchaseInvoices
                .Where(p => p.InvoiceDate >= from && p.InvoiceDate <= to);

            if (outletId.HasValue)
                q = q.Where(p => p.OutletId == outletId);

            var data = await q
                .GroupBy(p => p.InvoiceDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Total = g.Sum(x => x.TotalAmount)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return data.Select(x => new PurchaseChartDto
            {
                Label = x.Date.ToString("dd/MM"),
                Total = x.Total
            }).ToList();
        }




        public async Task<List<SupplierPurchaseDto>> GetPurchasesBySupplierAsync(
    DateTime from, DateTime to, int? outletId)
        {
            await using var ctx = _dbFactory.CreateDbContext();

            var q = ctx.PurchaseInvoices
                .Include(p => p.Supplier)
                .Where(p => p.InvoiceDate >= from && p.InvoiceDate <= to);

            if (outletId.HasValue)
                q = q.Where(p => p.OutletId == outletId);

            return await q
                .GroupBy(p => p.Supplier!.Name)
                .Select(g => new SupplierPurchaseDto
                {
                    SupplierName = g.Key,
                    TotalPurchases = g.Sum(x => x.TotalAmount)
                })
                .OrderByDescending(x => x.TotalPurchases)
                .ToListAsync();
        }



        public async Task<List<OutletPurchaseDto>> GetPurchasesByOutletAsync(DateTime from, DateTime to, int? outletId = null)
        {
            await using var ctx = _dbFactory.CreateDbContext();

            var query = ctx.PurchaseInvoices
                .Where(pi => pi.InvoiceDate >= from && pi.InvoiceDate <= to);

            if (outletId.HasValue)
                query = query.Where(pi => pi.OutletId == outletId.Value);

            var result = await query
                .GroupBy(pi => new { pi.OutletId, pi.Outlet.Name })
               .Select(g => new OutletPurchaseDto
               {
                   OutletId = g.Key.OutletId.Value, // هنا التحويل الصريح
                   OutletName = g.Key.Name,
                   TotalPurchases = g.Sum(x => x.TotalAmount)
               })

                .OrderByDescending(x => x.TotalPurchases)
                .ToListAsync();

            return result;
        }



    }
}