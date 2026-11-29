# Veto.Core

The foundation every Veto component is built on: `VetoComponentBase` and `VetoInputBase<T>`, the
CSS and style builders, the shared enums (`VetoColor`, `VetoVariant`, `VetoSpacing`, …) and the
design tokens stylesheet.

See the design tokens in the docs site: <https://veto.blackpanda.be/docs/theming/tokens>

You rarely install this directly. Every Veto component package depends on it, and the `Veto`
package brings in everything. Install it on its own to build your own components on the same
contract and tokens.

## Install

```powershell
dotnet add package Veto.Core
```

## Setup

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`. Every Veto component
reads its colours, spacing and radii from the tokens defined in it:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

Two optional sheets, linked after it. Veto components need neither:

```html
<!-- A small reset (box-sizing, margins, media, form fonts). Focus outlines are left alone. -->
<link rel="stylesheet" href="_content/Veto.Core/veto-reset.css" />
<!-- Layout helpers: veto-d-flex, veto-items-center, veto-gap-4, veto-mb-6, veto-px-3, veto-w-100... -->
<link rel="stylesheet" href="_content/Veto.Core/veto-utilities.css" />
```

Spacing utilities use steps 0-6 of the `--veto-space-*` scale. Breakpoint hiding
(`veto-hide-below-md`, `veto-hide-from-lg`, ...) is already in `VetoStyles.css`.
Shadow tokens run `--veto-shadow-sm`, `-md`, `-lg`, `-xl`.

## Usage

Style your own markup with the same tokens, so it follows the theme:

```css
.my-panel {
    color: var(--veto-color-text);
    background: var(--veto-color-surface-raised);
    border: 1px solid var(--veto-color-border);
    border-radius: var(--veto-radius-md);
}
```

Every Veto tooltip layers at one token, so a single line moves them all above your own
overlays:

```css
:root { --veto-z-tooltip: 2000; }
```

## Documentation

The design tokens are documented on the Veto docs site at `/docs/theming/tokens`. Source and
issues: https://github.com/G-HK/Veto

## API reference

### VetoComponentBase

Base class for every Veto component that is not a form field - buttons, tables, tooltips, layout pieces. Supplies the `IVetoComponent` parameter surface and the class/style plumbing each component's markup binds to.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Class` | `string?` |  | Extra CSS classes appended after the component's own classes. |
| `Style` | `string?` |  | Inline styles appended after the component's own. |
| `Id` | `string?` |  | The root element's `id`. When not supplied a stable one is generated so labels and `aria-*` references always have something to point at. |
| `TestId` | `string?` |  | Rendered as `data-testid`; the stable hook for end-to-end tests. |
| `Visible` | `bool` | `true` | When false the component renders nothing at all. |
| `AdditionalAttributes` | `IReadOnlyDictionary<string, object>?` |  | Unmatched attributes, splatted onto the root element. |
| `RootWidth` | `string?` |  | The root element's width, as a CSS length. Null leaves it to the stylesheet. |
| `RootHeight` | `string?` |  | The root element's height, as a CSS length. |
| `RootMinWidth` | `string?` |  | The root element's minimum width, as a CSS length. |
| `RootMaxWidth` | `string?` |  | The root element's maximum width, as a CSS length. |
| `RootMinHeight` | `string?` |  | The root element's minimum height, as a CSS length. |
| `RootMaxHeight` | `string?` |  | The root element's maximum height, as a CSS length. |
| `RootMargin` | `VetoSpacing?` |  | Space outside the root element, as a step on the shared spacing scale. |
| `RootPadding` | `VetoSpacing?` |  | Space inside the root element, as a step on the shared spacing scale. Distinct from the `Padding` that `VetoCard` and `VetoContainer` own, which pads the regions inside those components rather than their root. |
| `RootOverflow` | `VetoOverflow?` |  | How the root element treats content that does not fit. Setting it to `Visible` is how a component that clips by default is made to let a popover out of it. |
| `RootTop` | `string?` |  | The root element's offset from the top, as a CSS length. Setting any offset also makes the root positioned, since an offset on a static element does nothing. |
| `RootRight` | `string?` |  | The root element's offset from the right, as a CSS length. |
| `RootBottom` | `string?` |  | The root element's offset from the bottom, as a CSS length. |
| `RootLeft` | `string?` |  | The root element's offset from the left, as a CSS length. |
| `RootTooltip` | `string?` |  | The root element's native tooltip, rendered as its `title` attribute. |
| `RootZIndex` | `int?` |  | The root element's `z-index`, for the times a component has to be lifted above - or pushed below - something it overlaps. Null leaves the stacking order to the stylesheet. |
| `Glow` | `bool` |  | Surrounds the component with a neon glow that breathes in and out. Off by default: a glow means "look here", and a page where everything glows says nothing. |
| `GlowColor` | `string?` |  | The glow's colour - any CSS colour. Defaults to the component's own accent where it has one, and to the theme's accent everywhere else. |
| `Ping` | `bool` |  | Sends a ring expanding out of the component's border and fading, over and over, to draw the eye to something that has changed. Off by default. |
| `PingColor` | `string?` |  | The ring's colour. Defaults to the same accent the glow uses. |
| `RootBordered` | `bool?` |  | Whether the component draws its border. Null - the default - leaves the component's own stylesheet in charge, which is what nearly every component wants. |
| `Extrude` | `bool` |  | Lifts the component off the page, as though it stood out of the screen. Off by default. |
| `ExtrudeDepth` | `string?` |  | How far the component stands out, as a CSS length. Null uses the effect's own default. |

### VetoDataComponentBase<TItem>

Base class for Veto components that show a list of items - tables, lists, pickers. Adds the item sources and row keying to everything `VetoComponentBase` already provides.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TItem>?` |  | The items to show, all at once. Null is treated as empty. |
| `AsyncItems` | `IAsyncEnumerable<TItem>?` |  | The items to show, as a stream read only as far as the component needs - a page, or the next screenful. Pass a new stream to start over (a new filter, say); the old one is cancelled and disposed. Keep the reference stable between renders otherwise: a stream created inline, `AsyncItems="Load()"`, is a new stream on every render. |
| `ItemsProvider` | `ItemsProviderDelegate<TItem>?` |  | Fetches the items a range at a time - a start index and a count, answered with those items and the total. The derived component renders it through Blazor's `Virtualize`, which asks only for the rows in view and cancels requests the user has scrolled past. The base never calls it itself, so `ItemList` stays empty with a provider. |
| `ItemKey` | `Func<TItem, object?>?` |  | A stable key for each item, used as its `@key` so items keep their DOM (and any state inside them) when the list is re-ordered. Keys must be unique. Unset, items are not keyed at all - the item itself is not used, since a list may hold the same item twice. |

### VetoInputBase<TValue>

Base class for every Veto form component. Inherits Blazor's `InputBase<TValue>`, which is what supplies `@bind-Value`, `ValueExpression`, the ambient `EditContext` and the `FieldIdentifier` used for validation - none of that is re-implemented here. Because C# allows only one base class, this cannot also derive from `VetoComponentBase`. Both classes implement `IVetoComponent` and delegate to the same `VetoComponentCore`, so the shared behaviour is written once.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Class` | `string?` |  | Extra CSS classes appended after the component's own classes. |
| `Style` | `string?` |  | Inline styles appended after the component's own. |
| `Id` | `string?` |  | The root element's `id`. When not supplied a stable one is generated so labels and `aria-*` references always have something to point at. |
| `TestId` | `string?` |  | Rendered as `data-testid`; the stable hook for end-to-end tests. |
| `Visible` | `bool` | `true` | When false the component renders nothing at all. |
| `RootWidth` | `string?` |  | The root element's width, as a CSS length. Null leaves it to the stylesheet. |
| `RootHeight` | `string?` |  | The root element's height, as a CSS length. |
| `RootMinWidth` | `string?` |  | The root element's minimum width, as a CSS length. |
| `RootMaxWidth` | `string?` |  | The root element's maximum width, as a CSS length. |
| `RootMinHeight` | `string?` |  | The root element's minimum height, as a CSS length. |
| `RootMaxHeight` | `string?` |  | The root element's maximum height, as a CSS length. |
| `RootMargin` | `VetoSpacing?` |  | Space outside the root element, as a step on the shared spacing scale. |
| `RootPadding` | `VetoSpacing?` |  | Space inside the root element, as a step on the shared spacing scale. Distinct from the `Padding` that `VetoCard` and `VetoContainer` own, which pads the regions inside those components rather than their root. |
| `RootOverflow` | `VetoOverflow?` |  | How the root element treats content that does not fit. Setting it to `Visible` is how a component that clips by default is made to let a popover out of it. |
| `RootTop` | `string?` |  | The root element's offset from the top, as a CSS length. Setting any offset also makes the root positioned, since an offset on a static element does nothing. |
| `RootRight` | `string?` |  | The root element's offset from the right, as a CSS length. |
| `RootBottom` | `string?` |  | The root element's offset from the bottom, as a CSS length. |
| `RootLeft` | `string?` |  | The root element's offset from the left, as a CSS length. |
| `RootTooltip` | `string?` |  | The root element's native tooltip, rendered as its `title` attribute. |
| `RootZIndex` | `int?` |  | The root element's `z-index`, for the times a component has to be lifted above - or pushed below - something it overlaps. Null leaves the stacking order to the stylesheet. |
| `Glow` | `bool` |  | Surrounds the component with a neon glow that breathes in and out. Off by default: a glow means "look here", and a page where everything glows says nothing. |
| `GlowColor` | `string?` |  | The glow's colour - any CSS colour. Defaults to the component's own accent where it has one, and to the theme's accent everywhere else. |
| `Ping` | `bool` |  | Sends a ring expanding out of the component's border and fading, over and over, to draw the eye to something that has changed. Off by default. |
| `PingColor` | `string?` |  | The ring's colour. Defaults to the same accent the glow uses. |
| `RootBordered` | `bool?` |  | Whether the component draws its border. Null - the default - leaves the component's own stylesheet in charge, which is what nearly every component wants. |
| `Extrude` | `bool` |  | Lifts the component off the page, as though it stood out of the screen. Off by default. |
| `ExtrudeDepth` | `string?` |  | How far the component stands out, as a CSS length. Null uses the effect's own default. |
| `Label` | `string?` |  | Text shown in the field's label. When null no label element is rendered. |
| `HelperText` | `string?` |  | Guidance shown under the field. Replaced by the validation message while the field is invalid. |
| `Placeholder` | `string?` |  | Placeholder text shown while the field is empty. |
| `Disabled` | `bool` |  | When true the field cannot be focused or edited. |
| `ReadOnly` | `bool` |  | When true the field can be focused and copied from but not edited. |
| `Required` | `bool` |  | Marks the field as required: renders the required indicator and sets `aria-required`. Actual enforcement comes from the model's validation attributes, not from this flag. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The field's size. |
| `Variant` | `VetoVariant` | `VetoVariant.Outlined` | The field's visual treatment. |
| `Radius` | `string?` |  | Rounds all four corners of the field, as any CSS length (`0`, `8px`, `1rem`). Null keeps the theme's radius. A per-corner parameter wins over this for its corner. The Text variant stays square, and a switch or slider keeps its pill shape. |
| `RadiusTopLeft` | `string?` |  | The top-left corner's radius. Overrides `Radius` for that corner. |
| `RadiusTopRight` | `string?` |  | The top-right corner's radius. Overrides `Radius` for that corner. |
| `RadiusBottomRight` | `string?` |  | The bottom-right corner's radius. Overrides `Radius` for that corner. |
| `RadiusBottomLeft` | `string?` |  | The bottom-left corner's radius. Overrides `Radius` for that corner. |
