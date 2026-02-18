using System;
using System.Collections.Generic;

namespace FullPos.Models;

public partial class OnlineOrder
{
    public int OnlineOrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string? DeliveryAddress { get; set; }

    public string? PaymentStatus { get; set; }

    public string? OrderStatus { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OnlineOrderItem> OrderItems { get; set; } = new List<OnlineOrderItem>();


    // في موديل OnlineOrder أضف:
    public string? PaymentMethod { get; set; }          // "كاش"، "محافظ كاش"، "انستاباي"، ...
    public string? TransactionReference { get; set; }   // رقم الإيصال
    public string? PaymentNote { get; set; }            // ملاحظات العميل
    public DateTime? PaymentSubmittedAt { get; set; }   // وقت إرسال بيانات الدفع


}
