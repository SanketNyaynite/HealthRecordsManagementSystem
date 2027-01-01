
using HealthRecordsManagementSystem.Components;
using HealthRecordsManagementSystem.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using HealthRecordsManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

// Database
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Identity configuration
builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Authentication cookie
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.Cookie.Name = "HealthRecords.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;

        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/Account/Login");
    options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
});

builder.Services.AddScoped<PdfExtractionService>();
builder.Services.AddScoped<LabResultParser>();

var app = builder.Build();

await IdentitySeeder.SeedAsync(
    app.Services,
    builder.Configuration);

// HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

//app.MapStaticAssets();
app.MapStaticAssets().AllowAnonymous();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapRazorPages();


app.MapGet("/documents/download/{id:int}",
    async (
        int id,
        ApplicationDbContext db,
        HttpContext context,
        IWebHostEnvironment environment) =>
    {
        var userId = context.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Results.Unauthorized();

        var document = await db.MedicalDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(d =>
                d.Id == id && d.UserId == userId);

        if (document == null)
            return Results.NotFound();

        var directory = Path.Combine(
            environment.ContentRootPath,
            "App_Data",
            "MedicalDocuments");

        var fullPath = Path.GetFullPath(
            Path.Combine(directory, document.StoredFileName));

        var rootPath = Path.GetFullPath(directory)
            + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(
            rootPath, StringComparison.OrdinalIgnoreCase))
        {
            return Results.BadRequest();
        }

        if (!File.Exists(fullPath))
            return Results.NotFound();

        return Results.File(
            fullPath,
            document.ContentType,
            document.OriginalFileName);
    })
    .RequireAuthorization();


app.Run();
