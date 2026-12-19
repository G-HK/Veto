# Veto.Table

A templated table: you supply the header, a row template and an optional footer.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/table>


## Install

```powershell
dotnet add package Veto.Table
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Table
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoTable TItem="Person" Items="People" Caption="Team" EmptyText="Nobody here yet."
       OnRowClick="Open" StickyHeader="true" RootMaxHeight="20rem">
    <HeaderTemplate>
        <th>Name</th>
        <th>Role</th>
    </HeaderTemplate>
    <RowTemplate>
        <td>@context.Name</td>
        <td>@context.Role</td>
    </RowTemplate>
</VetoTable>
```

### Paging

`Paging="VetoTablePaging.Pages"` shows `PageSize` rows with Previous and Next; bind `PageIndex`
to follow or set the page. `Paging="VetoTablePaging.Scroll"` is an infinite feed: the next
`PageSize` rows load as the end of the table comes into view, and a Load more button does the
same from the keyboard.

Either works with `Items`, or with `AsyncItems` - an `IAsyncEnumerable<TItem>` read only as far
as the page or scroll position needs:

```razor
<VetoTable TItem="Car" AsyncItems="_cars" Paging="VetoTablePaging.Pages" PageSize="20">
    ...
</VetoTable>

@code {
    // Keep it in a field: the same stream between renders. Assign a new one to start over.
    private IAsyncEnumerable<Car> _cars = Api.StreamCarsAsync();
}
```

With a stream, the pager shows "Page 3" until the stream ends, then "Page 6 of 6". A stream that
throws shows `ErrorText` and stops there. A new page, or a new stream, starts at its first row.

The pager offers first, previous, the page numbers around the current one, next and last, a box
to go straight to a page, and a rows-per-page picker - 5, 10, 25, 50 or 100, or your own list:
`PageSizeOptions="[20, 40, 80]"` (null hides it). Bind `PageSize` to follow the picker.

### Sorting

Write a `VetoTableSortHeader` in place of a plain `<th>` for each column that sorts. Clicking cycles
ascending, descending, then back to the source's order, and the cell carries `aria-sort`:

```razor
<HeaderTemplate>
    <VetoTableSortHeader Title="Car" By="c => c.Name" />
    <VetoTableSortHeader Title="Price" By="c => c.Price" />
    <th>Notes</th>
</HeaderTemplate>
```

With `Items` the table sorts by `By` itself. With `AsyncItems` or `ItemsProvider` the table cannot
reorder rows it does not hold, so bind `Sort` and let the source sort: a provider reads it (the
table asks again when a header is clicked), and a stream is replaced with one in the new order.

### Virtualized rows

For data too large to hold, `ItemsProvider` fetches only the rows in view - Blazor's own
`Virtualize` contract, a start and a count in, those rows and the total out:

```razor
<VetoTable @ref="_table" TItem="Car" ItemsProvider="LoadCarsAsync" RootMaxHeight="20rem" ItemKey="c => c.ID">
    ...
</VetoTable>

@code {
    private async ValueTask<ItemsProviderResult<Car>> LoadCarsAsync ( ItemsProviderRequest request )
    {
        var page = await Api.GetCarsAsync(request.StartIndex, request.Count, request.CancellationToken);
        return new ItemsProviderResult<Car>(page.Items, page.TotalCount);
    }
}
```

`Paging="VetoTablePaging.Virtualize"` does the same over `Items` already in memory. Set `RowHeight`
to the real row height so the scrollbar is right, and call `RefreshAsync()` after the data behind
the provider changes. Virtualized rows are not striped: rows come and go as you scroll, and
alternate shading would flicker.

### Selection

`Selection="VetoTableSelection.Multiple"` adds a checkbox per row and a select-all for the rows in
view; `Single` adds a radio per row. Bind `SelectedItems`. With `ItemKey` set, the selection is
matched by key, so it survives paging, sorting and a reloaded source.

```razor
<VetoTable TItem="Car" Items="_cars" ItemKey="c => c.ID" Paging="VetoTablePaging.Pages"
       Selection="VetoTableSelection.Multiple" @bind-SelectedItems="_selected">
    <HeaderTemplate><th>Car</th><th>Price</th></HeaderTemplate>
    <RowTemplate><td>@context.Name</td><td>@context.Price</td></RowTemplate>
</VetoTable>

@code {
    private IReadOnlyCollection<Car> _selected = [];
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/table`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoTable<TItem>

A templated table over a list of items: you supply the header cells, a row template and an optional footer, and the table draws the rows, an empty state, stripes, hover, a sticky header, and paging - Previous and Next, an infinite scroll, or virtualized rows.

Inherits `VetoDataComponentBase<TItem>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `HeaderTemplate` | `RenderFragment?` |  | Content for the table's header row - usually a `<th>` per column. |
| `RowTemplate` | `RenderFragment<TItem>` | `default!` | **Required.** Content for each row, given the item it represents - a `<td>` per column. |
| `FooterTemplate` | `RenderFragment?` |  | Content for the table's footer row. No footer is rendered without it. |
| `EmptyContent` | `RenderFragment?` |  | What the body shows when there are no items, when it needs markup. |
| `EmptyText` | `string` | `"No data to show."` | What the body shows when there are no items. Ignored when `EmptyContent` is set. |
| `Caption` | `string?` |  | A caption naming the table, for sighted readers and assistive technology alike. |
| `Striped` | `bool` | `true` | Shades every other row. |
| `Bordered` | `bool` | `true` | Draws a border around every cell. Off leaves only the lines between rows. |
| `Hover` | `bool` | `true` | Highlights the row under the pointer. |
| `Dense` | `bool` |  | Tighter cell padding, for data-heavy tables. |
| `StickyHeader` | `bool` |  | Keeps the header in view while the rows scroll. Give the table a height to scroll within, with `RootMaxHeight`. |
| `OnRowClick` | `EventCallback<TItem>` |  | Raised when a row is clicked, or activated with Enter or Space. Setting it makes each row focusable. |
| `RowClass` | `Func<TItem, string?>?` |  | Extra classes for a row, worked out from its item - to flag an overdue invoice, say. |
| `Selection` | `VetoTableSelection` | `VetoTableSelection.None` | Adds a selection column: a radio per row for `Single`, a checkbox per row and a select-all in the header for `Multiple`. Bind `SelectedItems` to read or set what is selected. |
| `SelectedItems` | `IReadOnlyCollection<TItem>?` |  | The selected items; bind it with `@bind-SelectedItems`. Items are matched by `ItemKey` when it is set, so a selection survives paging, sorting and a reloaded source whose items are new objects. Without ItemKey they are matched by equality. |
| `SelectedItemsChanged` | `EventCallback<IReadOnlyCollection<TItem>>` |  | Raised with the new selection whenever a row's box, or the header's, is changed. |
| `SelectRowText` | `string` | `"Select row"` | The accessible name of each row's selection box. |
| `SelectAllText` | `string` | `"Select all rows in view"` | The accessible name of the header's select-all box. |
| `Paging` | `VetoTablePaging` | `VetoTablePaging.None` | How the rows are split up: all at once, in pages, or as an infinite scroll. |
| `PageSize` | `int` | `25` | Rows per page, or per batch when scrolling. At least 1. |
| `PageIndex` | `int` |  | The page shown, counting from 0, with `Pages`. Bind it to follow or set the page. |
| `PageIndexChanged` | `EventCallback<int>` |  | Raised when Previous or Next moves to another page, or a new stream starts over at 0. |
| `PageSizeOptions` | `IReadOnlyList<int>?` | `[5, 10, 25, 50, 100]` | The page sizes offered in the pager's rows-per-page picker - 5, 10, 25, 50 and 100 unless you set your own, `PageSizeOptions="[20, 40, 80]"`. Null or empty hides the picker. The current `PageSize` is always offered, in the list or not. |
| `PageSizeChanged` | `EventCallback<int>` |  | Raised when the rows-per-page picker changes the page size. Bind PageSize to follow it. |
| `RangeText` | `Func<int, int, int?, string>?` |  | The range line in the pager, from the first and last row shown (counting from 1) and the total - null while a stream has not ended. Defaults to "11–20 of 1,000". |
| `PageStatus` | `Func<int, int?, string>?` |  | The pager's status line, from the page number (counting from 1) and the page count - null while a stream has not ended and the count is not known yet. |
| `PagerLabel` | `string` | `"Table pages"` | The accessible name of the pager. |
| `FirstText` | `string` | `"First page"` | The First page button's accessible name and tooltip. |
| `PreviousText` | `string` | `"Previous page"` | The Previous button's accessible name and tooltip. |
| `NextText` | `string` | `"Next page"` | The Next button's accessible name and tooltip. |
| `LastText` | `string` | `"Last page"` | The Last page button's accessible name and tooltip. |
| `PageText` | `string` | `"Page"` | The word before a page number, for the numbered buttons' accessible names: "Page 4". |
| `RowsPerPageText` | `string` | `"Rows per page"` | The rows-per-page picker's label. |
| `GoToPageText` | `string` | `"Go to page"` | The go-to-page box's label. |
| `LoadMoreText` | `string` | `"Load more"` | The Load more button's text, with `Scroll`. |
| `LoadingText` | `string` | `"Loading…"` | Shown while rows are being read from `AsyncItems`. |
| `ErrorText` | `string` | `"The rows could not be loaded."` | Shown when `AsyncItems` throws. The stream stops there. |
| `RowHeight` | `float` | `37f` | The height of one row in pixels, when virtualized. Virtualize uses it to size the space for the rows not rendered, so match it to the real row height - 37 for the default padding, about 29 with `Dense`. |
| `OverscanCount` | `int` | `5` | How many rows beyond the visible ones to render when virtualized, so a quick scroll does not show gaps. |
| `Sort` | `VetoTableSort?` |  | The column the rows are sorted by and which way, or null for the source's own order. Bind it to follow or set the sort - and, with AsyncItems or ItemsProvider, to sort the source. |
| `SortChanged` | `EventCallback<VetoTableSort?>` |  | Raised when a sortable header is clicked. |

### VetoTableSortHeader<TItem>

A sortable header cell for `VetoTable<TItem>`, written in its HeaderTemplate in place of a plain `<th>`. Clicking cycles ascending, descending, then back to the table's own order.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Title` | `string` | `default!` | **Required.** The column's name, shown in the cell unless ChildContent replaces it, and its key by default. |
| `By` | `Func<TItem, object?>?` |  | The value to sort by - `c => c.Price`. Needed when the table sorts Items itself; the values should be comparable (numbers, strings, dates). |
| `SortKey` | `string?` |  | The key reported in the table's `Sort`. Defaults to `Title`. |
| `ChildContent` | `RenderFragment?` |  | The cell's content, when it needs more than `Title`. |
