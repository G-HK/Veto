using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.Navigation;

/// <summary>
/// One entry in a <see cref="VetoNavMenu"/> - a link, or a group with its own children.
/// </summary>
/// <remarks>
/// A declarative alternative to nesting markup: an app can build its navigation as data,
/// which is easier to share between a drawer, a dock and a footer without repeating it.
/// </remarks>
public sealed record VetoNavEntry
{
    /// <summary>The text shown for the entry.</summary>
    public required string Label { get; init; }

    /// <summary>Where the entry navigates. Null for a group heading.</summary>
    public string? Href { get; init; }

    /// <summary>SVG markup for the entry's icon, normally a constant from <c>VetoIcons</c>.</summary>
    public string? Icon { get; init; }

    /// <summary>Short trailing text - a count, a status, "new".</summary>
    public string? Badge { get; init; }

    /// <summary>Child entries. Any entry with children renders as a collapsible group.</summary>
    public IReadOnlyList<VetoNavEntry> Children { get; init; } = [];

    /// <summary>
    /// Whether the entry matches the current URL only exactly, rather than as a prefix. Set
    /// this on a root link such as "/", which would otherwise match every page.
    /// </summary>
    public bool MatchExact { get; init; }

    /// <summary>Whether the entry is shown but not activatable.</summary>
    public bool Disabled { get; init; }

    /// <summary>
    /// For a group: whether it starts closed. The reader can still open it, and a group holding
    /// the current page is always open.
    /// </summary>
    public bool Collapsed { get; init; }

    /// <summary>
    /// This entry's colour, as any CSS colour - including a token such as
    /// <c>var(--veto-color-danger)</c>: its text, and its mark while it is current. Falls back
    /// to the bar's or menu's. Read by <see cref="VetoNavBar"/> and <see cref="VetoNavMenu"/>.
    /// </summary>
    public string? Color { get; init; }

    /// <summary>
    /// This entry's border colour, as any CSS colour. On its own it gives a 1px border. Read by
    /// <see cref="VetoNavBar"/> and <see cref="VetoNavMenu"/>.
    /// </summary>
    public string? BorderColor { get; init; }

    /// <summary>
    /// This entry's border width, as any CSS length. On its own it draws the border in the
    /// entry's text colour. Read by <see cref="VetoNavBar"/> and <see cref="VetoNavMenu"/>.
    /// </summary>
    public string? BorderWidth { get; init; }

    /// <summary>This entry's border style. Read by <see cref="VetoNavBar"/> and <see cref="VetoNavMenu"/>.</summary>
    public VetoBorderStyle? BorderStyle { get; init; }

    /// <summary>
    /// This entry's corner radius, as any CSS length - <c>999px</c> for a pill. Read by
    /// <see cref="VetoNavBar"/> and <see cref="VetoNavMenu"/>.
    /// </summary>
    public string? Radius { get; init; }

    /// <summary>
    /// Replaces this entry's icon, label and badge - for this entry alone, ahead of the host's
    /// <c>ItemTemplate</c>. The link or button around it, its href, its active state and
    /// <c>aria-current</c> stay the component's; a group keeps its chevron.
    /// </summary>
    public RenderFragment? Content { get; init; }

    /// <summary>
    /// What a group's open/closed state is kept under. A child component sets it to its own marker id,
    /// which stays put when siblings behind an <c>@if</c> come and go; null falls back to the entry's
    /// position in the tree.
    /// </summary>
    internal string? StateKey { get; init; }

    /// <summary>True when this entry has children and therefore renders as a group.</summary>
    public bool IsGroup => Children.Count > 0;

    /// <summary>The label as it appears in the components' test ids: lower case, dashes for spaces.</summary>
    internal string Slug => Label.ToLowerInvariant().Replace(' ', '-');
}