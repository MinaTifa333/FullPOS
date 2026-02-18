using FullPos.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FullPos.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Outlet> Outlets => Set<Outlet>();
        public DbSet<ProductStock> ProductStocks => Set<ProductStock>();
        public DbSet<OnlineOrder> OnlineOrders => Set<OnlineOrder>();
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        public DbSet<UserOutlet> UserOutlets => Set<UserOutlet>();
        public DbSet<OnlineOrderItem> OnlineOrderItems { get; set; }
        public DbSet<OnlineCartItem> OnlineCartItems { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }



        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<PurchaseInvoice> PurchaseInvoices { get; set; }
        public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }




        // إضافة DbSet جديد للصلاحيات
        public DbSet<UserCategoryPermission> UserCategoryPermissions => Set<UserCategoryPermission>();
        public DbSet<UserOutletPermission> UserOutletPermissions => Set<UserOutletPermission>();
        public DbSet<UserCustomerPermission> UserCustomerPermission => Set<UserCustomerPermission>();
        public DbSet<UserProductPermission> UserProductPermission => Set<UserProductPermission>();
        public DbSet<ShopInfo> ShopInfos => Set<ShopInfo>();
        public DbSet<StockTransferLog> StockTransferLogs { get; set; } = null!;

  


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OnlineOrder>()
            .HasMany(o => o.OrderItems)
            .WithOne(i => i.OnlineOrder)
            .HasForeignKey(i => i.OnlineOrderId)
            .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<ProductStock>()
                .HasIndex(p => new { p.ProductId, p.OutletId })
                .IsUnique();

            // تعريف المفتاح الأساسي والترابط لـ UserOutlet
            builder.Entity<UserOutlet>()
                .HasKey(uo => new { uo.UserId, uo.OutletId });

            builder.Entity<UserOutlet>()
                .HasOne(uo => uo.User)
                .WithMany(u => u.UserOutlets)
                .HasForeignKey(uo => uo.UserId);

            builder.Entity<UserOutlet>()
                .HasOne(uo => uo.Outlet)
                .WithMany(o => o.UserOutlets)
                .HasForeignKey(uo => uo.OutletId);

            // تعريف المفتاح الأساسي لـ UserCategoryPermission
            builder.Entity<UserCategoryPermission>()
                .HasKey(ucp => ucp.UserId);

            // تعريف المفتاح الأساسي والترابط لـ UserOutletPermission
            builder.Entity<UserOutletPermission>()
                   .HasKey(uop => new { uop.UserId, uop.OutletId });
            // تعريف المفتاح الأساسي والترابط لـ UserCustomerPermission
            builder.Entity<UserCustomerPermission>()
                   .HasKey(uop => new { uop.UserId, uop.CustomerId });
            // تعريف المفتاح الأساسي والترابط لـ UserProductPermission
            builder.Entity<UserProductPermission>()
                   .HasKey(uop => new { uop.UserId, uop.ProductId });


                        builder.Entity<Payment>()
                .HasOne<PurchaseInvoice>()
                .WithMany(pi => pi.Payments)
                .HasForeignKey(p => p.PurchaseInvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<StockTransferLog>(entity =>
            {
                entity.HasKey(st => st.StockTransferLogId);

                entity.HasOne(st => st.Product)
                      .WithMany()
                      .HasForeignKey(st => st.ProductId)
                      .OnDelete(DeleteBehavior.Cascade); // يمكن تركه Cascade لأن حذف منتج يحذف لوج النقل منطقي

                entity.HasOne(st => st.FromOutlet)
                      .WithMany()
                      .HasForeignKey(st => st.FromOutletId)
                      .OnDelete(DeleteBehavior.NoAction); // مهم: NoAction

                entity.HasOne(st => st.ToOutlet)
                      .WithMany()
                      .HasForeignKey(st => st.ToOutletId)
                      .OnDelete(DeleteBehavior.NoAction); // مهم: NoAction
            });


        }
    }
}
