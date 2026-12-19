using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Gantt;

/// <summary>
/// Holds a chart's <see cref="VetoGanttTask"/> children, and redraws them only when the page hands
/// the chart new content. The chart redraws itself on every hover, drag frame and clock tick;
/// passing its content down each time would hand every task its parameters again.
/// </summary>
internal sealed class VetoGanttTaskHost : ComponentBase
{
    private RenderFragment? _drawn;

    [Parameter]
    public VetoGanttTasks? Tasks { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override bool ShouldRender () => !ReferenceEquals(_drawn, ChildContent);

    /// <inheritdoc />
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
        if (_drawn is not null)
        {
            // New content from the page: a keyed loop may have put its tasks in a new order.
            Tasks?.MayHaveMoved();
        }

        _drawn = ChildContent;
        builder.OpenComponent<CascadingValue<VetoGanttTasks>>(0);
        builder.AddComponentParameter(1, "Value", Tasks);
        builder.AddComponentParameter(2, "IsFixed", true);
        builder.AddComponentParameter(3, "ChildContent", ChildContent);
        builder.CloseComponent();
    }
}