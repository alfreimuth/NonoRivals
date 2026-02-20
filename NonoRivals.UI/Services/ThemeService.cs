using Microsoft.JSInterop;

namespace NonoRivals.UI.Services;

public sealed class ThemeService
{
    private const string DefaultTheme = "light";

    private readonly IJSRuntime _js;
    private IJSObjectReference? _interopModule;
    private bool _initialized;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
    }

    public string CurrentTheme { get; private set; } = DefaultTheme;

    public event Action? OnChange;

    private async Task EnsureInteropLoadedAsync()
    {
        if (_interopModule is not null)
            return;

        try
        {
            // IMPORTANT: relative path so it respects <base href="...">
            _interopModule = await _js.InvokeAsync<IJSObjectReference>("import", "./js/interop.js");
        }
        catch (JSException ex)
        {
            // This is the root cause when data-theme/localStorage stay null.
            throw new InvalidOperationException(
                "Failed to load ./js/interop.js via dynamic import. " +
                "Ensure the file exists at wwwroot/js/interop.js and static files are enabled.",
                ex);
        }
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;

        await EnsureInteropLoadedAsync();

        var theme = await _js.InvokeAsync<string>("nonoTheme.init");
        CurrentTheme = string.IsNullOrWhiteSpace(theme) ? DefaultTheme : theme;

        _initialized = true;
        OnChange?.Invoke();
    }

    public async Task<string> GetThemeAsync()
    {
        await EnsureInteropLoadedAsync();

        var theme = await _js.InvokeAsync<string>("nonoTheme.get");
        CurrentTheme = string.IsNullOrWhiteSpace(theme) ? DefaultTheme : theme;

        return CurrentTheme;
    }

    public async Task SetThemeAsync(string theme)
    {
        await EnsureInteropLoadedAsync();

        if (string.IsNullOrWhiteSpace(theme))
            theme = DefaultTheme;

        var applied = await _js.InvokeAsync<string>("nonoTheme.set", theme);
        CurrentTheme = string.IsNullOrWhiteSpace(applied) ? DefaultTheme : applied;

        OnChange?.Invoke();
    }
}