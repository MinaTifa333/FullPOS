using FullPos.Data;
using FullPos.Models;
using FullPos.Services;
using FullPos.Services.DTO;
using Microsoft.AspNetCore.Hosting; 
using Microsoft.EntityFrameworkCore;
public class ProductService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly IWebHostEnvironment _environment;

    public ProductService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        IWebHostEnvironment environment)
    {
        _contextFactory = contextFactory;
        _environment = environment;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        using var _db = _contextFactory.CreateDbContext();
        var products = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.ProductStocks).ThenInclude(s => s.Outlet)
            .Include(p => p.Reviews)
                .ThenInclude(r => r.User)
            .ToListAsync();

        foreach (var product in products)
        {
            product.QuantityInStock = product.ProductStocks.Sum(s => s.Quantity);
        }

        return products;
    }

    public async Task AddProductAsync(Product product, Stream? imageStream = null, string? imageFileName = null)
    {
        using var _db = _contextFactory.CreateDbContext();

        if (imageStream != null && !string.IsNullOrEmpty(imageFileName))
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder); // إنشاء المجلد إذا لم يكن موجودًا

            var fullPath = Path.Combine(uploadsFolder, imageFileName);

            await using var fileStream = new FileStream(fullPath, FileMode.Create);
            await imageStream.CopyToAsync(fileStream);

            product.ImagePath = $"/images/products/{imageFileName}";
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        using var _db = _contextFactory.CreateDbContext();
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
    }

    public async Task UpdateProductAsync(Product product, Stream? imageStream = null, string? imageFileName = null)
    {
        using var _db = _contextFactory.CreateDbContext();
        var existing = await _db.Products
            .Include(p => p.ProductStocks)
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (existing == null)
            throw new Exception("المنتج غير موجود");

        // نقل القيم يدويًا
        existing.Name = product.Name;
        existing.Barcode = product.Barcode;
        existing.Description = product.Description;
        existing.PurchasePrice = product.PurchasePrice;
        existing.WholesalePrice = product.WholesalePrice;
        existing.OriginalPrice = product.OriginalPrice;          // ← هذا السطر مفقود!
        existing.RetailPrice = product.RetailPrice;
        existing.CategoryId = product.CategoryId;

        existing.HasBuyGetOffer = product.HasBuyGetOffer;
        existing.BuyQuantity = product.BuyQuantity;
        existing.GetFreeQuantity = product.GetFreeQuantity;
        existing.BuyGetIsActive = product.BuyGetIsActive;
        existing.BuyGetStartDate = product.BuyGetStartDate;
        existing.BuyGetEndDate = product.BuyGetEndDate;

        // تحديث الصورة إذا تم رفع صورة جديدة
        if (imageStream != null && !string.IsNullOrEmpty(imageFileName))
        {
            // حذف الصورة القديمة إذا وجدت (اختياري لتوفير المساحة)
            if (!string.IsNullOrEmpty(existing.ImagePath))
            {
                var oldImagePath = Path.Combine(_environment.WebRootPath, existing.ImagePath.TrimStart('/'));
                if (File.Exists(oldImagePath))
                {
                    File.Delete(oldImagePath);
                }
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadsFolder);

            var fullPath = Path.Combine(uploadsFolder, imageFileName);

            await using var fileStream = new FileStream(fullPath, FileMode.Create);
            await imageStream.CopyToAsync(fileStream);

            existing.ImagePath = $"/images/products/{imageFileName}";
        }

        // تحديث كميات الفروع
        _db.ProductStocks.RemoveRange(existing.ProductStocks);
        existing.ProductStocks.Clear();

        if (product.ProductStocks != null)
        {
            foreach (var stock in product.ProductStocks)
            {
                existing.ProductStocks.Add(new ProductStock
                {
                    OutletId = stock.OutletId,
                    Quantity = stock.Quantity
                });
            }
        }

        await _db.SaveChangesAsync();
    }

    public async Task<List<Product>> GetProductsByCategoryIdAsync(int categoryId)
    {
        using var _db = _contextFactory.CreateDbContext();
        return await _db.Products
            .Where(p => p.CategoryId == categoryId)
            .AsNoTracking()
            .ToListAsync();
    }

    public static Product Clone(Product product)
    {
        return new Product
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Barcode = product.Barcode,
            PurchasePrice = product.PurchasePrice,
            Description = product.Description,
            WholesalePrice = product.WholesalePrice,
            RetailPrice = product.RetailPrice,
            CategoryId = product.CategoryId,
            OutletId = product.OutletId,
            QuantityInStock = product.QuantityInStock,
            ImagePath = product.ImagePath,
            ProductStocks = product.ProductStocks
                .Select(s => new ProductStock
                {
                    OutletId = s.OutletId,
                    Quantity = s.Quantity
                }).ToList()
        };
    }

    public async Task<int> CountAsync()
    {
        using var _db = _contextFactory.CreateDbContext();
        return await _db.Products.CountAsync();
    }

    public async Task<List<Product>> GetLowStockAsync(int threshold = 10)
    {
        using var _db = _contextFactory.CreateDbContext();
        var products = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.ProductStocks)
                .ThenInclude(s => s.Outlet)
            .ToListAsync();

        foreach (var product in products)
        {
            product.QuantityInStock = product.ProductStocks.Sum(s => s.Quantity);
        }

        return products.Where(p => p.QuantityInStock < threshold).ToList();
    }

    public async Task<List<LowStockProductDto>> GetGroupedLowStockAsync(int threshold = 5)
    {
        using var _db = _contextFactory.CreateDbContext();
        var result = await _db.ProductStocks
            .Include(ps => ps.Product)
            .Include(ps => ps.Outlet)
            .Where(ps => ps.Quantity < threshold)
            .GroupBy(ps => ps.Product)
            .ToListAsync();

        var lowStockList = new List<LowStockProductDto>();
        foreach (var group in result)
        {
            var totalQuantity = group.Sum(ps => ps.Quantity);
            var productName = group.Key.Name;
            var outlets = group
                .Select(ps => $"{ps.Outlet.Name} ({ps.Quantity})")
                .ToList();

            lowStockList.Add(new LowStockProductDto
            {
                ProductName = productName,
                QuantityInStock = totalQuantity,
                OutletDetails = outlets
            });
        }

        return lowStockList;
    }

    /// <summary>
    /// حفظ الطلب مع تفاصيل العروض والخصومات الكاملة
    /// </summary>
    public async Task SaveOnlineOrderAsync(OnlineOrder order, List<CartService.CartItemCalculated> calculatedItems)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        // حفظ الطلب الأساسي
        db.OnlineOrders.Add(order);
        await db.SaveChangesAsync();

        foreach (var item in calculatedItems)
        {
            var orderItem = new OnlineOrderItem
            {
                OnlineOrderId = order.OnlineOrderId,
                ProductId = item.Product.ProductId,

                // الكمية النهائية التي سيحصل عليها العميل (بعد الهدايا)
                Quantity = item.FinalQuantity,

                // السعر الفعلي للوحدة بعد الخصم العادي
                UnitPrice = item.UnitPrice,

                // ── معلومات مهمة لعرضها لاحقًا في صفحة الطلبات ───────
                OriginalQuantity = item.OriginalQuantity,
                OriginalUnitPrice = item.Product.OriginalPrice ?? item.Product.RetailPrice,
                FreeItemsCount = item.FreeItemsCount,
                PromotionNote = item.PromotionNote
            };

            db.OnlineOrderItems.Add(orderItem);

            // خصم الكمية المطلوبة فعليًا من المخزون (المدفوع عليها)
            var product = await db.Products.FindAsync(item.Product.ProductId);
            if (product != null)
            {
                product.QuantityInStock -= item.OriginalQuantity;
            }
        }

        await db.SaveChangesAsync();
    }



    public async Task SaveOnlineOrderAsync(OnlineOrder order, List<(Product product, int quantity)> cartItems)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        db.OnlineOrders.Add(order);
        await db.SaveChangesAsync();

        foreach (var item in cartItems)
        {
            var product = item.product;

            var orderItem = new OnlineOrderItem
            {
                OnlineOrderId = order.OnlineOrderId,
                ProductId = product.ProductId,
                Quantity = item.quantity,
                UnitPrice = product.RetailPrice,

                // محاولة حفظ أكبر قدر من المعلومات المتاحة حالياً
                OriginalQuantity = item.quantity,
                OriginalUnitPrice = product.OriginalPrice ?? product.RetailPrice,

                // حالياً لا نستطيع حساب FreeItemsCount بدقة هنا
                // لأن الحساب يتم داخل CartService.GetCartItemsWithPromotionsAsync
                FreeItemsCount = 0,
                PromotionNote = null
            };

            db.OnlineOrderItems.Add(orderItem);

            // خصم الكمية من المخزون
            var dbProduct = await db.Products.FindAsync(product.ProductId);
            if (dbProduct != null)
            {
                dbProduct.QuantityInStock -= item.quantity;
            }
        }

        await db.SaveChangesAsync();
    }
    public async Task<Product?> GetProductByIdAsync(int id, bool includeStocks = false, bool includeCategory = false)
    {
        using var _db = _contextFactory.CreateDbContext();
        IQueryable<Product> query = _db.Products;

        if (includeCategory)
            query = query.Include(p => p.Category);

        if (includeStocks)
            query = query.Include(p => p.ProductStocks).ThenInclude(s => s.Outlet);

        query = query.Include(p => p.Reviews).ThenInclude(r => r.User);

        var product = await query
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product != null && includeStocks)
        {
            product.QuantityInStock = product.ProductStocks.Sum(s => s.Quantity);
        }

        return product;
    }

    public async Task AddReviewAsync(ProductReview review)
    {
        using var db = _contextFactory.CreateDbContext();
        var exists = await db.ProductReviews
            .AnyAsync(r => r.ProductId == review.ProductId && r.UserId == review.UserId);

        if (exists)
            throw new InvalidOperationException("لقد قيّمت هذا المنتج من قبل.");

        db.ProductReviews.Add(review);
        await db.SaveChangesAsync();
    }

    public async Task TransferStockAsync(int productId, int fromOutletId, int toOutletId, int quantity, string? notes = null, string userId = "")
    {
        if (fromOutletId == toOutletId)
            throw new InvalidOperationException("لا يمكن النقل إلى نفس الفرع.");

        using var db = _contextFactory.CreateDbContext();
        var fromStock = await db.ProductStocks
            .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.OutletId == fromOutletId);

        if (fromStock == null || fromStock.Quantity < quantity)
            throw new InvalidOperationException("الكمية غير كافية في الفرع المصدر.");

        var toStock = await db.ProductStocks
            .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.OutletId == toOutletId);

        if (toStock == null)
        {
            toStock = new ProductStock { ProductId = productId, OutletId = toOutletId, Quantity = 0 };
            db.ProductStocks.Add(toStock);
        }

        fromStock.Quantity -= quantity;
        toStock.Quantity += quantity;

        var log = new StockTransferLog
        {
            ProductId = productId,
            FromOutletId = fromOutletId,
            ToOutletId = toOutletId,
            Quantity = quantity,
            Notes = notes,
            UserId = userId
        };
        db.StockTransferLogs.Add(log);

        await db.SaveChangesAsync();
    }

    public async Task<List<StockTransferLog>> GetTransferLogsAsync()
    {
        using var db = _contextFactory.CreateDbContext();
        return await db.StockTransferLogs
            .Include(st => st.Product)
            .Include(st => st.FromOutlet)
            .Include(st => st.ToOutlet)
            .OrderByDescending(st => st.TransferDate)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<int> GetStockQuantityAsync(int productId, int outletId)
    {
        using var db = _contextFactory.CreateDbContext();
        var stock = await db.ProductStocks
            .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.OutletId == outletId);

        return stock?.Quantity ?? 0;
    }

    public async Task UpdateReviewAsync(ProductReview updatedReview)
    {
        using var db = _contextFactory.CreateDbContext();

        var existingReview = await db.ProductReviews
            .FirstOrDefaultAsync(r => r.ProductReviewId == updatedReview.ProductReviewId);

        if (existingReview == null)
            throw new InvalidOperationException("التقييم غير موجود.");

        // أمان: التأكد أن المستخدم هو صاحب التقييم
        if (existingReview.UserId != updatedReview.UserId)
            throw new InvalidOperationException("غير مصرح لك بتعديل هذا التقييم.");

        // تحديث الحقول المسموحة فقط
        existingReview.Rating = updatedReview.Rating;
        existingReview.Comment = updatedReview.Comment;

        await db.SaveChangesAsync();

        // لا نحاول تعديل AverageRating أو ReviewCount هنا
        // لأنهما إما محسوبان تلقائيًا أو يتم تحديثهما في GetProductByIdAsync
    }
}