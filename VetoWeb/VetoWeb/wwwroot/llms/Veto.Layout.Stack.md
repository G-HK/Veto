# Veto.Layout.Stack

Lays its children out in a row or a column with consistent spacing.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/stack>

## Install

```powershell
dotnet add package Veto.Layout.Stack
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Layout
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoStack Orientation="VetoOrientation.Horizontal" Gap="VetoSpacing.Medium">
    <div>One</div>
    <div>Two</div>
</VetoStack>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/stack`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoStack

Lays children out in a row or a column with consistent spacing. The most-used layout component in the library - reach for it instead of writing a flex container by hand.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The content to lay out. |
| `Orientation` | `VetoOrientation` | `VetoOrientation.Vertical` | The axis children are laid out on. Vertical by default. |
| `Gap` | `VetoSpacing` | `VetoSpacing.Medium` | The space between children. |
| `Align` | `VetoAlign` | `VetoAlign.Stretch` | Alignment across the layout axis. |
| `Justify` | `VetoJustify` | `VetoJustify.Start` | Distribution along the layout axis. |
| `Wrap` | `bool` |  | Whether children wrap onto further lines when they run out of room. |
| `Reverse` | `bool` |  | Reverses the order children are laid out in, without reordering the markup. |
| `FullHeight` | `bool` |  | Makes the stack fill the height available to it. Useful when it is the direct child of a layout region that already has a height. |
| `Dividers` | `bool` |  | Draws a line between each pair of children, centred in the gap. Follows the orientation: horizontal lines in a column, vertical lines in a row. |
| `DividerColor` | `string?` |  | The divider's colour, as any CSS colour. The theme's border colour when null. |
| `DividerThickness` | `string?` |  | The divider's thickness, as a CSS length. 1px when null. |
| `DividerStyle` | `VetoLineStyle` | `VetoLineStyle.Solid` | Solid, dashed or dotted. Solid by default. |
| `DividerInset` | `string?` |  | How far each divider stops short of both ends, as a CSS length or percentage - "1rem", "15%". Full length when null. An inset line is always solid: `DividerStyle` is ignored while this is set. |
| `DividerAlign` | `VetoLineAlign` | `VetoLineAlign.Center` | Where an inset divider sits: at the start (left in a column, top in a row), centred, or at the end. The line keeps the same length - `DividerInset` trimmed from both ends - and only moves. Centred by default; ignored without an inset. |
