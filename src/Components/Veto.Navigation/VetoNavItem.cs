using Microsoft.AspNetCore.Components;

namespace Veto.Components.Navigation;

/// <summary>
/// One link of a <see cref="VetoNavMenu"/> or <see cref="VetoNavBar"/>, written as a child
/// rather than passed in <c>Items</c>.
/// </summary>
/// <remarks>
/// The markup form of a <see cref="VetoNavEntry"/>: its label can use the page's members, it can
/// sit behind an <c>@if</c> or in a loop, and it keeps its place in the markup either way. Give
/// it child content to draw this one entry your own way.
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoNavMenu&gt;
///     &lt;VetoNavItem Href="/" Label="@L["Home"]" Icon="@VetoIcons.Home" MatchExact="true" /&gt;
///     @if (_isAdmin)
///     {
///         &lt;VetoNavItem Href="/admin" Label="Admin" /&gt;
///     }
/// &lt;/VetoNavMenu&gt;
/// </code>
/// </example>
public sealed class VetoNavItem : VetoNavChild
{
    /// <summary>Where the entry navigates. A fragment (<c>/#services</c>) links to a section of the page.</summary>
    [Parameter]
    public string? Href { get; set; }

    /// <summary>Short trailing text - a count, a status, "new".</summary>
    [Parameter]
    public string? Badge { get; set; }

    /// <summary>
    /// Matches the current URL only exactly, rather than as a prefix. Set this on a root link
    /// such as "/", which would otherwise match every page.
    /// </summary>
    [Parameter]
    public bool MatchExact { get; set; }

    /// <summary>Shows the entry but makes it not activatable.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// Replaces this entry's icon, label and badge, ahead of the host's <c>ItemTemplate</c>. The
    /// link around it, its href and <c>aria-current</c> stay the host's.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    internal override VetoNavEntry ToEntry () => Entry() with
    {
        Href = Href,
        Badge = Badge,
        MatchExact = MatchExact,
        Disabled = Disabled,
        Content = ChildContent
    };
}
