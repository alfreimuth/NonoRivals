using Microsoft.EntityFrameworkCore;
using NonoRivals.BL;
using NonoRivals.BL.Managers.PuzzleManagers;
using NonoRivals.PL.Data;
using NonoRivals.PL.Entities;
using NonoRivals.UI;
using NonoRivals.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Components
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// UI Services
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<NavigationService>();
builder.Services.AddScoped<IPuzzleProgressService, PuzzleProgressService>();
builder.Services.AddScoped<UIStateService>();
builder.Services.AddScoped<PuzzleStorageManager>();

// HttpClient
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://dvdcentralapi-500202722.azurewebsites.net/")
});

// Database
builder.Services.AddDbContext<NonoRivalsEntities>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Managers (BL layer)
builder.Services.AddScoped<NonoRivals.BL.Managers.PlayerManager>();
builder.Services.AddScoped<NonoRivals.BL.Managers.LeaderboardManager>();
builder.Services.AddScoped<NonoRivals.BL.Managers.TournamentManager>();
builder.Services.AddScoped<NonoRivals.BL.WalletManager>();
builder.Services.AddScoped<PuzzleStorageManager>();
builder.Services.AddScoped<PuzzleManager>();
builder.Services.AddScoped<GridManager>();

// UI / API Services
builder.Services.AddScoped<CurrentPlayerService>();
builder.Services.AddScoped<IPuzzleService, PuzzleService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map components
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();
