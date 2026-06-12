using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ServiceOrderingSystem.Data;
using ServiceOrderingSystem.Data.Entities;
using ServiceOrderingSystem.Services.Cart;
using ServiceOrderingSystem.Services.Implementations;
using ServiceOrderingSystem.Services.Interfaces;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// ─── Logger (bootstrap) ─────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ─── Serilog ────────────────────────────────────────────────────────────
    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day));

    // ─── Database ───────────────────────────────────────────────────────────
    builder.Services.AddDbContext<ApplicationDbContext>(opts =>
        opts.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // ─── Identity ───────────────────────────────────────────────────────────
    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opts =>
    {
        opts.Password.RequiredLength = 8;
        opts.Password.RequireDigit = true;
        opts.Password.RequireUppercase = false;
        opts.Password.RequireNonAlphanumeric = false;
        opts.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

    builder.Services.ConfigureApplicationCookie(opts =>
    {
        opts.LoginPath = "/Account/Login";
        opts.LogoutPath = "/Account/Logout";
        opts.AccessDeniedPath = "/Account/Login";
    });

    // ─── Session ────────────────────────────────────────────────────────────
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(opts =>
    {
        opts.IdleTimeout = TimeSpan.FromHours(2);
        opts.Cookie.HttpOnly = true;
        opts.Cookie.IsEssential = true;
    });

    // ─── HttpContextAccessor ────────────────────────────────────────────────
    builder.Services.AddHttpContextAccessor();

    // ─── Application Services ───────────────────────────────────────────────
    builder.Services.AddScoped<IOrderService, OrderService>();
    builder.Services.AddScoped<IServiceService, ServiceService>();
    builder.Services.AddScoped<ICalculationService, CalculationService>();
    builder.Services.AddScoped<ICustomerService, CustomerService>();
    builder.Services.AddScoped<ICartService, SessionCartService>();

    // ─── AutoMapper ─────────────────────────────────────────────────────────
    builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

    // ─── MVC ────────────────────────────────────────────────────────────────
    builder.Services.AddControllersWithViews();

    // ─── Memory Cache ────────────────────────────────────────────────────────
    builder.Services.AddMemoryCache();

    var app = builder.Build();

    // ─── Migrate & Seed DB ──────────────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
        await SeedRolesAndAdmin(scope.ServiceProvider);
    }

    // ─── Middleware ─────────────────────────────────────────────────────────
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseSerilogRequestLogging();
    app.UseRouting();
    app.UseSession();
    app.UseAuthentication();
    app.UseAuthorization();

    // ─── Routes ─────────────────────────────────────────────────────────────
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
}
finally
{
    Log.CloseAndFlush();
}

// ─── Seed Admin Role & User ──────────────────────────────────────────────────
static async Task SeedRolesAndAdmin(IServiceProvider sp)
{
    var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Admin", "Customer", "Executor" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    // Создаём администратора по умолчанию
    const string adminEmail = "admin@serviceorder.local";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Администратор",
            EmailConfirmed = true,
            IsActive = true
        };
        var result = await userManager.CreateAsync(admin, "Admin@12345");
        if (result.Succeeded)
            await userManager.AddToRoleAsync(admin, "Admin");
    }
}
