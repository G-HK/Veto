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