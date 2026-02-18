using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FullPos.Models;

public partial class InvoiceItem
{
    public int InvoiceItemId { get; set; }

    public int InvoiceId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Total { get; set; }
    [JsonIgnore] // إضافة هذه السمة

    public virtual Invoice Invoice { get; set; } = null!;

    public virtual Product? Product { get; set; } = null!;


    public decimal OriginalUnitPrice { get; set; }   // ← أضف هذا الحقل

}
