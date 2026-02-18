using FullPos.Data;
using FullPos.Models;
using Microsoft.EntityFrameworkCore;

namespace FullPos.Services
{
    public class CategoryService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        public CategoryService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.AsNoTracking().ToListAsync();
        }
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.FindAsync(id);
        }
        public async Task<Category?> GetCategoryWithProductsAsync(int categoryId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories
                .Include(c => c.Products)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }
        public async Task AddCategoryAsync(Category category)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Categories.Add(category);
            await context.SaveChangesAsync();
        }
        public async Task UpdateCategoryAsync(Category category)
        {
            using var context = _contextFactory.CreateDbContext();
            var existing = await context.Categories.FindAsync(category.CategoryId);
            if (existing != null)
            {
                existing.Name = category.Name;
                await context.SaveChangesAsync();
            }
        }
        public async Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var category = await context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return (false, "الصنف غير موجود.");

            if (category.Products.Any())
                return (false, "لا يمكن حذف الصنف لوجود منتجات مرتبطة به");

            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return (true, null);
        }
        public async Task<int> CountAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.CountAsync();
        }
    }
}
