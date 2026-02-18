using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FullPos.Models
{
    public class ProductStock
    {
        [Key]
        public int ProductStockId { get; set; }

        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }

        [ForeignKey(nameof(Outlet))]
        public int OutletId { get; set; }

        public int Quantity { get; set; }

        public virtual Product Product { get; set; } = null!;
        public virtual Outlet Outlet { get; set; } = null!;
    }

}
