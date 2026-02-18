using FullPos.Data;
using FullPos.Models;
using Microsoft.EntityFrameworkCore;

namespace FullPos.Services
{
    public class OutletService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        public OutletService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<List<Outlet>> GetAllOutletAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Outlets.AsNoTracking().ToListAsync();
        }
        public async Task<Outlet?> GetOutletByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Outlets.FindAsync(id);
        }
        public async Task AddOutletAsync(Outlet outlet)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Outlets.Add(outlet);
            await context.SaveChangesAsync();
        }
        public async Task UpdateOutletAsync(Outlet updated)
        {
            using var context = _contextFactory.CreateDbContext();

            var outlet = await context.Outlets.FindAsync(updated.OutletId);

            if (outlet == null)
                return;

            // ✅ حذف الصورة القديمة إذا تم تغييرها
            if (!string.IsNullOrEmpty(outlet.LogoPath) && outlet.LogoPath != updated.LogoPath)
            {
                var oldPath = Path.Combine("wwwroot", outlet.LogoPath.TrimStart('/'));
                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            context.Entry(outlet).CurrentValues.SetValues(updated);
            await context.SaveChangesAsync();
        }
        public async Task DeleteOutletAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var outlet = await context.Outlets
                .Include(o => o.ProductStocks)
                .FirstOrDefaultAsync(o => o.OutletId == id);

            if (outlet != null)
            {
                context.ProductStocks.RemoveRange(outlet.ProductStocks);
                context.Outlets.Remove(outlet);
                await context.SaveChangesAsync();
            }
        }
        public async Task<int> CountAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Outlets.CountAsync();
        }
    }
}
