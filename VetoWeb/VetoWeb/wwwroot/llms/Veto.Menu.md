# Veto.Menu

A dropdown menu: `VetoMenu`, `VetoMenuItem` (icon, shortcut, destructive styling), `VetoMenuLabel` and `VetoMenuDivider` - plus `VetoContextMenu` for right-click menus and `VetoAppBarMenu` for a desktop File/Edit/View menu bar.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/menu>

## Install

```powershell
dotnet add package Veto.Menu
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Menu
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoMenu Label="Actions" Icon="@VetoIcons.Bolt">
    <VetoMenuItem Icon="@VetoIcons.Edit" Text="Rename" Shortcut="F2" OnClick="Rename" />
    <VetoMenuItem Icon="@VetoIcons.Copy" Text="Duplicate" Shortcut="Ctrl+D" OnClick="Duplicate" />
    <VetoMenuDivider />
    <VetoMenuItem Icon="@VetoIcons.Trash" Text="Delete" Destructive="true" OnClick="Delete" />
</VetoMenu>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/menu`. Source and issues: https://github.com/G-HK/Veto

## Right-click menus

`VetoContextMenu` opens at the pointer instead of under a trigger. Call `Open(args)` from any element's `contextmenu` event; `VetoButton` wires one up for you through its `ContextMenu` parameter.

```razor
<div @oncontextmenu="args => _menu.Open(args)" @oncontextmenu:preventDefault>Right-click me</div>

<VetoContextMenu @ref="_menu" Label="Row actions">
    <VetoMenuItem Text="Rename" OnClick="Rename" />
</VetoContextMenu>
```
## Menu bars

`VetoAppBarMenu` turns a row of ordinary `VetoMenu`s into a desktop menu bar: one menu open at a
time, Left and Right between titles (carrying an open menu along), and - while a menu is open - the
pointer sliding from title to title. Inside a bar each menu draws as a flat text title.

```razor
<VetoAppBarMenu Label="Main menu">
    <VetoMenu Label="File" Size="VetoSize.Small">
        <VetoMenuItem Text="Save" Shortcut="Ctrl+S" OnClick="Save" />
    </VetoMenu>
    <VetoMenu Label="Edit" Size="VetoSize.Small">
        <VetoMenuItem Text="Undo" Shortcut="Ctrl+Z" OnClick="Undo" />
    </VetoMenu>
    <VetoAppBarMenuSpacer />  @* everything after it sits at the far end *@
    <VetoMenu Label="Help" Size="VetoSize.Small" Placement="VetoMenuPlacement.BottomEnd">…</VetoMenu>
</VetoAppBarMenu>
```

- `Variant`: `Text` (default) has no border and no background, so the bar blends into whatever
  holds it; `Outlined`, `Filled` and `Elevated` give it a border, a background or a shadow.
- `Align`: `Start` (default), `Center`, `End`, or `Stretch` to share the width between titles.
- `TitleBackground="false"`: no shade behind a hovered or open title, only its colour changes.
- `VetoAppBarMenuSpacer`: splits the bar into a start group and an end group. Render it
  conditionally for one group or two.

Live demo: `/docs/components/app-bar-menu`.

## API reference

### VetoAppBarMenu

A horizontal menu bar - the desktop File / Edit / View row. Its children are ordinary `VetoMenu`s, which inside a bar draw as flat text buttons and behave as one bar.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The `VetoMenu`s, left to right. |
| `Label` | `string?` |  | The bar's accessible name, for a page with more than one menu bar. |
| `HoverSwitch` | `bool` | `true` | While one menu is open, moving the pointer onto another menu's title opens that one. Off leaves every menu to its own click. |
| `Variant` | `VetoVariant` | `VetoVariant.Text` | The bar's own surface. `Text` - the default - has no border and no background, so the bar blends into whatever it sits in, an app bar say. `Outlined` draws a border, `Filled` a raised background and `Elevated` a shadow. Any other variant draws as Text. |
| `Align` | `VetoAlign` | `VetoAlign.Start` | Where the titles sit: `Start` (the default), `Center` or `End`, or `Stretch` to share the width between them. Anything but Start makes the bar take the full width it is given, so there is room to move into. |
| `TitleBackground` | `bool` | `true` | Shades a title under the pointer, and the open one. Off leaves the titles as plain text that only change colour, for a bar that should stay out of the way. |

### VetoContextMenu

A menu opened at the pointer, for a right-click. It has no trigger of its own: the element it belongs to calls `Open` from its `contextmenu` event.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The menu's items. |
| `Label` | `string?` |  | The menu's accessible name. |

### VetoMenu

A button that drops a list of actions below it - the overflow menu on a toolbar, the export choices on a chart, the account menu in an app bar.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The items, dividers and labels in the menu. |
| `TriggerContent` | `RenderFragment?` |  | Replaces the contents of the trigger button. The button itself - and with it `aria-haspopup`, `aria-expanded` and the keyboard handling - stays the component's, so a custom trigger cannot accidentally drop the menu's semantics. |
| `Label` | `string?` |  | The trigger's text. Also the accessible name when `Appearance` hides it. |
| `Icon` | `string?` |  | The trigger's icon, normally a constant from `VetoIcons`. |
| `Tooltip` | `string?` |  | The trigger's tooltip. Falls back to `Label`, which is what an icon-only trigger needs and what an icon-only trigger would otherwise be missing. |
| `Open` | `bool` |  | Whether the menu is open. Supports `@bind-Open`. |
| `OpenChanged` | `EventCallback<bool>` |  | Raised when the menu opens or closes. |
| `OpenOn` | `VetoMenuTrigger` | `VetoMenuTrigger.Click` | What opens the menu. A click by default. |
| `Placement` | `VetoMenuPlacement` | `VetoMenuPlacement.BottomStart` | Which corner of the trigger the panel hangs from. |
| `Appearance` | `VetoMenuAppearance` | `VetoMenuAppearance.IconAndText` | How much of each item is drawn: the icon and its text, the icon alone, or the text alone. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The trigger's size. The panel's text scales with it. |
| `Variant` | `VetoVariant` | `VetoVariant.Outlined` | The trigger's visual treatment. |
| `Color` | `VetoColor` | `VetoColor.Neutral` | The trigger's colour role. |
| `Round` | `bool` |  | Draws the trigger as a circle. For an icon-only overflow button. |
| `Chevron` | `bool?` |  | Whether the trigger shows a chevron. On by default for a trigger with text, off for an icon-only one, where a second glyph beside the first only adds noise. |
| `Dense` | `bool` |  | Packs the items tightly, for a long menu or a dense toolbar. |
| `CloseOnSelect` | `bool` | `true` | Closes the menu when an item is chosen. True by default. |
| `MinWidth` | `string` | `"11rem"` | The panel's minimum width as a CSS length. Keeps a short menu from looking pinched. |
| `Offset` | `string` | `"0.375rem"` | The gap between the trigger and the panel, as a CSS length. |
| `HoverOpenDelay` | `int` | `120` | How long the pointer must rest on a hover trigger before the menu opens, in milliseconds. Stops a menu flashing open as the pointer crosses the toolbar on its way somewhere else. |
| `HoverCloseDelay` | `int` | `280` | How long a hover menu stays open after the pointer leaves, in milliseconds. Long enough to forgive a pointer that clips the corner on its way to an item. |
| `Disabled` | `bool` |  | Disables the trigger. An open menu closes. |
| `OnClosed` | `EventCallback` |  | Raised when the menu closes, whatever closed it. |

### VetoMenuItem

One action in a `VetoMenu`. Renders as an anchor when `Href` is set, so a menu of links stays real navigation - middle-click and "open in new tab" included.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Text` | `string?` |  | The item's text. Also its accessible name when the appearance hides it. |
| `ChildContent` | `RenderFragment?` |  | The item's content, for when `Text` is not enough. |
| `Icon` | `string?` |  | The item's icon, normally a constant from `VetoIcons`. |
| `IconContent` | `RenderFragment?` |  | Markup to render instead of `Icon` - an avatar, a colour swatch. |
| `Label` | `string?` |  | The accessible name, when neither `Text` nor the content supplies a usable one. Needed for an icon-only item built from `ChildContent`. |
| `Shortcut` | `string?` |  | A keyboard hint shown at the end of the item, e.g. `Ctrl+S`. Decoration only: the item does not bind the shortcut, the app does. |
| `Tooltip` | `string?` |  | The item's tooltip. Falls back to `Text` or `Label`, which is what tells a reader what an icon-only item does. |
| `Checked` | `bool?` |  | Makes the item a checkable one, reported through `aria-checked` and drawn with a tick. Leave null for an ordinary action. |
| `Selected` | `bool` |  | Marks the item as the current choice - the selected sort order, the active theme. Unlike `Checked` this is a highlight, not a checkbox. |
| `Destructive` | `bool` |  | Draws the item in the danger colour. For delete, discard, revoke. |
| `Disabled` | `bool` |  | Disables the item. It stays visible and is skipped by the arrow keys. |
| `Href` | `string?` |  | Navigates here instead of raising `OnClick`, rendering an anchor. |
| `Target` | `string?` |  | The link target, when `Href` is set. |
| `Rel` | `string?` |  | The link's `rel`, when `Href` is set. |
| `OnClick` | `EventCallback<MouseEventArgs>` |  | Raised when the item is chosen. |
| `KeepOpen` | `bool` |  | Keeps the menu open after this item is chosen, whatever the menu's own setting says - for an item that toggles something the reader will want to toggle again. |

### VetoMenuLabel

A heading over a group of items in a `VetoMenu` - "Export as", "Sort by".

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Text` | `string?` |  | The heading's text. |
| `ChildContent` | `RenderFragment?` |  | The heading's content, for when `Text` is not enough. |
