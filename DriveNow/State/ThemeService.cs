using Microsoft.JSInterop;

namespace DriveNow.State;

/// <summary>Light/dark mode using Bootstrap's data-bs-theme attribute, remembered in localStorage.</summary>
public class ThemeService(IJSRuntime js)
{
    // True while dark mode is active.
    public bool IsDark { get; private set; }
    // Raised after the theme changes so components can re-render.
    public event Action? OnChange;

    // Reads the saved theme from localStorage (via wwwroot/js/app.js). Must run after first render.
    public async Task InitializeAsync()
    {
        try
        {
            IsDark = await js.InvokeAsync<string>("driveNow.getTheme") == "dark";
            OnChange?.Invoke();
        }
        catch (JSException)
        {
            IsDark = false;
        }
    }

    // Switches between light and dark and saves the choice in the browser.
    public async Task ToggleAsync()
    {
        IsDark = !IsDark;
        await js.InvokeVoidAsync("driveNow.setTheme", IsDark ? "dark" : "light");
        OnChange?.Invoke();
    }
}
