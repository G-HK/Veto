namespace Veto.Components.TextBox;

/// <summary>The line a text field's border is drawn with - CSS <c>border-style</c>.</summary>
public enum VetoTextBorderStyle
{
    /// <summary>A continuous line. The default.</summary>
    Solid,

    /// <summary>Short dashes.</summary>
    Dashed,

    /// <summary>Dots.</summary>
    Dotted,

    /// <summary>Two thin lines; give it a <c>BorderWidth</c> of 3px or more to show.</summary>
    Double
}
