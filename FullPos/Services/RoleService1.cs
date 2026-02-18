using FullPos.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


public class RoleService1
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RoleManager<IdentityRole> _roleManager;
    public RoleService1(RoleManager<IdentityRole> roleManager, IServiceScopeFactory scopeFactory)
    {
        _roleManager = roleManager;
        _scopeFactory = scopeFactory;
    }
    public async Task<List<IdentityRole>> GetAllRolesAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Roles.AsNoTracking().ToListAsync();
    }
    public async Task<IdentityResult> AddRoleAsync(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            return await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
        return IdentityResult.Failed(new IdentityError { Description = "الدور موجود بالفعل" });
    }
    public async Task<IdentityResult> DeleteRoleAsync(string roleId)
    {
        var role = await _roleManager.FindByIdAsync(roleId);
        if (role != null)
        {
            return await _roleManager.DeleteAsync(role);
        }
        return IdentityResult.Failed(new IdentityError { Description = "الدور غير موجود" });
    }
}
