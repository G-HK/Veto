# Veto.Layout.Grid

A responsive CSS grid with per-breakpoint column counts, plus `VetoGridItem` for spans.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/grid>

## Install

```powershell
dotnet add package Veto.Layout.Grid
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
<VetoGrid Columns="1" ColumnsSmall="2" ColumnsLarge="4" Gap="VetoSpacing.Medium">
    <VetoCard>1</VetoCard>
    <VetoCard>2</VetoCard>
    <VetoCard>3</VetoCard>
    <VetoCard>4</VetoCard>
</VetoGrid>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/grid`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoGrid

A responsive CSS grid. Set a column count per breakpoint and the grid picks the right one at each width; children are plain markup or `VetoGridItem` when one needs to span more than a single column.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The cells. |
| `Columns` | `int` | `1` | Columns at every width, unless a larger breakpoint overrides it. |
| `ColumnsSmall` | `int?` |  | Columns from 640px up. |
| `ColumnsMedium` | `int?` |  | Columns from 960px up. |
| `ColumnsLarge` | `int?` |  | Columns from 1280px up. |
| `Gap` | `VetoSpacing` | `VetoSpacing.Large` | The space between cells, both directions. |
| `Align` | `VetoAlign` | `VetoAlign.Stretch` | Alignment of cell content within its row. |
| `MinItemWidth` | `string?` |  | Lays out as many columns as fit, none narrower than this CSS length (`16rem`, `240px`) - responsive without breakpoints. Overrides `Columns` and its per-breakpoint variants when set. |

### VetoGridItem

A cell in a `VetoGrid` that spans more than one column. Only needed for cells that are wider than one column - ordinary children can be placed in the grid directly.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The cell's content. |
| `Span` | `int` | `1` | Columns to span at every width, unless a larger breakpoint overrides it. |
| `SpanSmall` | `int?` |  | Columns to span from 640px up. |
| `SpanMedium` | `int?` |  | Columns to span from 960px up. |
| `SpanLarge` | `int?` |  | Columns to span from 1280px up. |
