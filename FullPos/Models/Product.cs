using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace FullPos.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;
    public string Barcode { get; set; } = null!;
    public string? ImagePath { get; set; }

    public string? Description { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal WholesalePrice { get; set; }

    public decimal? OriginalPrice { get; set; }

    public decimal RetailPrice { get; set; }

    [NotMapped]
    public int QuantityInStock { get; set; }

    [NotMapped]
    public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;

    [NotMapped]
    public int ReviewCount => Reviews.Count;

    public int? CategoryId { get; set; }

    public int? OutletId { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

    public virtual Outlet? Outlet { get; set; }

    public virtual ICollection<ProductStock> ProductStocks { get; set; } = new List<ProductStock>();
    public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    [NotMapped]
    public decimal DiscountPercentage
    {
        get
        {
            if (!OriginalPrice.HasValue || OriginalPrice.Value <= 0 || RetailPrice <= 0)
                return 0;

            if (OriginalPrice.Value <= RetailPrice)
                return 0;

            return Math.Round((OriginalPrice.Value - RetailPrice) / OriginalPrice.Value * 100, 1);
        }
    }

    [NotMapped]
    public bool HasDiscount => DiscountPercentage > 0;



    // العروض
    // ── نظام عرض "اشتري X واحصل على Y مجاناً" ───────────────────────────────
    public bool HasBuyGetOffer { get; set; } = false;

    public int BuyQuantity { get; set; }        // اشتري كم قطعة
    public int GetFreeQuantity { get; set; }    // احصل على كم قطعة مجاناً

    public bool BuyGetIsActive { get; set; } = false;

    public DateTime? BuyGetStartDate { get; set; }
    public DateTime? BuyGetEndDate { get; set; }




}
