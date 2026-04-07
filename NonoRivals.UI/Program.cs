using NonoRivals.UI;
using NonoRivals.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Razor Components + Interactive Server
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// Services
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<NavigationService>();
builder.Services.AddScoped<UIStateService>();

// HTTP Client for API calls
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7065/") });

// Services
builder.Services.AddScoped<IPuzzleService, PuzzleService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<CurrentPlayerService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map Razor Components
app.MapRazorComponents<App>()
   .AddInteractiveServerRenderMode();

app.Run();