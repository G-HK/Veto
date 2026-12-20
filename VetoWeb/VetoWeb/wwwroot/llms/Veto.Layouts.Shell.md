# Veto.Layouts.Shell

The app shell to compose your own layout from: `VetoLayout`, `VetoAppBar`, `VetoDrawer` (persistent, temporary, mini or responsive), `VetoMainContent` and `VetoFooter`.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/layouts/shell>

## Install

```powershell
dotnet add package Veto.Layouts.Shell
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Layouts.Shell
@using Veto.Components.Navigation
@using Veto.Components.Layout
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
@inherits LayoutComponentBase

<VetoLayout>
    <VetoAppBar>
        My app
        <VetoSpacer />
    </VetoAppBar>

    <VetoDrawer @bind-Open="_open">
        <VetoNavMenu Items="Nav" />
    </VetoDrawer>

    <VetoMainContent>
        @Body
    </VetoMainContent>
</VetoLayout>

@code {
    private bool _open = true;

    private static readonly IReadOnlyList<VetoNavEntry> Nav =
    [
        new() { Label = "Home", Href = "/" }
    ];
}
```

A drawer can sit on either side: `Anchor="VetoAnchor.Right"` moves it and the content keeps the
rest of the width.

The layout fills the viewport by default, so only the content region scrolls. With
`FillViewport="false"` the whole page scrolls instead, and `Sticky` keeps the app bar at the top:

```razor
<VetoLayout FillViewport="false">
    <VetoAppBar Sticky="true">My app</VetoAppBar>
    <VetoMainContent>@Body</VetoMainContent>
</VetoLayout>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/layouts/shell`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoAppBar

The bar across the top of a `VetoLayout`. Put the app's name, a drawer toggle and any global actions in it; a `VetoSpacer` pushes the trailing items to the far end.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The bar's content, laid out in a row. |
| `Height` | `string` | `"3.5rem"` | The bar's height, as a CSS length. The content region offsets itself by it. |
| `Dense` | `bool` |  | Reduces the height and padding for dense interfaces. |
| `Bordered` | `bool` | `true` | Whether the bar draws a bottom border. True by default. |
| `Elevated` | `bool` |  | Casts a shadow instead of drawing a border. |
| `Translucent` | `bool` |  | Lets content scroll underneath a translucent, blurred bar. Falls back to a solid background where `backdrop-filter` is unsupported. |
| `Sticky` | `bool` |  | Keeps the bar at the top of the viewport while the page scrolls. Only matters with `FillViewport="false"` on the layout - in the default fill mode the page itself never scrolls, so the bar already stays put. |

### VetoDrawer

The side panel of a `VetoLayout` - usually a `VetoNavMenu`. Every behaviour ships and is selected with `Variant`: persistent, temporary, a mini icon rail, or responsive, which switches between them by viewport width.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The drawer's content. |
| `Open` | `bool` | `true` | Whether the drawer is open. Supports `@bind-Open`. |
| `OpenChanged` | `EventCallback<bool>` |  | Raised when the drawer opens or closes. |
| `Variant` | `VetoDrawerVariant` | `VetoDrawerVariant.Responsive` | How the drawer behaves. Responsive by default. |
| `Anchor` | `VetoAnchor` | `VetoAnchor.Left` | Which edge the drawer is attached to. |
| `Width` | `string` | `"16rem"` | The drawer's width when fully open, as a CSS length. |
| `MiniWidth` | `string` | `"4rem"` | The drawer's width when collapsed to an icon rail, as a CSS length. |
| `Breakpoint` | `VetoBreakpoint` | `VetoBreakpoint.Medium` | For `Responsive`: the width below which the drawer stops pushing content aside and becomes a temporary overlay. `ExtraSmall` keeps it docked at every width. |
| `MiniBreakpoint` | `VetoBreakpoint?` |  | For `Responsive`: when set, the drawer collapses to an icon rail between this breakpoint and `Breakpoint`, giving the full three steps of full width, rail, then overlay. |
| `ClipMode` | `VetoClipMode` | `VetoClipMode.Clipped` | Whether the drawer starts below the app bar or runs the full height. |
| `ExpandOnHover` | `bool` | `true` | Expands a mini drawer while the pointer is over it. |
| `Bordered` | `bool` | `true` | Whether the drawer draws a border along its inner edge. True by default. |
| `Label` | `string` | `"Navigation"` | The drawer's accessible name, for when it is a landmark users navigate to. |
| `CloseOnNarrowStart` | `bool` | `true` | For `Responsive`: whether a drawer that starts open should close itself on first render when the viewport is below `Breakpoint`. True by default - otherwise a drawer defaulting to open covers the entire screen on a phone as soon as the page loads. |
| `CloseOnNavigate` | `bool` | `true` | Whether the drawer closes itself after navigation while it is overlaying the content: a temporary drawer always, a responsive one below `Breakpoint`. A docked drawer stays as it is. True by default - a tapped link should not leave the page covered. |

### VetoFooter

The bar across the bottom of a `VetoLayout`.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The footer's content. |
| `Sticky` | `bool` |  | Keeps the footer visible at the bottom of the viewport as content scrolls. |
| `Bordered` | `bool` | `true` | Whether the footer draws a top border. True by default. |

### VetoLayout

The root of an app's page frame. Place `VetoAppBar`, `VetoDrawer`, `VetoMainContent` and `VetoFooter` inside it, in any order - the frame positions them, so the markup reads top to bottom rather than being nested to match the visual result.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The shell pieces and page content. |
| `FillViewport` | `bool` | `true` | Makes the layout fill the viewport exactly, with the content region scrolling instead of the page. True by default, which is what keeps the app bar and drawer from scrolling away. |
| `State` | `VetoLayoutState` | `new()` | The shared state this layout cascades. Exposed so an app can drive the drawer from outside the markup - a page can call `State.ToggleDrawer()` directly. |

### VetoMainContent

The content region of a `VetoLayout`. Offsets itself from the app bar and the drawer, and owns its own scrolling so the frame around it stays put.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The page content. |
| `Scrollable` | `bool` | `true` | Whether this region scrolls rather than the page. True by default, which is what keeps the app bar and drawer fixed while content moves. |
