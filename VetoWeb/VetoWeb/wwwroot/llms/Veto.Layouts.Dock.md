# Veto.Layouts.Dock

A dock of app icons that magnify under the pointer. It can sit on any edge and auto-hide.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/layouts/dock>

## Install

```powershell
dotnet add package Veto.Layouts.Dock
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Layouts.Dock
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
@* TooltipZIndex lifts a hovered item and its label above its magnified neighbours. *@
<VetoDock Label="Apps" TooltipZIndex="1000">
    <VetoDockItem Icon="@VetoIcons.Home" Label="Home" Href="/" />
    <VetoDockItem Icon="@VetoIcons.Search" Label="Search" Href="/search" />
    <VetoDockItem Icon="@VetoIcons.Settings" Label="Settings" Badge="2" Href="/settings" />
</VetoDock>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/layouts`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoDock

A floating navigation bar that sits over the content, in the manner of a desktop dock or taskbar. Attaches to any edge, in either of two appearances.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The dock's items. |
| `Position` | `VetoAnchor` | `VetoAnchor.Bottom` | Which edge the dock is attached to. |
| `Appearance` | `VetoDockAppearance` | `VetoDockAppearance.Magnified` | Whether items magnify under the pointer or stay a fixed size. |
| `Magnification` | `double` | `1.75` | How much the item under the pointer grows, as a multiplier. Only applies to `Magnified`. |
| `Range` | `double` | `110` | How far the magnification reaches, in pixels. Wider values spread the swell across more neighbours; narrower ones make it hug the pointer. |
| `AutoHide` | `bool` |  | Slides the dock off the edge until the pointer approaches it. The reveal strip stays behind, so it can always be brought back. |
| `Offset` | `string` | `"1rem"` | Distance from the edge of the screen, as a CSS length. |
| `ItemSize` | `string` | `"3rem"` | The resting size of an item, as a CSS length. |
| `Label` | `string` | `"Dock"` | The dock's accessible name. |
| `TooltipZIndex` | `int?` |  | How high a hovered item and its label layer within the dock. Null uses the library's `--veto-z-tooltip` token. The hovered item is lifted to it, so a magnified neighbour can never paint over its label. Where the dock as a whole sits among the page's other layers is `RootZIndex`. |

### VetoDockItem

One item in a `VetoDock`. Renders an anchor when `Href` is set and a button otherwise, so navigation stays navigation.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Icon` | `string?` |  | The item's icon, normally a constant from `VetoIcons`. |
| `ChildContent` | `RenderFragment?` |  | Custom content in place of `Icon` - an image, an avatar, a logo. |
| `Label` | `string?` |  | The item's name. Shown as a label on hover and used as the accessible name - an icon on its own is announced as nothing, so this is not optional in practice. |
| `Badge` | `string?` |  | Short text on a badge - an unread count, a status. |
| `Href` | `string?` |  | Where the item navigates. Renders an anchor rather than a button. |
| `Target` | `string?` |  | The link target, when `Href` is set. |
| `IsActive` | `bool` |  | Marks the item as the current one. |
| `ShowIndicator` | `bool` |  | Shows the running dot beneath the item, as a taskbar does for an open app. |
| `Disabled` | `bool` |  | Disables the item. Ignored when `Href` is set. |
| `OnClick` | `EventCallback<MouseEventArgs>` |  | Raised when the item is activated. |
