namespace FullPos.Services
{

    using global::FullPos.Data;
    using global::FullPos.Models;
    using Microsoft.EntityFrameworkCore;

    public class SupplierService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public SupplierService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Supplier>> GetAllAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Suppliers
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }


        public async Task<Supplier?> GetByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Suppliers.FindAsync(id);
        }

        public async Task AddAsync(Supplier supplier)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Supplier supplier)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Suppliers.Update(supplier);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var supplier = await context.Suppliers.FindAsync(id);
            if (supplier != null)
            {
                supplier.IsActive = false;
                await context.SaveChangesAsync();
            }
        }
    }
}
