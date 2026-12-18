# Veto.Gantt

An interactive Gantt chart that opens on today's work, to the minute: nested tasks, or many jobs on one line grouped by server with overlaps stacked, drag to reschedule, zoom from hours to months, short ranges that fill the width, filters of your own, selection, export, and tooltips you can reword or replace with your own card.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/gantt>


## Install

```powershell
dotnet add package Veto.Gantt
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Gantt
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
@* Opens on today by default: only today's work, stretched across the full width.
   View="VetoGanttView.Schedule" opens the whole plan; a short Start/End range also fills
   the width (FitToWidth="false" turns that off). *@
<VetoGantt Items="Tasks"
           View="VetoGanttView.Schedule"
           @bind-Scale="_scale"
           @bind-SelectedId="_selectedId"
           Height="26rem">
    @* Optional: your own hover card. TooltipText="..." rewrites the plain tooltip instead,
       and ShowTooltips="false" turns tooltips off. *@
    <TooltipTemplate Context="task">
        <strong>@task.Name</strong>
        <div>@task.DurationDays days · @task.Category</div>
    </TooltipTemplate>
</VetoGantt>

@* Drive it from code through an @ref: SelectAsync, Expand/Collapse(All), SetScaleAsync,
   ScrollToTodayAsync, ScrollToDateAsync, ExportAsync, ShowTooltip/HideTooltip, ResetAsync. *@
<button @onclick="() => _chart.CollapseAll()">Collapse all</button>
<VetoGantt @ref="_chart" Items="Tasks" />

@* Many jobs on one line: a parent's sub-items side by side on its own row. The fold arrow
   still opens them into rows; Collapsible="false" keeps them on one line. *@
<VetoGantt Items="Pipelines" SubItemLayout="VetoGanttSubItemLayout.Inline" />

@* Timed jobs: StartTime/EndTime on an item place it to the minute, and the today view is
   drawn in hours. StartTime/EndTime on the chart trim the day to a window. *@
<VetoGantt Items="Jobs" StartTime="new TimeOnly(14, 0)" EndTime="new TimeOnly(20, 0)" />

@* An operations schedule: runs from exact timestamps, one line per server, overlapping
   runs stacked into lanes. TodayScale="VetoGanttScale.QuarterHour" for 15-minute columns.
   Today's date sits on its own line (DateLineFormat, ShowDateLine), the now marker carries
   the time (NowLabelFormat, ShowNowLabel) and follows the clock, and the timeline scrolls
   itself to it. Rows can differ in height (RowHeight on an item, GroupRowHeight), and the
   hover card layers at TooltipZIndex - it is placed against the window, so the chart's
   scrolling never cuts it off. *@
<VetoGantt Items="Runs"
           GroupBy="run => run.Category"
           SubItemLayout="VetoGanttSubItemLayout.Inline"
           GroupRowHeight="44"
           DateLineFormat="ddd d MMM" />

@* Dark and light: the chart follows the page's theme (Veto.Theming), so a VetoThemeToggle
   anywhere switches it - the Toolbar slot puts one in the chart itself. ColorScheme pins one
   chart to a palette; a VetoTheme with Light and Dark palettes recolours it in both modes.
   NowLabelAppearance="Text" shows the needle's time without the tab. *@
<VetoGantt Items="Tasks" ColorScheme="VetoColorScheme.Dark" NowLabelAppearance="VetoGanttNowLabelAppearance.Text">
    <Toolbar>
        <VetoThemeToggle />
    </Toolbar>
</VetoGantt>

@* Filters of your own, bound both ways, with one event for any change. Scales and
   ExportFormats choose which zoom levels and export formats are offered. *@
<VetoGantt Items="Tasks"
           Filters="LateFilter"
           @bind-HiddenCategories="_hidden"
           OnFilterChanged="state => _rows = state.VisibleItems.Count"
           Scales="[VetoGanttScale.Day]"
           ExportFormats="[VetoGanttExportFormat.Csv]" />

@code {
    private VetoGantt _chart = default!;
    private IReadOnlyCollection<string> _hidden = [];
    private int _rows;

    // Pipelines and Jobs are lists like Tasks below: jobs under a parent, and items with times.

    // Runs come straight from timestamps - DateTime or DateTimeOffset - with the server in Category.
    private IReadOnlyList<VetoGanttItem> Runs => apiRuns
        .Select(run => new VetoGanttItem(run.Id, run.Name, run.StartedAt, run.FinishedAt) { Category = run.Server })
        .ToList();

    private static readonly VetoGanttFilter[] LateFilter =
    [
        new("late", "Late", item => item.EndsAt < DateTime.Now && item.Progress < 1)
    ];

    private static readonly IReadOnlyList<VetoGanttItem> Tasks =
    [
        new() { Id = "platform", Name = "Platform",
                Start = new(2026, 3, 2), End = new(2026, 4, 10),
                Category = "Engineering", Progress = 0.55 },
        new() { Id = "design", Name = "Design system", ParentId = "platform",
                Start = new(2026, 3, 2), End = new(2026, 3, 13),
                Category = "Design", Progress = 1 }
    ];
}
```

Rows can also be written as `VetoGanttTask` children, after any `Items`. Nesting is the hierarchy, so there are no ids repeated as `ParentId`. A task takes `VetoGanttItem`'s fields, and one behind an `@if` still lands where it is written. Each task is a component, so give a plan of several hundred rows as `Items`. `RowTemplate` and `BarTemplate` draw each row's label and the text on its bar; selection, dragging and the keyboard stay the chart's.

```razor
<VetoGantt View="VetoGanttView.Schedule" OnItemChanged="Save">
    <BarTemplate Context="item">@item.Name @(item.Progress is { } done ? $"{done:P0}" : null)</BarTemplate>
    <ChildContent>
        <VetoGanttTask Id="platform" Name="Platform" Start="new(2026, 3, 2)" End="new(2026, 4, 10)">
            <VetoGanttTask Id="design" Name="Design system" Start="new(2026, 3, 2)" End="new(2026, 3, 13)" Progress="1" />
            <VetoGanttTask Id="shell" Name="App shell" Start="new(2026, 3, 9)" End="new(2026, 3, 24)" DependsOn='["design"]' />
        </VetoGanttTask>
        @if (_showLaunch)
        {
            <VetoGanttTask Id="ship" Name="Ship" Start="new(2026, 5, 1)" End="new(2026, 5, 1)" IsMilestone="true" />
        }
    </ChildContent>
</VetoGantt>

@code {
    private bool _showLaunch = true;

    private void Save ( VetoGanttChange change ) { /* store change.Start / change.End for change.Id */ }
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/gantt`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoGantt

A Gantt chart: a tree of projects and tasks on the left, a scrollable timeline on the right. Filters, zoom, date navigation and export are built in.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VetoGanttItem>` | `[]` | The rows to chart. Hierarchy comes from each item's `ParentId`. `VetoGanttTask` children follow them. |
| `ChildContent` | `RenderFragment?` |  | `VetoGanttTask` children: rows written in markup, nested for hierarchy, listed after `Items` in markup order. |
| `RowTemplate` | `RenderFragment<VetoGanttItem>?` |  | Markup for each row's label in the panel on the left, in place of its name. The indent, the expand toggle and selection stay the chart's. |
| `BarTemplate` | `RenderFragment<VetoGanttItem>?` |  | Markup for the text on each bar, in place of its name, when `ShowBarLabels` is on. The bar is a button, so keep it to text and icons; its drag handles and progress fill stay the chart's. |
| `Scale` | `VetoGanttScale` | `VetoGanttScale.Day` | How much time one column covers. Supports `@bind-Scale`. |
| `ScaleChanged` | `EventCallback<VetoGanttScale>` |  | Raised when the scale changes. |
| `Search` | `string?` |  | The text filter applied to row names. Supports `@bind-Search`. |
| `SearchChanged` | `EventCallback<string?>` |  | Raised when the text filter changes. |
| `SelectedId` | `string?` |  | The id of the selected row. Supports `@bind-SelectedId`. |
| `SelectedIdChanged` | `EventCallback<string?>` |  | Raised when the selection changes. |
| `OnItemSelected` | `EventCallback<VetoGanttItem>` |  | Raised when a bar is activated, with the row it belongs to. |
| `ItemContextMenu` | `RenderFragment<VetoGanttItem>?` |  | A menu for the item under a right-click - on its bar or its name - opened at the pointer. Fill it with `VetoMenuItem`s: each does what its `OnClick` says, and choosing one closes the menu. Null leaves right-click to the browser. |
| `OnExport` | `EventCallback<VetoGanttExportRequest>` |  | Raised when an export is requested, before anything is downloaded. Set `Handled` to take it over - to send the rows to a server, or produce a format the component does not. |
| `Start` | `DateOnly?` |  | The first day on the axis. Worked out from the items when null. |
| `End` | `DateOnly?` |  | The last day on the axis. Worked out from the items when null. |
| `TodayOverride` | `DateOnly?` |  | The day treated as today, for the marker and the Today button. Defaults to the local date; set it explicitly to keep a screenshot or a test stable. |
| `SidebarTitle` | `string` | `"Tasks"` | The heading above the row names. |
| `ShowDateLine` | `bool` | `true` | Shows today's date on a line of its own above the timeline. It sits outside the part that scrolls, so the date stays in view however far the timeline is scrolled. |
| `DateLineFormat` | `string` | `"dddd d MMMM yyyy"` | The format of the date line - any .NET date format, such as `"ddd d MMM"`. |
| `DateLineTemplate` | `RenderFragment<DateOnly>?` |  | The date line drawn your own way, given today's date. Replaces the formatted text; `ShowDateLine` still decides whether the line is there at all. |
| `HeaderFormat` | `string?` |  | The format of the header's lower row - the hours, days, weeks or months. Null keeps each scale's own: `HH:00`, the day of the month, `MMM`. |
| `HeaderGroupFormat` | `string?` |  | The format of the header's upper row - the day above the hours, the month above the days, the year above the months. Null keeps each scale's own. |
| `SearchPlaceholder` | `string` | `"Filter tasks"` | The text shown in the empty search box. |
| `TodayViewLabel` | `string` | `"Today"` | The label of the view switch's today option. |
| `ScheduleViewLabel` | `string` | `"Schedule"` | The label of the view switch's schedule option. |
| `TodayButtonText` | `string` | `"Today"` | The text of the button that scrolls back to now. |
| `ExportText` | `string` | `"Export"` | The text of the export menu's trigger, and its tooltip. |
| `EmptyText` | `string` | `"No tasks match these filters."` | Shown in place of the rows when the filters match nothing. |
| `SidebarWidth` | `string` | `"18rem"` | The width of the panel on the left, as a CSS length. |
| `RowHeight` | `double` | `36` | The height of one row, in pixels. A number rather than a CSS length because the dependency arrows are drawn from it, and they need to agree with the rows exactly. |
| `Height` | `string?` |  | The chart's overall height. Null lets it grow to fit its rows. |
| `BarColor` | `string` | `"var(--veto-color-primary)"` | The colour of a bar with no colour of its own. Any CSS colour. |
| `ShowToolbar` | `bool` | `true` | Whether to show the toolbar at all. |
| `ShowSearch` | `bool` | `true` | Whether the toolbar includes the text filter. |
| `ShowCategoryFilter` | `bool` | `true` | Whether the toolbar includes a toggle per category. |
| `HiddenCategories` | `IReadOnlyCollection<string>?` |  | The categories switched off. Supports `@bind-HiddenCategories`, so the page can set the category filter itself and hear about every click on it. Null leaves it to the chart. |
| `HiddenCategoriesChanged` | `EventCallback<IReadOnlyCollection<string>>` |  | Raised when a category is switched on or off. |
| `Filters` | `IReadOnlyList<VetoGanttFilter>` | `[]` | Filters of the app's own, each a toggle in the toolbar. While one is on, only the rows its predicate keeps are listed; several on at once must all keep a row. |
| `ActiveFilters` | `IReadOnlyCollection<string>?` |  | The ids of the `Filters` that are on. Supports `@bind-ActiveFilters`. |
| `ActiveFiltersChanged` | `EventCallback<IReadOnlyCollection<string>>` |  | Raised when one of the `Filters` is switched on or off. |
| `ShowFilters` | `bool` | `true` | Whether the toolbar shows a toggle for each of the `Filters`. |
| `ItemFilter` | `Func<VetoGanttItem, bool>?` |  | A filter with no toggle: rows it rejects are never listed. For a rule the page applies on its own terms - a permission, a selected team - rather than one the reader switches. |
| `OnFilterChanged` | `EventCallback<VetoGanttFilterState>` |  | Raised after any filter changes - the text, a category, one of the `Filters` - with all of them and the rows they leave, so a page can react to one event rather than three. |
| `Scales` | `IReadOnlyList<VetoGanttScale>` | `[VetoGanttScale.QuarterHour, VetoGanttScale.Hour, VetoGanttScale.Day, VetoGanttScale.Week, VetoGanttScale.Month]` | The zoom levels the scale picker offers, in order. `[VetoGanttScale.Day]` offers day alone - and with one option there is nothing to pick, so the picker is not shown at all. |
| `ShowScalePicker` | `bool` | `true` | Whether the toolbar includes the Day / Week / Month picker. |
| `ShowNavigation` | `bool` | `true` | Whether the toolbar includes the Today and earlier/later buttons. |
| `PageBeyondRange` | `bool` | `true` | What Earlier and Later do once the timeline cannot scroll any further that way - always, on a range fitted to the width. On, the range itself moves: a day at a time on the today view, and by a step of the scale otherwise (never more than the range is long, so no day is skipped). Off, the buttons only scroll, and do nothing at either end. |
| `OnRangeChanged` | `EventCallback<VetoGanttRange>` |  | Raised when Earlier or Later moves the range, with the days now on the axis - for a page that loads its rows a range at a time. The Today button, which moves it back, raises it too. |
| `Exportable` | `bool` | `true` | Whether the toolbar includes the export menu. |
| `ExportFormats` | `IReadOnlyList<VetoGanttExportFormat>` | `[VetoGanttExportFormat.Csv, VetoGanttExportFormat.Json]` | The formats the export menu offers, in order. Leave one out to disable it; an empty list hides the menu, as `Exportable` = false does. |
| `ExportOpenOn` | `VetoMenuTrigger` | `VetoMenuTrigger.Hover` | What opens the export menu. Hover by default: export is the toolbar's least-used control, so it costs one button of room and shows its formats when the reader goes looking. A click opens it as well, and so does the keyboard. |
| `ExportAppearance` | `VetoMenuAppearance` | `VetoMenuAppearance.IconAndText` | How much of each export format is drawn: the icon and its name, the icon alone, or the name alone. Icon-only suits a crowded toolbar - the names stay as the items' accessible names and tooltips either way. |
| `ShowExportLabel` | `bool` | `true` | Whether the export trigger shows the word "Export" beside its icon. On by default; off leaves a single square button, which is what a narrow toolbar wants. |
| `ExportPlacement` | `VetoMenuPlacement` | `VetoMenuPlacement.BottomEnd` | Which corner of the trigger the export menu hangs from. The trailing edge by default, because the export control sits at the end of the toolbar and a menu aligned to its leading edge would hang off the chart. |
| `ShowToday` | `bool` | `true` | Whether a line marks today on the timeline. |
| `ShowWeekends` | `bool` | `true` | Whether Saturdays and Sundays are shaded. Only visible at day scale. |
| `ShowProgress` | `bool` | `true` | Whether bars carry a progress fill. |
| `ShowBarLabels` | `bool` | `true` | Whether bars carry their row's name. |
| `ShowDates` | `bool` | `true` | Whether the panel on the left shows each row's dates. |
| `SortBy` | `VetoGanttSort` | `VetoGanttSort.Source` | How rows are ordered. Source order by default, because the order an app supplies rows in usually means something the chart does not know about. |
| `SortDescending` | `bool` |  | Reverses whatever `SortBy` produces. |
| `ShowDependencies` | `bool` | `true` | Whether dependency arrows are drawn between chained rows. |
| `ShowTooltips` | `bool` | `true` | Whether hovering or focusing a bar shows a tooltip. Turning it off leaves each bar's accessible name in place, so a screen reader still hears the row's name and dates. |
| `TooltipText` | `Func<VetoGanttItem, string?>?` |  | Replaces the text of the browser's native tooltip - by default the name, the dates, the progress and the description. Return null to give that row no tooltip at all. |
| `TooltipTemplate` | `RenderFragment<VetoGanttItem>?` |  | A rich hover card, drawn in place of the browser's native tooltip. It opens below the bar, or above it for rows in the lower half of the chart, when the bar is hovered or focused. Takes precedence over `TooltipText`. |
| `TooltipZIndex` | `int?` |  | How high the `TooltipTemplate` card layers. Null uses the library's `--veto-z-tooltip` token, 1000 - above page content and sticky bars. The card is placed against the window rather than inside the timeline, so the chart's own scrolling never cuts it off; this decides what it may still be covered by. |
| `View` | `VetoGanttView` | `VetoGanttView.Today` | What span the chart shows. `Today` by default: today alone, fitted to the width, listing only the rows with work today. Supports `@bind-View`. An explicit `Start` and `End` set the axis in either view. |
| `ViewChanged` | `EventCallback<VetoGanttView>` |  | Raised when the view changes. |
| `ShowViewPicker` | `bool` | `true` | Whether the toolbar includes the Today / Schedule switch. |
| `FitToWidth` | `bool` | `true` | Stretches a short axis across the full width of the chart, rather than drawing it at the scale's own density and leaving the rest empty. A range longer than the chart is never squeezed - it keeps its density and scrolls. |
| `SubItemLayout` | `VetoGanttSubItemLayout` | `VetoGanttSubItemLayout.Rows` | How a parent's sub-items are laid out: a row each (`Rows`), or side by side on the parent's own line (`Inline`) - many jobs on one row. |
| `Collapsible` | `bool` | `true` | Whether parents can be folded and unfolded. Off, the fold arrows go: rows stay open, and an inline parent keeps its sub-items on its own line. |
| `StartTime` | `TimeOnly?` |  | Trims the start of the axis to a time of day - with `EndTime`, a window such as 14:00 to 20:00, which is then stretched across the chart. Null starts at midnight. |
| `EndTime` | `TimeOnly?` |  | Trims the end of the axis to a time of day. Null runs to the end of the last day. |
| `TodayScale` | `VetoGanttScale` | `VetoGanttScale.Hour` | The scale the today view is drawn at. Hours by default: one day at a day scale would be a single column saying nothing about when in the day anything happens. |
| `TimeOverride` | `TimeOnly?` |  | The time of day treated as now, for the marker at the hour scale. Defaults to the clock; set it, with `TodayOverride`, to keep a screenshot or a test stable. |
| `ShowNowLabel` | `bool` | `true` | Shows the time on top of the now marker, in the header - so it stays in view when the rows are scrolled. |
| `NowLabelFormat` | `string?` |  | The format of the time on the now marker. Null reads `HH:mm` on the hour scales and the date on the coarser ones, where the marker stands for the whole of today. |
| `NowBandHeight` | `string` | `"1rem"` | The height of the band at the foot of the header that the time on the now marker sits in, as a CSS length. The band keeps the time clear of the hour and day labels. |
| `NowLabelAppearance` | `VetoGanttNowLabelAppearance` | `VetoGanttNowLabelAppearance.Tab` | How the time on the now marker is drawn: a coloured tab, or the time alone. |
| `ColorScheme` | `VetoColorScheme` | `VetoColorScheme.Inherit` | Pins the chart to the light or dark palette, whatever the page is in. Inherit, the default, follows the page - so a theme toggle anywhere on it switches the chart too. |
| `LiveNowMarker` | `bool` | `true` | Moves the now marker, and its time, as the clock moves - checked twice a minute. Has no effect with `TimeOverride` set, which holds now still. |
| `MinHourWidth` | `double` | `44` | The narrowest an hour is drawn, in pixels. Fitting a whole day into a narrow chart stops here: past it, the hours keep a width their "14:00" labels fit in, and the timeline scrolls instead. |
| `StackOverlaps` | `bool` | `true` | Stacks jobs that overlap in time into lanes when they share a line, growing the row a lane at a time, so two jobs running at once are both visible. Off, they are drawn over each other at the row's own height. |
| `GroupBy` | `Func<VetoGanttItem, string?>?` |  | Groups the top-level rows by a key - a server, a project, a team - under a row per key, without the app writing those rows itself. A group spans its jobs, folds like any parent, and with `SubItemLayout` set to inline keeps its jobs on one line. Rows whose key is null are left ungrouped. |
| `GroupRowHeight` | `double?` |  | The height of the rows `GroupBy` makes, in pixels - they are the chart's own rows, so this is where their height is set. Null takes `RowHeight`. |
| `Loading` | `bool` |  | Shows a placeholder chart instead of the rows, for the wait before any data has arrived. |
| `Refreshing` | `bool` |  | Veils the chart while data is refreshed, leaving the rows already on screen visible underneath. |
| `LoadingText` | `string` | `"Loading tasks"` | What is being waited for, announced while loading or refreshing. |
| `LoadingRows` | `int` | `6` | How many placeholder rows the skeleton draws. |
| `ScrollToTodayOnLoad` | `bool` | `true` | Whether the timeline scrolls the now marker to its centre by itself: on load, and again whenever the view or the scale changes. On the hour scales that is the current time; on the coarser ones, today. Off, the timeline opens at the start of its axis. |
| `ExportFileName` | `string` | `"gantt"` | The base name for exported files, without an extension. |
| `Toolbar` | `RenderFragment?` |  | Extra controls at the end of the toolbar. |
| `Editable` | `bool` |  | Lets bars be dragged to move them and their edges dragged to resize, snapped to the current zoom. Arrow keys do the same, so it works without a mouse. |
| `Resizable` | `bool` | `true` | Whether dragging an edge can change a row's duration. Requires `Editable`. |
| `OnItemChanged` | `EventCallback<VetoGanttChange>` |  | Raised after a row is moved or resized. The chart does not edit the list it was given - it reports the change and leaves the decision to the app. |
| `PersistKey` | `string?` |  | Remembers this reader's edits in their own browser, under this key. Null stores nothing. |
| `PersistenceModuleUrl` | `string?` | `"https://cdn.jsdelivr.net/npm/@electric-sql/pglite/dist/index.js"` | Where PGlite is loaded from. Null skips it and stores edits in `localStorage` instead, which is also what happens if the module cannot be fetched. |
| `ShowResetButton` | `bool` | `true` | Shows a control that clears everything stored about this reader for this chart. |

### VetoGanttTask

One row of a `VetoGantt`, written in markup instead of `Items`. Nesting is the hierarchy: a task's child tasks sit under it. For a plan that is a tree, labels from the page's localizer or fields, or a row behind an `@if`.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Id` | `string` | `default!` | **Required.** Identifies the row. Must be unique across the chart. |
| `Name` | `string` | `default!` | **Required.** The row's name, shown in the panel on the left and on its bar. |
| `Start` | `DateOnly` |  | **Required.** The day the work starts, inclusive. |
| `End` | `DateOnly` |  | **Required.** The day the work ends, inclusive. Equal to `Start` for a single day. |
| `StartTime` | `TimeOnly?` |  | The time of day the work starts on `Start`. Null starts it at the beginning of the day. |
| `EndTime` | `TimeOnly?` |  | The time of day the work ends on `End`. Null runs it to the end of the day. |
| `Progress` | `double?` |  | How far along the work is, from 0 to 1. Null hides the progress fill. |
| `Color` | `string?` |  | The bar's colour, as any CSS colour. Falls back to the chart's default. |
| `Category` | `string?` |  | A label used for grouping and filtering - a team, a status, a workstream. |
| `IsMilestone` | `bool` |  | Renders the row as a single point in time rather than a bar. |
| `Description` | `string?` |  | Extra detail shown in the row's tooltip. |
| `DependsOn` | `IReadOnlyList<string>?` |  | The ids of rows - tasks or `Items` - that must finish before this one starts. |
| `RowHeight` | `double?` |  | This row's height in pixels, overriding the chart's `RowHeight`. |
| `ParentId` | `string?` |  | For a top-level task only: the id of an `Items` row to sit under. A nested task's parent is the task around it, so setting this there is an error. |
| `ChildContent` | `RenderFragment?` |  | The tasks under this one. |
