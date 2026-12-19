using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Gantt;

/// <summary>
/// One row of a <see cref="VetoGantt"/>, written in markup instead of <c>Items</c>. Nesting is
/// the hierarchy: a task's child tasks sit under it. For a plan that is a tree, labels from the
/// page's localizer or fields, or a row behind an <c>@if</c>.
/// </summary>
/// <remarks>
/// <para>
/// It draws nothing but a hidden marker: it registers with the chart, which lists it after any
/// <c>Items</c> in markup order - a task an <c>@if</c> adds later still lands where it is written
/// - and treats it as a <see cref="VetoGanttItem"/>. Every view, filter, export, drag and
/// dependency works as it does for <c>Items</c>. A drag raises <c>OnItemChanged</c>; the app
/// updates its own state and the markup follows.
/// </para>
/// <para>
/// Each task is a component, so a plan of several hundred rows is better given as <c>Items</c>.
/// Ids must be unique across <c>Items</c> and tasks.
/// </para>
/// </remarks>
public sealed class VetoGanttTask : ComponentBase, IDisposable
{
    private VetoGanttTasks _parent = default!;

    [CascadingParameter]
    internal VetoGanttTasks? Parent { get; set; }

    /// <summary>Identifies the row. Must be unique across the chart.</summary>
    [Parameter, EditorRequired]
    public string Id { get; set; } = default!;

    /// <summary>The row's name, shown in the panel on the left and on its bar.</summary>
    [Parameter, EditorRequired]
    public string Name { get; set; } = default!;

    /// <summary>The day the work starts, inclusive.</summary>
    [Parameter, EditorRequired]
    public DateOnly Start { get; set; }

    /// <summary>The day the work ends, inclusive. Equal to <see cref="Start"/> for a single day.</summary>
    [Parameter, EditorRequired]
    public DateOnly End { get; set; }

    /// <summary>The time of day the work starts on <see cref="Start"/>. Null starts it at the beginning of the day.</summary>
    [Parameter]
    public TimeOnly? StartTime { get; set; }

    /// <summary>The time of day the work ends on <see cref="End"/>. Null runs it to the end of the day.</summary>
    [Parameter]
    public TimeOnly? EndTime { get; set; }

    /// <summary>How far along the work is, from 0 to 1. Null hides the progress fill.</summary>
    [Parameter]
    public double? Progress { get; set; }

    /// <summary>The bar's colour, as any CSS colour. Falls back to the chart's default.</summary>
    [Parameter]
    public string? Color { get; set; }

    /// <summary>A label used for grouping and filtering - a team, a status, a workstream.</summary>
    [Parameter]
    public string? Category { get; set; }

    /// <summary>Renders the row as a single point in time rather than a bar.</summary>
    [Parameter]
    public bool IsMilestone { get; set; }

    /// <summary>Extra detail shown in the row's tooltip.</summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>The ids of rows - tasks or <c>Items</c> - that must finish before this one starts.</summary>
    [Parameter]
    public IReadOnlyList<string>? DependsOn { get; set; }

    /// <summary>This row's height in pixels, overriding the chart's <c>RowHeight</c>.</summary>
    [Parameter]
    public double? RowHeight { get; set; }

    /// <summary>
    /// For a top-level task only: the id of an <c>Items</c> row to sit under. A nested task's
    /// parent is the task around it, so setting this there is an error.
    /// </summary>
    [Parameter]
    public string? ParentId { get; set; }

    /// <summary>The tasks under this one.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>This task as a row, as last drawn. Its <c>ParentId</c> is filled in from the nesting.</summary>
    internal VetoGanttItem Item { get; private set; } = default!;

    /// <summary>The tasks written inside this one.</summary>
    internal VetoGanttTasks Children { get; private set; } = default!;

    /// <summary>The id of the marker that tells the chart where this task is written.</summary>
    internal string MarkerId { get; } = $"veto-task-{Guid.NewGuid():N}";

    private VetoGanttItem Current => new()
    {
        Id = Id,
        Name = Name,
        Start = Start,
        End = End,
        StartTime = StartTime,
        EndTime = EndTime,
        Progress = Progress,
        Color = Color,
        Category = Category,
        IsMilestone = IsMilestone,
        Description = Description,
        DependsOn = DependsOn ?? [],
        RowHeight = RowHeight,
        ParentId = ParentId
    };

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        _parent = Parent ?? throw new InvalidOperationException("VetoGanttTask must be inside a VetoGantt.");
        Children = new VetoGanttTasks(_parent);
        Item = Check(Current);
        _parent.Add(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        // Only a change redraws the chart. DependsOn is compared by its ids: written inline, it
        // is a new list on every render, and comparing the lists would redraw forever.
        var item = Current;

        if (item with { DependsOn = [] } != Item with { DependsOn = [] } || !item.DependsOn.SequenceEqual(Item.DependsOn))
        {
            Item = Check(item);
            _parent.Changed();
        }
    }

    private VetoGanttItem Check ( VetoGanttItem item ) => item.ParentId is not null && _parent.IsNested
        ? throw new InvalidOperationException($"VetoGanttTask \"{item.Id}\" sets ParentId, but it is nested: the task around it is its parent.")
        : item;

    /// <inheritdoc />
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "id", MarkerId);
        builder.AddAttribute(2, VetoGanttTasks.MarkerAttribute, true);
        builder.CloseElement();

        builder.OpenComponent<CascadingValue<VetoGanttTasks>>(3);
        builder.AddComponentParameter(4, "Value", Children);
        builder.AddComponentParameter(5, "IsFixed", true);
        builder.AddComponentParameter(6, "ChildContent", ChildContent);
        builder.CloseComponent();
    }

    /// <inheritdoc />
    public void Dispose () => _parent?.Remove(this);
}

/// <summary>The <see cref="VetoGanttTask"/> children at one level: the chart's top level, or under one task.</summary>
internal sealed class VetoGanttTasks
{
    internal const string MarkerAttribute = "data-veto-task";

    private readonly List<VetoGanttTask> _all = [];
    private readonly VetoGanttTasks? _parent;
    private Action? _changed;
    private bool _rendered;
    private bool _unsorted;

    /// <summary>The chart's top level, which redraws the chart.</summary>
    internal VetoGanttTasks ( Action changed ) => _changed = changed;

    /// <summary>The tasks under one task.</summary>
    internal VetoGanttTasks ( VetoGanttTasks parent ) => _parent = parent;

    private VetoGanttTasks Root => _parent?.Root ?? this;

    internal bool IsNested => _parent is not null;

    internal bool IsEmpty => _all.Count == 0;

    internal void Add ( VetoGanttTask task )
    {
        _all.Add(task);
        MayHaveMoved();
        Changed();
    }

    /// <summary>
    /// Asks for the markers' order to be read after this render. A task that registers late may
    /// belong anywhere but the end, and a keyed loop the page reordered moves its tasks without
    /// registering any.
    /// </summary>
    internal void MayHaveMoved ()
    {
        var root = Root;
        root._unsorted |= root._rendered;
    }

    internal void Remove ( VetoGanttTask task )
    {
        if (_all.Remove(task))
        {
            Changed();
        }
    }

    internal void Changed () => Root._changed?.Invoke();

    /// <summary>Stops redrawing the chart, which is going away.</summary>
    internal void Close () => _changed = null;

    /// <summary>Each task as a row, followed by the rows under it, with the nesting as <c>ParentId</c>.</summary>
    internal void AppendTo ( List<VetoGanttItem> items, string? parentId = null )
    {
        foreach (var task in _all)
        {
            items.Add(parentId is null ? task.Item : task.Item with { ParentId = parentId });
            task.Children.AppendTo(items, task.Item.Id);
        }
    }

    /// <summary>
    /// Called after each render. True when a task registered after an earlier one - an
    /// <c>@if</c> turning true - and so sits at the end of its level instead of where it is written.
    /// </summary>
    internal bool TakeUnsorted ()
    {
        _rendered = true;
        var unsorted = _unsorted;
        _unsorted = false;
        return unsorted;
    }

    /// <summary>Puts every level in the order of the markers' ids; true when that moved a task.</summary>
    internal bool Sort ( string[] ids )
    {
        var sorted = _all.OrderBy(task => Array.IndexOf(ids, task.MarkerId)).ToList();
        var moved = !sorted.SequenceEqual(_all);

        if (moved)
        {
            _all.Clear();
            _all.AddRange(sorted);
        }

        foreach (var task in _all)
        {
            moved |= task.Children.Sort(ids);
        }

        return moved;
    }
}