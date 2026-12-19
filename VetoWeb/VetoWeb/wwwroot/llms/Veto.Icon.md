# Veto.Icon

`VetoIcon` and `VetoIcons`, the built-in SVG icon set. No icon font and no external requests.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/icon>

## Install

```powershell
dotnet add package Veto.Icon
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoIcon Icon="@VetoIcons.Search" />

<!-- Up to Giant (4rem) for detailed icons such as VetoIcons.StarOrbs.All -->
<VetoIcon Icon="@VetoIcons.StarOrbs.All" Size="VetoIconSize.Giant" />

<!-- Or any CSS length -->
<VetoIcon Icon="@VetoIcons.StarOrbs.All" CustomSize="6rem" />

<!-- A lighter, heavier or two-tone line -->
<VetoIcon Icon="@VetoIcons.Heart" Variant="VetoIconVariant.Duotone" />

<!-- Another drawing of the same icon, such as a solid twin for an "on" state -->
<VetoIcon Icon="@VetoIcons.Alt.HeartFilled" />
<VetoIcon Icon="@VetoIcons.Alt.ArrowRightCircle" />
```

`VetoIcons.Alt` holds other drawings of common icons. Each name starts with the icon it belongs to.

## Credits

The industry, energy and work icons (`Factory`, `EvCharger`, `Wrench`, `HardHat`, `Network`, `ArrowRight` and the rest of that section) started from [Lucide](https://lucide.dev), ISC licence.

The AI logos in `VetoIcons.AI` are from [Simple Icons](https://simpleicons.org), CC0. They remain their owners' trademarks.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/icon`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoIcon

Renders an SVG icon that inherits its colour and size from context. Pass a constant from `VetoIcons`, your own SVG markup, or SVG elements as child content.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Icon` | `string?` |  | The icon's SVG inner markup, normally a constant from `VetoIcons`. Any SVG markup works as long as it draws with `currentColor`. |
| `ChildContent` | `RenderFragment?` |  | SVG elements to render instead of `Icon`. |
| `Size` | `VetoIconSize` | `VetoIconSize.Medium` | The rendered size. |
| `CustomSize` | `string?` |  | Any CSS length - "5rem", "80px", "3em" - for an icon sized outside the `Size` steps. Set, it wins over `Size`; null, the default, leaves Size in charge. |
| `Title` | `string?` |  | The icon's accessible name. Supply it only when the icon carries meaning no nearby text already conveys; leaving it null keeps the icon decorative and out of the accessibility tree. |
| `StrokeWidth` | `double` | `2` | Stroke width, for matching the weight of surrounding text. |
| `ViewBox` | `string` | `"0 0 24 24"` | The SVG viewBox. Only needs changing for icons not drawn on a 24x24 grid. |
| `Rotation` | `int` |  | Rotation in degrees - reuses one chevron for all four directions. |
| `Spin` | `bool` |  | Spins the icon continuously, for loading states. Ignored under reduced motion. |
| `Color` | `VetoColor?` |  | A theme colour for the icon. Null - the default - inherits the colour of the text around it, which is what an icon beside a label wants. |
| `Flip` | `VetoIconFlip` | `VetoIconFlip.None` | Mirrors the icon - one arrow drawn once serves as its own reflection. |
| `Variant` | `VetoIconVariant` | `VetoIconVariant.Outline` | How the icon is drawn: Outline, Light, Bold or Duotone. Light and Bold scale `StrokeWidth`; Duotone adds a soft fill. Solid icons - the Filled constants and the brand marks - look the same in every variant. |
