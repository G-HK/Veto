using Veto.Core;

namespace Veto.Components.Navigation;

/// <summary>
/// Colour and border as the CSS variables VetoNavBar and VetoNavMenu read, each under its own
/// prefix: <c>-color</c> (the mark), <c>-text</c>, <c>-text-hover</c>, <c>-border-width</c>,
/// <c>-border-style</c>, <c>-border-color</c> and <c>-radius</c>.
/// </summary>
internal static class VetoNavLook
{
    public static StyleBuilder AddLook ( this StyleBuilder style, string prefix, string? mark, string? text,
        string? borderColor, string? borderWidth, VetoBorderStyle? borderStyle, string? radius )
        => style
            .AddStyle($"{prefix}-color", VetoEffects.SafeColor(mark))
            .AddStyle($"{prefix}-text", VetoEffects.SafeColor(text))
            .AddStyle($"{prefix}-text-hover", VetoEffects.SafeColor(text))
            .AddStyle($"{prefix}-border-color", VetoEffects.SafeColor(borderColor))
            // A colour alone gives a 1px border; a width alone draws it in the text colour.
            .AddStyle($"{prefix}-border-width", VetoEffects.SafeColor(borderWidth ?? "1px"), borderWidth is not null || borderColor is not null)
            .AddStyle($"{prefix}-border-style", borderStyle?.ToString().ToLowerInvariant())
            .AddStyle($"{prefix}-radius", VetoEffects.SafeColor(radius));

    /// <summary>An entry's own look, declared on its link so it wins there alone.</summary>
    public static StyleBuilder AddLook ( this StyleBuilder style, string prefix, VetoNavEntry entry )
        => style.AddLook(prefix, entry.Color, entry.Color, entry.BorderColor, entry.BorderWidth, entry.BorderStyle, entry.Radius);
}
