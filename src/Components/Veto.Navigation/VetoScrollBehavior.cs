namespace Veto.Components.Navigation;

/// <summary>How following a section link (<c>/#services</c>) moves the page to that section.</summary>
public enum VetoScrollBehavior
{
    /// <summary>
    /// Scrolls there. Readers who ask their system for reduced motion get a jump instead.
    /// </summary>
    Smooth,

    /// <summary>Jumps there, even on a page whose CSS sets <c>scroll-behavior: smooth</c>.</summary>
    Instant,

    /// <summary>
    /// Leaves it to the browser and Blazor's own link handling, so the page's CSS
    /// <c>scroll-behavior</c> decides.
    /// </summary>
    Auto
}