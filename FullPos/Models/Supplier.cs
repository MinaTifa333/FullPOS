using System.ComponentModel.DataAnnotations;

namespace FullPos.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المورد مطلوب"), MaxLength(150)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string? CompanyName { get; set; }

        [MaxLength(100)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(300)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? TaxNumber { get; set; }

        public bool IsActive { get; set; } = true;

        // علاقة المورد مع فواتير المشتريات
        //public ICollection<PurchaseInvoice>? PurchaseInvoices { get; set; }
    }

}
