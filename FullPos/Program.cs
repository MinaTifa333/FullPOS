
using DinkToPdf;
using DinkToPdf.Contracts;
using FullPos.Components;
using FullPos.Components.Account;
using FullPos.Components.Pages.Invoice;
using FullPos.Data;
using FullPos.Hubs;
using FullPos.Services;
using FullPos.Services.CartState;
using FullPos.Services.DTO;
using FullPos.Services.Export;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Radzen;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<PDFExportService>();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<OutletService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<PrintComponent>();
builder.Services.AddScoped<CheckService>();
builder.Services.AddScoped<RoleService1>();
builder.Services.AddSingleton<FullPos.Services.CartStateService>(); 
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddRadzenComponents();
builder.Services.AddScoped<DarkModeService>();
builder.Services.AddScoped<ExportServiceProducts>();
builder.Services.AddScoped<ExportServiceChecks>();
builder.Services.AddScoped<ExportServiceCustomers>();
builder.Services.AddScoped<QRCodeService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<PermissionService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<PurchaseInvoiceService>();
builder.Services.AddScoped<IShopInfoService, ShopInfoService>();
builder.Services.AddScoped<HeadService>();
builder.Services.AddScoped<KashierPaymentService>();


builder.Services.AddSignalR();
builder.Services.AddResponseCompression(opts =>
{
    opts.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes;
});
builder.Services.AddSingleton<OrderNotificationService>();
builder.Services.AddScoped<CheckNotificationService>();
builder.Services.AddHostedService<DueChecksBackgroundService>();



builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

        // اختياري لكن موصى به لتجنب مشاكل في الـ External Login
        options.SignInScheme = IdentityConstants.ExternalScheme;

        // اختياري: للحصول على البريد والصورة من Google
        options.Scope.Add("profile");
        options.Scope.Add("email");
    });

builder.Services.AddServerSideBlazor().AddCircuitOptions(options =>
{
    options.DetailedErrors = true;
});

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)); ;



builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.User.AllowedUserNameCharacters = null;  // يسمح بكل الرموز والمسافات واليونيكود (مثل الأحرف العربية)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 1;
    options.SignIn.RequireConfirmedAccount = false;
})
    //دا لتشغيل الرولات 
.AddRoles<IdentityRole>() 
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

app.MapHub<OrderNotificationHub>(OrderNotificationHub.HubUrl);
app.MapHub<CheckNotificationHub>(CheckNotificationHub.HubUrl);





// لانشاء اول يوزر يكون ادمن
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleService = services.GetRequiredService<RoleService>(); // تأكد من تسجيل RoleService في DI

    // كل الصلاحيات المتاحة
    var allPermissions = new List<string>
    {
        "Permissions.categories.View",
        "Permissions.categories.Add",
        "Permissions.categories.Edit",
        "Permissions.categories.Delete",
        "Permissions.users.View",
        "Permissions.users.Add",
        "Permissions.users.Edit",
        "Permissions.users.Delete",
        "Permissions.checks.View",
        "Permissions.checks.Add",
        "Permissions.checks.Edit",
        "Permissions.checks.Delete",
        "Permissions.customers.View",
        "Permissions.customers.Add",
        "Permissions.customers.Edit",
        "Permissions.customers.Delete",
        "Permissions.outlets.View",
        "Permissions.outlets.Add",
        "Permissions.outlets.Edit",
        "Permissions.outlets.Delete",
        "Permissions.products.View",
        "Permissions.products.Add",
        "Permissions.products.Edit",
        "Permissions.products.Delete",
        "Permissions.onlineOrders.View",
        "Permissions.onlineOrders.Print",
        "Permissions.onlineOrdersManage.View",
        "Permissions.onlineOrdersManage.Edit",
        "Permissions.onlineOrdersManage.Print",
        "Permissions.unpaidchecks.View",
        "Permissions.unpaidchecks.Export",
        "Permissions.CanViewReports.customerreports.View",
        "Permissions.CanViewReports.customerreports.Export",
        "Permissions.CanViewReports.customerInvoiceReport.View",
        "Permissions.CanViewReports.customerInvoiceReport.Export",
        "Permissions.CanViewReports.customerInvoiceReport.Print",
        "Permissions.CanViewReports.reportProducts.View",
        "Permissions.CanViewReports.reportProducts.Export",
        "Permissions.invoice.View",
        "Permissions.invoice.Add",
        "Permissions.invoice.Edit",
        "Permissions.invoice.Delete",
        "Permissions.invoice.Return",
        "Permissions.invoice.AddPayment",
        "Permissions.invoice.Print",
        "Permissions.CanViewReports.View",
        "Permissions.purchaseInvoice.View",
        "Permissions.purchaseInvoice.Add",
        "Permissions.purchaseInvoice.Edit",
        "Permissions.purchaseInvoice.Delete",
        "Permissions.purchaseInvoice.Print",
        "Permissions.purchaseinvoices.AddPayment",
        "Permissions.purchaseinvoices.DeletePayment",
        "Permissions.suppliers.View",
        "Permissions.suppliers.Add",
        "Permissions.suppliers.Edit",
        "Permissions.suppliers.Delete",
        "Permissions.purchaseinvoices.View",
        "Permissions.purchaseinvoices.Add",
        "Permissions.purchaseinvoices.Delete",
        "Permissions.purchaseinvoices.edit",
        "Permissions.purchaseinvoices.Print",
        "Permissions.shopInfo.View",
        "Permissions.shopInfo.Edit",
    };

    // 1. إنشاء الأدوار "Admin" و "Customer" إذا لم تكن موجودة
    var roles = new[] { "Admin", "Customer" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (result.Succeeded)
            {
                // تفعيل الصلاحيات مباشرة بعد إنشاء الدور
                if (role == "Admin")
                {
                    foreach (var perm in allPermissions)
                    {
                        await roleService.AddPermissionToRoleAsync(role, perm);
                    }
                }
                else if (role == "Customer")
                {
                    var defaultCustomerPermissions = new List<string>
                    {
                        "Permissions.onlineOrders.View",
                        "Permissions.onlineOrders.Print"
                    };
                    foreach (var perm in defaultCustomerPermissions)
                    {
                        await roleService.AddPermissionToRoleAsync(role, perm);
                    }
                }
            }
        }
    }

    // 2. إنشاء مستخدم إداري admin@system.com إذا لم يكن موجودًا
    var adminEmail = "admin@system.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(adminUser, "Admin@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}

app.MapGet("/download/{fileName}", async (string fileName, HttpContext http) =>
{
    var path = Path.Combine(Path.GetTempPath(), fileName);
    if (!File.Exists(path)) return Results.NotFound();

    var bytes = await File.ReadAllBytesAsync(path);
    return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
});

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapAdditionalIdentityEndpoints();
app.Run();
