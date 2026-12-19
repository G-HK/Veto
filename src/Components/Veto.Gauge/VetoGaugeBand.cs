namespace Veto.Components.Gauge;

/// <summary>
/// A coloured stretch of a gauge's dial - the red line on a tachometer, the amber zone before
/// a disk fills up.
/// </summary>
/// <remarks>
/// Bands are drawn on the track, under the value arc, so the reading stays legible over them.
/// They are also what a gauge uses to colour its own reading: when <c>FollowBands</c> is on,
/// the needle and the value take the colour of whichever band the reading currently falls in,
/// so a gauge turns red by itself rather than being told to.
/// </remarks>
/// <param name="From">Where the band starts, on the gauge's own scale.</param>
/// <param name="To">Where it ends.</param>
/// <param name="Color">
/// Any CSS colour. Prefer a Veto token - <c>var(--veto-color-danger)</c> - so the band follows
/// the theme instead of fighting it.
/// </param>
/// <param name="Label">Optional name for the band, used in the gauge's accessible description.</param>
/// <example>
/// <code>
/// new(7200, 8000, "var(--veto-color-danger)", "Red line") { Width = 0.4, Opacity = 0.9 }
/// </code>
/// </example>
public sealed record VetoGaugeBand ( double From, double To, string Color, string? Label = null )
{
    /// <summary>The band's thickness as a share of the track, centred on it: <c>0.3</c> for a thin line. Null keeps <c>--veto-gauge-band-width</c>, or the full track.</summary>
    public double? Width { get; init; }

    /// <summary>How strongly the band is painted, from 0 to 1. Null keeps <c>--veto-gauge-band-opacity</c>, or 0.45.</summary>
    public double? Opacity { get; init; }
}