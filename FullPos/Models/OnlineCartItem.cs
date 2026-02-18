namespace FullPos.Models
{
    public class OnlineCartItem
    {
        public int OnlineCartItemId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        public string UserId { get; set; } = null!;  // ربط السلة بالمستخدم Identity User Id
    }

}
