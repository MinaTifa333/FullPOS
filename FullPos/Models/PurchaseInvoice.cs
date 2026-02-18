using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FullPos.Models
{
    public class PurchaseInvoice
    {
        [Key]
        public int PurchaseInvoiceId { get; set; }


        [ForeignKey(nameof(Supplier))]
        public int? SupplierId { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        public bool IsCredit { get; set; }

        public DateOnly? DueDate { get; set; }

        public int? OutletId { get; set; }

        public decimal TotalAmount { get; set; } = 0;

        public decimal TaxPercent { get; set; } = 0;

        public decimal DiscountPercent { get; set; } = 0;

        public decimal DiscountAmount { get; set; } = 0;

        public string? Notes { get; set; }

        public string? CreatedByUserId { get; set; }

        [NotMapped]
        public decimal NetAmount
        {
            get
            {
                var discount = DiscountAmount > 0
                    ? DiscountAmount
                    : (TotalAmount * DiscountPercent / 100);

                var tax = (TotalAmount - discount) * TaxPercent / 100;

                return TotalAmount - discount + tax;
            }
        }

        public virtual Supplier? Supplier { get; set; }

        public virtual Outlet? Outlet { get; set; }
        public List<Payment> Payments { get; set; } = new();
        public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();
    }
}
