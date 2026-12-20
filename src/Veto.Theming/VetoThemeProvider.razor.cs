using Microsoft.AspNetCore.Components;

namespace Veto.Theming;

/// <summary>
/// Wraps the app, boots <see cref="IVetoThemeService"/> once the page is interactive, and
/// emits the app's palette overrides as CSS custom properties. Place it around the router
/// in the app's layout - one per app.
/// </summary>
/// <remarks>
/// It renders no element of its own, so it never disturbs a layout. Appearance itself is
/// carried by the <c>data-veto-theme</c> attribute on <c>&lt;html&gt;</c>, which the service
/// maintains; this component only supplies overrides and keeps the tree re-rendering when
/// the theme changes.
/// </remarks>
public partial class VetoThemeProvider : IDisposable
{
    private string? _css;
    private bool _subscribed;
    private VetoTheme? _appliedTheme;

    /// <summary>The app's content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Palette overrides to apply. Anything left null on the theme keeps the built-in token
    /// value from <c>VetoStyles.css</c>.
    /// </summary>
    [Parameter]
    public VetoTheme? Theme { get; set; }

    /// <summary>
    /// Pins the app to one mode - <c>Light</c> for a light-only site. The OS setting, a stored
    /// choice and other tabs are all ignored, and the provider puts the mode back if anything
    /// changes it. Null, the default, leaves the mode to the user and <see cref="IVetoThemeService"/>.
    /// </summary>
    /// <remarks>Pinning also stores the mode, so <c>veto-theme-init.js</c> applies it before the
    /// first paint on later visits.</remarks>
    [Parameter]
    public VetoThemeMode? Mode { get; set; }

    private bool _interactive;

    private string? PinnedAttribute => Mode switch
    {
        VetoThemeMode.Light => "light",
        VetoThemeMode.Dark => "dark",
        _ => null
    };

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        ThemeService.Changed += OnThemeChangedAsync;
        _subscribed = true;
    }

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync ()
    {
        // Only when the parameter itself changes. A layout re-renders its provider on every
        // navigation, and comparing against the service instead would put the layout's theme
        // back over one the app chose at runtime through SetThemeAsync.
        if (Theme is not null && !ReferenceEquals(Theme, _appliedTheme))
        {
            _appliedTheme = Theme;
            await ThemeService.SetThemeAsync(Theme);
        }

        _css = ThemeService.Theme.HasOverrides
            ? ThemeService.Theme.ToCss()
            : null;

        // A Mode changed at runtime applies at once; the first one waits for InitializeAsync,
        // which would otherwise overwrite it with the stored mode.
        if (_interactive)
        {
            await PinModeAsync();
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync ( bool firstRender )
    {
        // JS interop is unavailable while prerendering, so the stored mode and the OS
        // preference can only be read once the component is interactive.
        if (firstRender)
        {
            await ThemeService.InitializeAsync();
            _interactive = true;
            await PinModeAsync();
        }
    }

    private Task PinModeAsync ()
        => Mode is { } mode && ThemeService.Mode != mode
            ? ThemeService.SetModeAsync(mode)
            : Task.CompletedTask;

    private async Task OnThemeChangedAsync ()
    {
        // Another tab or a toggle moved a pinned app off its mode: put it back. SetModeAsync
        // raises Changed again, which lands here with the modes equal and stops.
        if (_interactive && Mode is { } mode && ThemeService.Mode != mode)
        {
            await ThemeService.SetModeAsync(mode);
            return;
        }

        _css = ThemeService.Theme.HasOverrides ? ThemeService.Theme.ToCss() : null;
        await InvokeAsync(StateHasChanged);
    }

    /// <inheritdoc />
    public void Dispose ()
    {
        if (_subscribed)
        {
            ThemeService.Changed -= OnThemeChangedAsync;
        }
    }
}