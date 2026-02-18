using FullPos.Data;
using FullPos.Models;
using Microsoft.EntityFrameworkCore;

public class CheckService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public CheckService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }
    public async Task<List<Payment>> GetChecksAsync()
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Payments
            .Where(p => p.PaymentType == "شيك")
            .Include(p => p.Invoice)
            .ThenInclude(i => i.Customer)
            .ToListAsync();
    }
    public async Task<Payment?> GetCheckByIdAsync(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.Payments
            .Include(p => p.Invoice)
            .ThenInclude(i => i.Customer)
            .FirstOrDefaultAsync(p => p.PaymentId == id);
    }
    public async Task AddCheckAsync(Payment check)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Payments.Add(check);
        await context.SaveChangesAsync();
    }
    public async Task UpdateCheckAsync(Payment check)
    {
        using var context = _contextFactory.CreateDbContext();
        context.Payments.Update(check);
        await context.SaveChangesAsync();
    }
    public async Task DeleteCheckAsync(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var check = await context.Payments.FindAsync(id);
        if (check != null)
        {
            context.Payments.Remove(check);
            await context.SaveChangesAsync();
        }
    }
}
