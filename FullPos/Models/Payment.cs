using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FullPos.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int? InvoiceId { get; set; }

    public decimal Amount { get; set; }

    public string PaymentType { get; set; } = null!;

    public string? ChequeNumber { get; set; }

    public DateOnly? ChequeDueDate { get; set; }

    public bool IsPaid { get; set; }

    public DateTime? PaymentDate { get; set; }
    [JsonIgnore]

    public virtual Invoice? Invoice { get; set; }
    public int? PurchaseInvoiceId { get; set; }
    [ForeignKey("PurchaseInvoiceId")]
    public PurchaseInvoice? PurchaseInvoice { get; set; }





}
