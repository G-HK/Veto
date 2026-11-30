namespace Veto.Components.Layout;

/// <summary>How the media inside a <see cref="VetoAspectRatio"/> fills the box - CSS <c>object-fit</c>.</summary>
public enum VetoAspectFit
{
    /// <summary>Fills the box, cropping whatever overhangs. The default.</summary>
    Cover,

    /// <summary>Shows all of it, letterboxed inside the box.</summary>
    Contain,

    /// <summary>Stretches it to the box, distorting it if the ratios differ.</summary>
    Fill,

    /// <summary>Its natural size, centred and clipped.</summary>
    None,

    /// <summary>Its natural size, or <see cref="Contain"/> if that is smaller.</summary>
    ScaleDown
}

/// <summary>Turns <see cref="VetoAspectFit"/> into its CSS value.</summary>
public static class VetoAspectFitExtensions
{
    /// <summary>The <c>object-fit</c> value, e.g. <c>scale-down</c>.</summary>
    public static string ToCss ( this VetoAspectFit fit ) =>
        fit switch
        {
            VetoAspectFit.Contain => "contain",
            VetoAspectFit.Fill => "fill",
            VetoAspectFit.None => "none",
            VetoAspectFit.ScaleDown => "scale-down",
            _ => "cover"
        };
}