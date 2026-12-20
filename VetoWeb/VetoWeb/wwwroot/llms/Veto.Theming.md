# Veto.Theming

Light, dark and system themes for Veto: `VetoThemeProvider`, the `IVetoThemeService` behind it,
and `VetoThemeToggle`. The chosen theme is remembered and applied before first paint, so the
page does not flash.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party
dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/theming/provider>

## Install

```powershell
dotnet add package Veto.Theming
```

## Setup

Register the service in `Program.cs`:

```csharp
builder.Services.AddVetoTheming();
```

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Theming
```

Load the init script and the stylesheet inside `<head>` in `App.razor` or `index.html`. Put the
script first: it applies the saved theme before anything renders.

```html
<script src="_content/Veto.Theming/veto-theme-init.js"></script>
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
@* Once, in the layout: *@
<VetoThemeProvider />

@* Wherever the switch belongs: *@
<VetoThemeToggle ShowSystemOption="true" />
```

Your own colours, one palette for each mode. Every Veto component follows them, including one
pinned to a palette with `ColorScheme`:

```csharp
@inject IVetoThemeService Theme

await Theme.SetThemeAsync(new VetoTheme
{
    Light = new VetoPalette { Primary = "#0f766e", Surface = "#ffffff", Text = "#0f172a" },
    Dark = new VetoPalette { Primary = "#2dd4bf", Surface = "#0b1220", Text = "#e2e8f0" }
});
```

A theme set this way stays applied as people move around the app. The layout's
`<VetoThemeProvider Theme="…">` only applies its own theme again when that parameter changes.

Corner sizes are themed the same way: `RadiusSmall`, `RadiusMedium` and `RadiusLarge`.

A light-only (or dark-only) app pins the mode on the provider. The system setting, a stored
choice and the toggle are then ignored:

```razor
<VetoThemeProvider Mode="VetoThemeMode.Light" />
```

`BorderStrong` colours the edges of controls such as text fields and switches. Keep it at 3:1
or better against `Surface`, so the field can be seen.

## Documentation

The provider and the tokens are documented on the Veto docs site at `/docs/theming/provider`.
Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoThemeProvider

Wraps the app, boots `IVetoThemeService` once the page is interactive, and emits the app's palette overrides as CSS custom properties. Place it around the router in the app's layout - one per app.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The app's content. |
| `Theme` | `VetoTheme?` |  | Palette overrides to apply. Anything left null on the theme keeps the built-in token value from `VetoStyles.css`. |
| `Mode` | `VetoThemeMode?` |  | Pins the app to one mode - `Light` for a light-only site. The OS setting, a stored choice and other tabs are all ignored, and the provider puts the mode back if anything changes it. Null, the default, leaves the mode to the user and `IVetoThemeService`. |

### VetoThemeToggle

Switches the app between light and dark. Renders either a two-state switch or, with `ShowSystemOption`, a three-way Light / System / Dark segmented control.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ShowSystemOption` | `bool` |  | When true, renders Light / System / Dark as a segmented control so the user can hand control back to the operating system. When false (the default) it is a plain switch between light and dark. |
| `Label` | `string` | `"Toggle dark mode"` | The control's accessible name. |
