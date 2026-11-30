using Microsoft.AspNetCore.Components;
using System.Globalization;
using Veto.Core;

namespace Veto.Components.Layout;

/// <summary>
/// A box that keeps a width-to-height ratio as its width changes - for images, video, maps and
/// embeds that would otherwise collapse or jump while they load. Takes the full width it is
/// given and derives its height from <see cref="Ratio"/>.
/// </summary>
/// <remarks>
/// Each direct child is stretched over the whole box, so a child can never push the box taller
/// than its ratio. Media children (<c>img</c>, <c>video</c>) are fitted with <see cref="Fit"/>.
/// Several children stack on top of each other, which is how an overlay goes over an image.
/// </remarks>
public partial class VetoAspectRatio : VetoComponentBase
{
    /// <inheritdoc />
    protected override string RootClass => "veto-aspect-ratio";

    /// <summary>
    /// Width divided by height. Defaults to 16:9; write <c>Ratio="4.0 / 3"</c>, <c>Ratio="1"</c>
    /// for a square, or <c>Ratio="9.0 / 16"</c> for portrait. Must be greater than zero.
    /// </summary>
    [Parameter]
    public double Ratio { get; set; } = 16d / 9;

    /// <summary>How an image or video child fills the box.</summary>
    [Parameter]
    public VetoAspectFit Fit { get; set; } = VetoAspectFit.Cover;

    /// <summary>The media, or anything else, to hold at the ratio.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        if (!(Ratio > 0) || double.IsInfinity(Ratio))
        {
            throw new ArgumentOutOfRangeException(nameof(Ratio), Ratio, "VetoAspectRatio needs a finite ratio greater than zero.");
        }
    }

    /// <inheritdoc />
    protected override StyleBuilder StartStyle () =>
        base.StartStyle()
            .AddStyle("--veto-aspect-ratio", Ratio.ToString("0.######", CultureInfo.InvariantCulture))
            .AddStyle("--veto-aspect-fit", Fit.ToCss());
}