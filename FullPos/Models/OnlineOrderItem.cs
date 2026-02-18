namespace FullPos.Models
{
    public class OnlineOrderItem
    {
    
            public int OnlineOrderItemId { get; set; }
            public int OnlineOrderId { get; set; }
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }

            public virtual OnlineOrder OnlineOrder { get; set; } = null!;
            public virtual Product Product { get; set; } = null!;

        public decimal? OriginalUnitPrice { get; set; }     // السعر قبل الخصم العادي
        public int? OriginalQuantity { get; set; }          // الكمية التي طلبها العميل فعلياً
        public int? FreeItemsCount { get; set; }            // عدد القطع المجانية التي حصل عليها
        public string? PromotionNote { get; set; }          // نص توضيحي اختياري




    }

}
