using FullPos.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class RoleService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleService(RoleManager<IdentityRole> roleManager, IServiceScopeFactory scopeFactory)
    {
        _roleManager = roleManager;
        _scopeFactory = scopeFactory;
    }

    // ✅ الحصول على كل الأدوار (آمن)
    public async Task<List<IdentityRole>> GetAllRolesAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Roles.AsNoTracking().ToListAsync();
    }

    // ✅ الحصول على صلاحيات الدور بدون استخدام RoleManager
    public async Task<List<string>> GetPermissionsByRoleAsync(string roleName)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var role = await db.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == roleName);

        if (role == null) return new();

        var claims = await db.RoleClaims
            .Where(c => c.RoleId == role.Id && c.ClaimType.StartsWith("Permissions."))
            .Select(c => c.ClaimType)
            .ToListAsync();

        return claims;
    }

    // ✅ إضافة دور جديد
    public async Task<IdentityResult> AddRoleAsync(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            return await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
        return IdentityResult.Failed(new IdentityError { Description = "الدور موجود بالفعل" });
    }

    // ✅ حذف دور
    public async Task<IdentityResult> DeleteRoleAsync(string roleId)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role != null)
        {
            return await _roleManager.DeleteAsync(role);
        }
        return IdentityResult.Failed(new IdentityError { Description = "الدور غير موجود" });
    }

    // ✅ إضافة صلاحية
    public async Task AddPermissionToRoleAsync(string roleName, string permission)
    {
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null) return;

        var existingClaims = await _roleManager.GetClaimsAsync(role);
        if (!existingClaims.Any(c => c.Type == permission))
        {
            await _roleManager.AddClaimAsync(role, new Claim(permission, "true"));
        }
    }

    // ✅ تحديث صلاحيات الدور
    public async Task UpdateRolePermissionsAsync(string roleId, List<string> newPermissions)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role == null) return;

        var existingClaims = await _roleManager.GetClaimsAsync(role);

        foreach (var claim in existingClaims.Where(c => c.Type.StartsWith("Permissions.")))
        {
            await _roleManager.RemoveClaimAsync(role, claim);
        }

        foreach (var permission in newPermissions)
        {
            await _roleManager.AddClaimAsync(role, new Claim(permission, "true"));
        }
    }
}
