using System;
using System.Collections.Generic;

namespace FullPos.Models;

public partial class Invoice
{
    public int InvoiceId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime InvoiceDate { get; set; }

    public decimal TotalAmount { get; set; }

    public bool IsCredit { get; set; }

    public DateOnly? DueDate { get; set; }

    public string? Notes { get; set; }

    public string SaleType { get; set; } = null!;

    public int? OutletId { get; set; }

    public string? CreatedByUserId { get; set; }

    public decimal TaxPercent { get; set; } = 0;

    public decimal DiscountPercent { get; set; } = 0;

    public decimal DiscountAmount { get; set; } = 0;

    // يتم حسابه من جدول Payments
    public decimal PaidAmount
    {
        get
        {
            return Payments?.Sum(p => p.Amount) ?? 0;
        }
    }

    // إجمالي بعد الخصم والضريبة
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

    public decimal RemainingAmount
    {
        get
        {
            return NetAmount - PaidAmount;
        }
    }

    //public virtual User? CreatedByUser { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

    public virtual Outlet? Outlet { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
