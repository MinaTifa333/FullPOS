namespace FullPos.Models
{
    public class StockTransferLog
    {
        public int StockTransferLogId { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int FromOutletId { get; set; }
        public Outlet FromOutlet { get; set; } = null!;

        public int ToOutletId { get; set; }
        public Outlet ToOutlet { get; set; } = null!;

        public int Quantity { get; set; }
        public DateTime TransferDate { get; set; } = DateTime.Now;
        public string? Notes { get; set; }
        public string UserId { get; set; } = string.Empty; // إذا كان لديك authentication
    }
}
