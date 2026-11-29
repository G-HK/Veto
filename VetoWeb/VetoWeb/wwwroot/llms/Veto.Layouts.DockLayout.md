# Veto.Layouts.DockLayout

A ready-made desktop-style page: a wallpaper, your content and a dock.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/layouts/dock>

## Install

```powershell
dotnet add package Veto.Layouts.DockLayout
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Layouts.DockLayout
@using Veto.Layouts.Dock
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoDockLayout DockLabel="Apps">
    <Items>
        <VetoDockItem Icon="@VetoIcons.Home" Label="Home" Href="/" />
        <VetoDockItem Icon="@VetoIcons.Settings" Label="Settings" Href="/settings" />
    </Items>
    <ChildContent>
        Page content.
    </ChildContent>
</VetoDockLayout>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/layouts`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoDockLayout

A full-bleed page frame with a floating dock over it - a desktop, rather than a document. Content fills the viewport and the dock sits on top of it.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The page content, filling the surface beneath the dock. |
| `Items` | `RenderFragment?` |  | The dock's items - a sequence of `VetoDockItem`. |
| `Wallpaper` | `RenderFragment?` |  | Content painted behind the surface: an image, a gradient, a canvas. |
| `Position` | `VetoAnchor` | `VetoAnchor.Bottom` | Which edge the dock is attached to. |
| `Appearance` | `VetoDockAppearance` | `VetoDockAppearance.Magnified` | Whether dock items magnify under the pointer or stay a fixed size. |
| `AutoHide` | `bool` |  | Slides the dock off the edge until the pointer approaches. |
| `Magnification` | `double` | `1.75` | How much the item under the pointer grows. |
| `ItemSize` | `string` | `"3rem"` | The resting size of a dock item. |
| `DockLabel` | `string` | `"Dock"` | The dock's accessible name. |
| `Scrollable` | `bool` | `true` | Whether the content surface scrolls on its own. True by default, which is what keeps the dock in place while content moves beneath it. |
