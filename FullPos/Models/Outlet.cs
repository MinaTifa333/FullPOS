using System;
using System.Collections.Generic;

namespace FullPos.Models;

public partial class Outlet
{
    public int OutletId { get; set; }

    public string Name { get; set; } = null!;

    public string? Address { get; set; }
    public string? LogoPath { get; set; }

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
    public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
    public ICollection<UserOutlet> UserOutlets { get; set; } = new List<UserOutlet>();

}
