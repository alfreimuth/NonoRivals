using Microsoft.EntityFrameworkCore;
using NonoRivals.BL;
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
builder.Services.AddScoped<UIStateService>();

// HttpClient
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7065/")
});

// Database
builder.Services.AddDbContext<NonoRivalsEntities>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Managers (BL layer)
builder.Services.AddScoped<PlayerManager>();
builder.Services.AddScoped<LeaderboardManager>();
builder.Services.AddScoped<TournamentManager>();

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