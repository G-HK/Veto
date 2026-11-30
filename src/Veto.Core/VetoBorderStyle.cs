namespace Veto.Core;

/// <summary>The line a field's border is drawn with - CSS <c>border-style</c>.</summary>
public enum VetoBorderStyle
{
    /// <summary>A continuous line. The default.</summary>
    Solid,

    /// <summary>Short dashes.</summary>
    Dashed,

    /// <summary>Dots.</summary>
    Dotted,

    /// <summary>Two thin lines; give the border a width of 3px or more for both to show.</summary>
    Double
}
