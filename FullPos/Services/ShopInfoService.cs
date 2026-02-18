// Services/ShopInfoService.cs
using FullPos.Models;
using FullPos.Data;
using Microsoft.EntityFrameworkCore;

namespace FullPos.Services
{
    public interface IShopInfoService
    {
        Task<ShopInfo> GetShopInfoAsync();
        Task SaveShopInfoAsync(ShopInfo shopInfo);
        Task<string> UploadLogoAsync(Stream fileStream, string fileName); // نستقبل Stream + اسم الملف
    }


    public class ShopInfoService : IShopInfoService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

        public ShopInfoService(IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<ShopInfo> GetShopInfoAsync()
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await db.ShopInfos.FirstOrDefaultAsync() ?? new ShopInfo();
        }

        public async Task SaveShopInfoAsync(ShopInfo shopInfo)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var existing = await db.ShopInfos.FirstOrDefaultAsync();

            // إذا كان فيه شعار قديم واختلف عن الجديد → نحذفه من القرص
            if (existing != null &&
                !string.IsNullOrEmpty(existing.LogoPath) &&
                existing.LogoPath != shopInfo.LogoPath)
            {
                DeleteOldLogo(existing.LogoPath);
            }

            if (existing == null)
            {
                db.ShopInfos.Add(shopInfo);
            }
            else
            {
                db.Entry(existing).CurrentValues.SetValues(shopInfo);
            }

            await db.SaveChangesAsync();
        }

        /// <summary>
        /// رفع شعار المحل وإرجاع المسار النسبي
        /// </summary>
        public async Task<string> UploadLogoAsync(Stream fileStream, string originalFileName)
        {
            if (fileStream == null || fileStream.Length == 0)
                return string.Empty;

            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "shop");
            Directory.CreateDirectory(folder);

            var extension = Path.GetExtension(originalFileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folder, uniqueFileName);

            if (fileStream.CanSeek)
                fileStream.Seek(0, SeekOrigin.Begin);

            await using var outputStream = new FileStream(filePath, FileMode.Create);
            await fileStream.CopyToAsync(outputStream);

            return $"/images/shop/{uniqueFileName}";
        }

        // دالة مساعدة لحذف الملف القديم
        private static void DeleteOldLogo(string oldLogoPath)
        {
            try
            {
                if (string.IsNullOrEmpty(oldLogoPath)) return;

                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldLogoPath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }


            catch (Exception ex)
            {
                // لو حصل خطأ في الحذف (مثل الملف مفتوح)، نتجاهله ونكمل
                Console.WriteLine($"فشل حذف الشعار القديم: {ex.Message}");
            }
        }
    }
}