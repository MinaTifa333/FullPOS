using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FullPos.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }
    [JsonIgnore]

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    [JsonIgnore]

    public virtual ICollection<OnlineOrder> OnlineOrders { get; set; } = new List<OnlineOrder>();
}
