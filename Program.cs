using Blessanger.Web.Data;
using Blessanger.Web.Data.Entities;
using Blessanger.Web.Hubs;
using Blessanger.Web.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────────
var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=blessanger.db";

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlite(connStr));

// ── Identity ──────────────────────────────────────────────────
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/login";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

// ── Blazor & SignalR ──────────────────────────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR(opts =>
{
    opts.EnableDetailedErrors = true;
});

// ── Application Services ──────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<UserService>();

// ── FluentValidation ──────────────────────────────────────────
builder.Services.AddValidatorsFromAssemblyContaining<RegisterModelValidator>();

// ── Auth ──────────────────────────────────────────────────────
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();

var app = builder.Build();

// ── Middleware ────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// ── Blazor ────────────────────────────────────────────────────
app.MapRazorComponents<Blessanger.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.MapHub<ChatHub>("/chathub");

// ── Auth endpoints ────────────────────────────────────────────
app.MapPost("/api/logout", async (SignInManager<AppUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
}).RequireAuthorization();

app.MapGet("/api/signin", async (
    string username,
    string password,
    string returnUrl,
    SignInManager<AppUser> signInManager) =>
{
    var result = await signInManager.PasswordSignInAsync(
        username, password, isPersistent: false, lockoutOnFailure: false);
    return result.Succeeded
        ? Results.Redirect(string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl)
        : Results.Redirect("/login?error=1");
});

// ── DB init ───────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Enable FK support for SQLite
    await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = OFF;");
    await db.Database.MigrateAsync();
    await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");

    // Seed demo users
    var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    if (!db.Users.Any())
    {
        var alice = new AppUser
        {
            UserName = "alice",
            Email = "alice@blessanger.app",
            DisplayName = "Alice",
            Status = "Always here 💬",
            EmailConfirmed = true
        };
        var bob = new AppUser
        {
            UserName = "bob",
            Email = "bob@blessanger.app",
            DisplayName = "Bob",
            Status = "Available",
            EmailConfirmed = true
        };
        await userMgr.CreateAsync(alice, "password123");
        await userMgr.CreateAsync(bob, "password123");
    }
}

app.Run();
