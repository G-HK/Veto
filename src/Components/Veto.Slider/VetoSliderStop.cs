using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Slider;

/// <summary>
/// One notch on a <c>VetoSlider</c>'s rail, written in markup instead of <c>Marks</c>: for a
/// notch that moves with the page's state, one behind an <c>@if</c>, or one with markup of its
/// own under it. It draws nothing itself; the slider treats it as a <see cref="VetoSliderMark"/>,
/// so snapping and labels work as they do for <c>Marks</c>.
/// </summary>
public sealed class VetoSliderStop : ComponentBase, IDisposable
{
    private (double, string?, string?, bool) _reported;
    private VetoSliderStopContent? _outlet;

    [CascadingParameter]
    internal VetoSliderStops? Parent { get; set; }

    /// <summary>The position on the slider's own scale. A stop outside <c>Min</c>-<c>Max</c> is not drawn.</summary>
    [Parameter, EditorRequired]
    public double Value { get; set; }

    /// <summary>The text under the notch. Null, without child content, leaves a bare notch.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>The notch's and its label's colour, as any CSS colour.</summary>
    [Parameter]
    public string? Color { get; set; }

    /// <summary>Markup under the notch in place of <see cref="Label"/>, ahead of the slider's <c>MarkTemplate</c>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    // Content is drawn through an outlet that reads ChildContent when it renders, not a copy of the
    // delegate: the slider builds its marks before this stop receives the page's new content.
    internal VetoSliderMark ToMark () => new(Value, Label) { Color = Color, Content = ChildContent is null ? null : DrawOutlet };

    private void DrawOutlet ( RenderTreeBuilder builder )
    {
        builder.OpenComponent<VetoSliderStopContent>(0);
        builder.AddAttribute(1, nameof(VetoSliderStopContent.Stop), this);
        builder.CloseComponent();
    }

    internal void Attach ( VetoSliderStopContent? outlet ) => _outlet = outlet;

    private (double, string?, string?, bool) Shown => (Value, Label, Color, ChildContent is not null);

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException("VetoSliderStop must be inside a VetoSlider.");
        }

        _reported = Shown;
        Parent.Add(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        // Only a change the slider shows redraws it: content is a fresh delegate on every render.
        var shown = Shown;

        if (!shown.Equals(_reported))
        {
            _reported = shown;
            Parent!.Changed();
        }
        else
        {
            // Same notch, possibly new content: redraw just the label, not the slider - which
            // would hand this stop its parameters again and loop.
            _outlet?.Refresh();
        }
    }

    /// <summary>Nothing: the slider draws every notch.</summary>
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
    }

    /// <inheritdoc />
    public void Dispose () => Parent?.Remove(this);
}

/// <summary>Draws a <see cref="VetoSliderStop"/>'s current child content under its notch.</summary>
internal sealed class VetoSliderStopContent : ComponentBase, IDisposable
{
    [Parameter]
    public VetoSliderStop? Stop { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet () => Stop?.Attach(this);

    internal void Refresh () => StateHasChanged();

    /// <inheritdoc />
    protected override void BuildRenderTree ( RenderTreeBuilder builder ) => builder.AddContent(0, Stop?.ChildContent);

    /// <inheritdoc />
    public void Dispose () => Stop?.Attach(null);
}

/// <summary>The <see cref="VetoSliderStop"/> children of one slider. Their order does not matter: a value places each.</summary>
internal sealed class VetoSliderStops ( Action changed )
{
    private readonly List<VetoSliderStop> _all = [];
    private Action? _changed = changed;

    internal bool IsEmpty => _all.Count == 0;

    internal IEnumerable<VetoSliderMark> Marks => _all.Select(stop => stop.ToMark());

    internal void Add ( VetoSliderStop stop )
    {
        _all.Add(stop);
        Changed();
    }

    internal void Remove ( VetoSliderStop stop )
    {
        if (_all.Remove(stop))
        {
            Changed();
        }
    }

    internal void Changed () => _changed?.Invoke();

    /// <summary>Stops redrawing the slider, which is going away.</summary>
    internal void Close () => _changed = null;
}