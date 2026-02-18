using FullPos.Data;
using FullPos.Models;
using FullPos.Services.CartState;
using Microsoft.EntityFrameworkCore;

namespace FullPos.Services
{
    public class CartService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly CartStateService _cartState;

        public CartService(IDbContextFactory<ApplicationDbContext> contextFactory, CartStateService cartState)
        {
            _contextFactory = contextFactory;
            _cartState = cartState;
        }

        public async Task<List<(Product product, int quantity)>> GetCartItemsAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var items = await context.OnlineCartItems
                .Include(c => c.Product)
                .AsNoTracking()
                .Where(c => c.UserId == userId)
                .ToListAsync();
            return items.Select(i => (i.Product, i.Quantity)).ToList();
        }

        public async Task AddToCartAsync(string userId, Product product, int quantity)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var existingItem = await context.OnlineCartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == product.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                context.OnlineCartItems.Add(new OnlineCartItem
                {
                    UserId = userId,
                    ProductId = product.ProductId,
                    Quantity = quantity
                });
            }

            await context.SaveChangesAsync();
            await UpdateCartState(userId);
        }

        public async Task RemoveFromCartAsync(string userId, int productId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var item = await context.OnlineCartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (item != null)
            {
                context.OnlineCartItems.Remove(item);
                await context.SaveChangesAsync();
                await UpdateCartState(userId);
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var items = context.OnlineCartItems.Where(c => c.UserId == userId);
            context.OnlineCartItems.RemoveRange(items);
            await context.SaveChangesAsync();
            await UpdateCartState(userId);
        }

        public async Task UpdateQuantityAsync(string userId, int productId, int quantity)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var item = await context.OnlineCartItems.FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (item != null)
            {
                if (quantity <= 0)
                    context.OnlineCartItems.Remove(item);
                else
                    item.Quantity = quantity;

                await context.SaveChangesAsync();
                await UpdateCartState(userId);
            }
        }

        private async Task UpdateCartState(string userId)
        {
            var cart = await GetCartItemsAsync(userId);
            _cartState.SetQuantity(cart.Sum(i => i.quantity));

            // تحديث AddedProductIds
            _cartState.AddedProductIds.Clear();
            foreach (var item in cart)
            {
                _cartState.AddProductId(item.product.ProductId);
            }

            // إشعار جميع المكونات المشتركة
            _cartState.NotifyStateChanged();
        }


        public record CartItemCalculated
            (
                Product Product,
                int OriginalQuantity,           // الكمية التي اختارها العميل
                int FinalQuantity,              // الكمية الفعلية التي سيحصل عليها (بعد الهدايا)
                decimal UnitPrice,              // سعر الوحدة بعد الخصم العادي إن وجد
                int FreeItemsCount,             // عدد القطع المجانية التي حصل عليها
                decimal Subtotal,               // المجموع الفرعي بعد العروض
                string? PromotionNote           // نص توضيحي للعميل (اختياري)
            );


        /// <summary>
        /// إرجاع عناصر السلة مع تطبيق العروض (اشتري X واحصل على Y مجاناً)
        /// </summary>
        public async Task<List<CartItemCalculated>> GetCartItemsWithPromotionsAsync(string userId)
        {
            var rawItems = await GetCartItemsAsync(userId);

            var result = new List<CartItemCalculated>();

            foreach (var (product, requestedQty) in rawItems)
            {
                if (!product.HasBuyGetOffer ||          
                    !product.BuyGetIsActive ||          
                    product.BuyQuantity <= 0 ||
                    product.GetFreeQuantity <= 0)
                {
                    // بدون عرض
                    result.Add(new CartItemCalculated(
                        product,
                        requestedQty,
                        requestedQty,
                        product.RetailPrice,
                        0,
                        requestedQty * product.RetailPrice,
                        null
                    ));
                    continue;
                }

                // هل العرض ساري المفعول زمنياً؟
                var now = DateTime.Now;
                if ((product.BuyGetStartDate.HasValue && now < product.BuyGetStartDate.Value) ||     
                    (product.BuyGetEndDate.HasValue && now > product.BuyGetEndDate.Value))           
                {
                    // العرض غير ساري → نعامل المنتج كمنتج عادي
                    result.Add(new CartItemCalculated(
                        product,
                        requestedQty,
                        requestedQty,
                        product.RetailPrice,
                        0,
                        requestedQty * product.RetailPrice,
                        null
                    ));
                    continue;
                }

                // ------------------- حساب العرض -------------------
                int fullSets = requestedQty / product.BuyQuantity;
                int extra = requestedQty % product.BuyQuantity;

                int freeItems = fullSets * product.GetFreeQuantity;

                int finalQty = requestedQty + freeItems;
                decimal subtotal = requestedQty * product.RetailPrice; // ندفع فقط على الكمية المشتراة

                string note = fullSets > 0
                    ? $"اشتريت {fullSets} × {product.BuyQuantity} = حصلت على {freeItems} هدية"
                    : null;

                result.Add(new CartItemCalculated(
                    product,
                    requestedQty,
                    finalQty,
                    product.RetailPrice,
                    freeItems,
                    subtotal,
                    note
                ));
            }

            return result;
        }

        // طريقة مساعدة لمعرفة العدد الإجمالي للقطع التي سيحصل عليها العميل فعلياً
        public async Task<int> GetTotalPhysicalItemsCountAsync(string userId)
        {
            var calculated = await GetCartItemsWithPromotionsAsync(userId);
            return calculated.Sum(i => i.FinalQuantity);
        }

        // طريقة مساعدة لمعرفة المبلغ الإجمالي الذي يجب دفعه فعلياً
        public async Task<decimal> GetTotalPayableAmountAsync(string userId)
        {
            var calculated = await GetCartItemsWithPromotionsAsync(userId);
            return calculated.Sum(i => i.Subtotal);
        }


    }
}