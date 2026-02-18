using FullPos.Data;
using FullPos.Models;
using FullPos.Services.DTO;
using Microsoft.EntityFrameworkCore;

namespace FullPos.Services
{
    public class CustomerService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CustomerService(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Customers.AsNoTracking().ToListAsync();
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            using var context = _contextFactory.CreateDbContext();
            var existing = await context.Customers.FindAsync(customer.CustomerId);
            if (existing != null)
            {
                existing.Name = customer.Name;
                existing.Phone = customer.Phone;
                existing.Email = customer.Email;
                existing.Address = customer.Address;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteCustomerAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var customer = await context.Customers
                .Include(c => c.Invoices)
                .Include(c => c.OnlineOrders)
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer != null)
            {
                if (customer.Invoices.Any() || customer.OnlineOrders.Any())
                    throw new InvalidOperationException("لا يمكن حذف العميل لوجود فواتير أو طلبات مرتبطة به.");

                context.Customers.Remove(customer);
                await context.SaveChangesAsync();
            }
        }

        public async Task<int> CountAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Customers.CountAsync();
        }

        public async Task<List<(string Name, int InvoiceCount)>> GetTopCustomersByInvoicesAsync(int top = 5)
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.Customers
                .Where(c => c.Invoices.Any())
                .OrderByDescending(c => c.Invoices.Count)
                .Take(top)
                .Select(c => new ValueTuple<string, int>(c.Name, c.Invoices.Count))
                .ToListAsync();
        }

        public async Task<List<CustomerReportDto>> GetCustomerPurchaseReportsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            return await context.Customers
                .Where(c => c.Invoices.Any())
                .Select(c => new CustomerReportDto
                {
                    Name = c.Name,
                    InvoiceCount = c.Invoices.Count,
                    TotalPurchases = c.Invoices.Sum(i => i.TotalAmount),
                    TotalPaid = c.Invoices
                        .SelectMany(i => i.Payments)
                        .Sum(p => (decimal?)p.Amount) ?? 0
                })
                .OrderByDescending(c => c.TotalPurchases)
                .ToListAsync();
        }

        public async Task<CustomerWithInvoicesReportDto?> GetCustomerWithInvoicesAndDetailsAsync(int customerId)
        {
            using var context = _contextFactory.CreateDbContext();

            var customer = await context.Customers
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.InvoiceItems)
                        .ThenInclude(it => it.Product)
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.Payments)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (customer == null) return null;

            return new CustomerWithInvoicesReportDto
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.Name,
                Invoices = customer.Invoices.Select(i => new InvoiceReportDto
                {
                    InvoiceId = i.InvoiceId,
                    Date = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    Paid = i.Payments.Sum(p => p.Amount),
                    InvoiceItems = i.InvoiceItems.Select(it => new InvoiceItemDto
                    {
                        Product = new ProductDto { Name = it.Product.Name },
                        Quantity = it.Quantity,
                        UnitPrice = it.UnitPrice,
                        Total = it.Total
                    }).ToList()
                }).ToList()
            };
        }

        public async Task<List<CustomerWithInvoicesReportDto>> GetCustomerInvoicesReportAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var customers = await context.Customers
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.Payments)
                .ToListAsync();

            return customers.Select(c => new CustomerWithInvoicesReportDto
            {
                CustomerId = c.CustomerId,
                CustomerName = c.Name,
                Invoices = c.Invoices.Select(i => new InvoiceReportDto
                {
                    InvoiceId = i.InvoiceId,
                    Date = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    Paid = i.Payments.Sum(p => p.Amount),
                    InvoiceItems = null
                }).ToList()
            }).ToList();
        }

        public async Task<CustomerWithInvoicesReportDto?> GetCustomerWithInvoicesOnlyAsync(int customerId)
        {
            using var context = _contextFactory.CreateDbContext();

            var customer = await context.Customers
                .Include(c => c.Invoices)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (customer == null) return null;

            return new CustomerWithInvoicesReportDto
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.Name,
                Invoices = customer.Invoices.Select(i => new InvoiceReportDto
                {
                    InvoiceId = i.InvoiceId,
                    Date = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    Paid = i.Payments?.Sum(p => p.Amount) ?? 0,
                    InvoiceItems = null
                }).ToList()
            };
        }

        public async Task<List<CustomerWithInvoicesReportDto>> GetAllCustomersWithInvoicesAndDetailsAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var customers = await context.Customers
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.InvoiceItems)
                        .ThenInclude(it => it.Product)
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.Payments)
                .ToListAsync();

            return customers.Select(c => new CustomerWithInvoicesReportDto
            {
                CustomerId = c.CustomerId,
                CustomerName = c.Name,
                Invoices = c.Invoices.Select(i => new InvoiceReportDto
                {
                    InvoiceId = i.InvoiceId,
                    Date = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    Paid = i.Payments.Sum(p => p.Amount),
                    InvoiceItems = i.InvoiceItems.Select(it => new InvoiceItemDto
                    {
                        Product = new ProductDto { Name = it.Product.Name },
                        Quantity = it.Quantity,
                        UnitPrice = it.UnitPrice,
                        Total = it.Total
                    }).ToList()
                }).ToList()
            }).ToList();
        }

        public async Task<List<CustomerWithInvoicesReportDto>> GetAllCustomersWithInvoicesOnlyAsync()
        {
            using var context = _contextFactory.CreateDbContext();

            var customers = await context.Customers
                .Include(c => c.Invoices)
                    .ThenInclude(i => i.Payments)
                .ToListAsync();

            return customers.Select(c => new CustomerWithInvoicesReportDto
            {
                CustomerId = c.CustomerId,
                CustomerName = c.Name,
                Invoices = c.Invoices.Select(i => new InvoiceReportDto
                {
                    InvoiceId = i.InvoiceId,
                    Date = i.InvoiceDate,
                    TotalAmount = i.TotalAmount,
                    Paid = i.Payments?.Sum(p => p.Amount) ?? 0,
                    InvoiceItems = null
                }).ToList()
            }).ToList();
        }
        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Customers.FirstOrDefaultAsync(c => c.Email == email);
        }

    }
}