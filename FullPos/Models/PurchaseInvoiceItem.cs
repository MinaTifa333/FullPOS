// Models/PurchaseInvoiceItem.cs
using System.Text.Json.Serialization;

namespace FullPos.Models
{
    public partial class PurchaseInvoiceItem
    {
        public int PurchaseInvoiceItemId { get; set; }

        public int PurchaseInvoiceId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }   // سعر الشراء لكل وحدة

        public decimal Total { get; set; }

        [JsonIgnore]
        public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

        public virtual Product? Product { get; set; } = null!;
    }
}
