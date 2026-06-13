using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Components;
using MyOnlineShop.Data;
using MyOnlineShop.Models;
using MyOnlineShop.Services;

var builder = WebApplication.CreateBuilder(args);

// تشخیص provider: اگه DATABASE_URL وجود داشت (Railway) → PostgreSQL، وگرنه → SQL Server
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
var usePostgres = !string.IsNullOrEmpty(databaseUrl);

if (!usePostgres)
{
    // اطمینان از اجرای LocalDB قبل از اتصال
    try
    {
        using var proc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "sqllocaldb",
            Arguments = "start ProjectModels",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        });
        proc?.WaitForExit(8000);
        await Task.Delay(2000);
    }
    catch { }
}

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
.AddIdentityCookies();

static void ConfigureDb(DbContextOptionsBuilder options, bool postgres, string? pgUrl, string? sqlConn)
{
    if (postgres && pgUrl != null)
        options.UseNpgsql(pgUrl);
    else
        options.UseSqlServer(sqlConn);
}

var pgConn = databaseUrl;
var sqlConn = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    ConfigureDb(options, usePostgres, pgConn, sqlConn));

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    ConfigureDb(options, usePostgres, pgConn, sqlConn),
    ServiceLifetime.Scoped);

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<AppUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<AppUser>, NoOpEmailSender<AppUser>>();

builder.Services.AddHttpClient();
builder.Services.AddScoped<ZarinPalService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<CartStateService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MyOnlineShop.Client._Imports).Assembly);

using (var scope = app.Services.CreateScope())
    await DbSeeder.SeedAdminAsync(scope.ServiceProvider);

app.MapPost("/Account/LogoutPost", async (SignInManager<AppUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/");
}).RequireAuthorization();

app.Run();
