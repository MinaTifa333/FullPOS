// Models/ProductReview.cs
using FullPos.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FullPos.Models;

public class ProductReview
{
    public int ProductReviewId { get; set; }

    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public string UserId { get; set; } = null!;
    public virtual ApplicationUser User { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; } // 1 إلى 5 نجوم

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // اختياري: هل التعليق تمت الموافقة عليه (للمشرف)
    public bool IsApproved { get; set; } = true;
}