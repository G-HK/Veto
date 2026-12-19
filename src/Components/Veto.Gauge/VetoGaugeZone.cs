using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Gauge;

/// <summary>
/// A coloured stretch of a <see cref="VetoGauge"/>'s dial, written in markup instead of
/// <c>Bands</c>: for a band that follows the page's state - a red line bound to a setting - or
/// one behind an <c>@if</c>. It draws nothing itself; the gauge treats it as a
/// <see cref="VetoGaugeBand"/>, drawn after <c>Bands</c>, so <c>FollowBands</c> and the
/// accessible description work as they do for those.
/// </summary>
public sealed class VetoGaugeZone : ComponentBase, IDisposable
{
    [CascadingParameter]
    internal VetoGauge? Gauge { get; set; }

    /// <summary>Where the band starts, on the gauge's own scale.</summary>
    [Parameter, EditorRequired]
    public double From { get; set; }

    /// <summary>Where it ends.</summary>
    [Parameter, EditorRequired]
    public double To { get; set; }

    /// <summary>Any CSS colour. Prefer a Veto token, such as <c>var(--veto-color-danger)</c>.</summary>
    [Parameter, EditorRequired]
    public string Color { get; set; } = default!;

    /// <summary>A name for the band, used in the gauge's accessible description and its <c>data-band</c>.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>The band's thickness as a share of the track, centred on it: <c>0.3</c> for a thin line. Null keeps <c>--veto-gauge-band-width</c>, or the full track.</summary>
    [Parameter]
    public double? Width { get; set; }

    /// <summary>How strongly the band is painted, from 0 to 1. Null keeps <c>--veto-gauge-band-opacity</c>, or 0.45.</summary>
    [Parameter]
    public double? Opacity { get; set; }

    /// <summary>What the hidden marker carries, for the gauge to find it.</summary>
    internal const string MarkerAttribute = "data-veto-gauge-zone";

    /// <summary>The id of this zone's marker, whose place in the DOM is its place in the markup.</summary>
    internal string MarkerId { get; } = $"veto-zone-{Guid.NewGuid():N}";

    /// <summary>The band this zone stands for, as last drawn.</summary>
    internal VetoGaugeBand Band { get; private set; } = default!;

    private VetoGaugeBand Current => new(From, To, Color, Label) { Width = Width, Opacity = Opacity };

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        if (Gauge is null)
        {
            throw new InvalidOperationException("VetoGaugeZone must be inside a VetoGauge.");
        }

        Band = Current;
        Gauge.AddZone(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        // Only a change redraws the gauge, so a gauge re-rendering its zones does not loop.
        var band = Current;

        if (band != Band)
        {
            Band = band;
            Gauge!.ZoneChanged();
        }
    }

    /// <summary>Only a hidden marker: the gauge draws every band.</summary>
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "hidden", true);
        builder.AddAttribute(2, "id", MarkerId);
        builder.AddAttribute(3, MarkerAttribute, true);
        builder.CloseElement();
    }

    /// <inheritdoc />
    public void Dispose () => Gauge?.RemoveZone(this);
}
