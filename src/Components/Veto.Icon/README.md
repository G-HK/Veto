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
