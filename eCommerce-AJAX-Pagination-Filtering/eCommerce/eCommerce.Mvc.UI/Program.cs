
using eCommerce.Application;
using eCommerce.Application.Payments;
using eCommerce.Dal;
using eCommerce.Infrastructure;
using eCommerce.Mvc.UI.CustomMiddlewares;
using eCommerce.Mvc.UI.Data;
using eCommerce.Mvc.UI.Filter;
using eCommerce.Mvc.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configure QuestPDF License
QuestPDF.Settings.License = LicenseType.Community;
// ==========================================
// 1. DATABASE CONFIGURATION
// ==========================================

builder.Services.AddDbContext<ECommerceDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("BajajEcomDbNov26Db"));
});

builder.Services.AddDbContext<SecurityDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SecurityDbContext"));
});

// ==========================================
// 2. ASP.NET CORE IDENTITY
// ==========================================

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<SecurityDbContext>();

// ==========================================
// 3. REPOSITORY REGISTRATION
// ==========================================

builder.Services.AddinfrastructureRegistration();

// ==========================================
// 4. APPLICATION SERVICES
// ==========================================

builder.Services.AddServiceRegistration();

// ==========================================
// 5. MEMORY CACHE
// ==========================================

builder.Services.AddMemoryCache();

// ==========================================
// 6. MVC AND RAZOR PAGES
// ==========================================

builder.Services.AddControllersWithViews(config =>
{
    config.Filters.Add(new BajajGlobalFilter());
});
builder.Services.AddRazorPages();

// ==========================================
// 7. RAZORPAY CONFIGURATION
// ==========================================

// Read Razorpay settings from appsettings.json
builder.Services.Configure<RazorpayOptions>(
    builder.Configuration.GetSection("Razorpay"));

// Register Razorpay payment service with HttpClient
builder.Services.AddHttpClient<
    ICheckoutPaymentService,
    RazorpayCheckoutPaymentService>();

// ==========================================
// 8. SESSION CONFIGURATION
// ==========================================

builder.Services.AddSession(sessionConfig =>
{
    sessionConfig.Cookie.HttpOnly = true;
    sessionConfig.Cookie.IsEssential = true;

    // sessionConfig.Cookie.Expiration = new TimeSpan(00, 10, 00);
});

// ==========================================
// BUILD APPLICATION
// ==========================================
builder.Services.AddScoped<InvoicePdfService>();
var app = builder.Build();

// ==========================================
// 9. HTTP REQUEST PIPELINE
// ==========================================





if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseMiddleware<RequestCorrelationMiddleware>();
app.UseMiddleware<ProductLocationTrackingMiddleware>();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

// ==========================================
// 10. AREA ROUTING
// ==========================================

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// ==========================================
// 11. DEFAULT ROUTING
// ==========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

// ==========================================
// 12. SEED SECURITY DATA
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var roles = new[] { "Admin", "Customer" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role));
        }
    }
}

// ==========================================
// 13. CREATE ADMIN USER
// ==========================================

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    string adminUser = "admin@ecommerce.com";
    string adminPassword = "Welcome@123";

    if (await userManager.FindByEmailAsync(adminUser) == null)
    {
        var user = new ApplicationUser()
        {
            UserName = adminUser,
            Email = adminUser
        };

        var result = await userManager.CreateAsync(
            user, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
    }
}

// ==========================================
// RUN APPLICATION
// ==========================================

app.Use(async (context, next) =>
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Before Function: {context.Request.Path}");
    await next();
    //Console.BackgroundColor = ConsoleColor.DarkRed;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"After Function: {context.Request.Path}");
   

});


app.UseMiddleware<LoginMiddleware>();
app.Run();
