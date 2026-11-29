# Veto.Layouts.Dashboard

A responsive dashboard grid, `VetoDashboard`, and titled tiles, `VetoDashboardTile`, that span columns and rows.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/layouts/dashboard>

## Install

```powershell
dotnet add package Veto.Layouts.Dashboard
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Layouts.Dashboard
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoDashboard Columns="1" ColumnsMedium="2" ColumnsLarge="4">
    <VetoDashboardTile Title="Revenue" Icon="@VetoIcons.TrendUp" ColumnSpanLarge="2">
        …
    </VetoDashboardTile>
    <VetoDashboardTile Title="Uptime">…</VetoDashboardTile>
</VetoDashboard>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/layouts`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoDashboard

A responsive grid of `VetoDashboardTile` panels. Tiles reflow by breakpoint, so a wall of widgets on a desktop becomes a single readable column on a phone.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The tiles. |
| `Columns` | `int` | `1` | Columns at every width, unless a larger breakpoint overrides it. |
| `ColumnsMedium` | `int?` | `2` | Columns from 960px up. |
| `ColumnsLarge` | `int?` | `4` | Columns from 1280px up. |
| `Gap` | `VetoSpacing` | `VetoSpacing.Large` | The space between tiles. |
| `RowHeight` | `string` | `"11rem"` | The height of one grid row, as a CSS length. Tiles span whole rows. |

### VetoDashboardTile

One panel in a `VetoDashboard`, spanning a number of columns and rows.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The tile's content. |
| `Actions` | `RenderFragment?` |  | Controls shown in the tile's header - a menu, a filter, a refresh button. |
| `Title` | `string?` |  | The tile's heading, which is also its accessible name. |
| `Icon` | `string?` |  | An icon beside the heading. |
| `ColumnSpan` | `int` | `1` | Columns the tile spans at every width, unless a larger breakpoint overrides it. |
| `ColumnSpanMedium` | `int?` |  | Columns the tile spans from 960px up. |
| `ColumnSpanLarge` | `int?` |  | Columns the tile spans from 1280px up. |
| `RowSpan` | `int` | `1` | Rows the tile spans, for a panel that needs to be taller than its neighbours. |
