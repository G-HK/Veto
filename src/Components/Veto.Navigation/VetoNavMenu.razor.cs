using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Veto.Core;

namespace Veto.Components.Navigation;

/// <summary>
/// A vertical navigation list, normally the contents of a <c>VetoDrawer</c>. Takes its entries
/// as data, so the same navigation can feed a drawer, a dock and a footer without being written
/// out three times - or as <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> children,
/// when they need the page's members, an <c>@if</c> or markup of their own.
/// </summary>
/// <remarks>
/// Active entries are matched against the current URL and marked with <c>aria-current="page"</c>,
/// and any group containing the active entry starts expanded - so a deep link opens with the
/// user's place in the tree already visible. An entry linking to a section of the current page
/// (<c>/#services</c>) is marked <c>aria-current="true"</c> while that section is the one on
/// screen.
/// </remarks>
public partial class VetoNavMenu : VetoComponentBase, IAsyncDisposable
{
    // Groups the reader has opened or closed, by tree position. Absent means "as the entry
    // says" (VetoNavEntry.Collapsed). Keyed by label before, so two groups sharing a label -
    // the docs site has two called Feedback - opened and closed together.
    private readonly Dictionary<string, bool> _expanded = [];
    private VetoNavTracker _tracker = default!;
    private VetoNavChildren _children = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    /// <inheritdoc />
    protected override string RootClass => "veto-nav-menu";

    /// <summary>The entries to render. <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> children follow them.</summary>
    [Parameter]
    public IReadOnlyList<VetoNavEntry> Items { get; set; } = [];

    /// <summary>
    /// Replaces each entry's contents - icon, label and badge; a group keeps its chevron. The
    /// link or button around it, its href, its active state and <c>aria-current</c> stay the
    /// component's. <see cref="Underline"/> and <see cref="IconsOnly"/> apply only to the
    /// default contents.
    /// </summary>
    [Parameter]
    public RenderFragment<VetoNavEntry>? ItemTemplate { get; set; }

    /// <summary>
    /// <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> entries, drawn after
    /// <see cref="Items"/> in markup order, and any other content, rendered after the list.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>The menu's accessible name, which distinguishes it from other nav landmarks.</summary>
    [Parameter]
    public string Label { get; set; } = "Main";

    /// <summary>
    /// Hides the labels and shows icons only, for when the drawer is collapsed to a rail.
    /// Labels remain in the markup as accessible names.
    /// </summary>
    [Parameter]
    public bool IconsOnly { get; set; }

    /// <summary>Reduces the height of each row.</summary>
    [Parameter]
    public bool Dense { get; set; }

    /// <summary>
    /// Gives each link the underline reveal - a thin neon line growing out from the middle of
    /// the label as the row is hovered or focused. Off by default, because a drawer already
    /// marks the current page and a menu full of moving lines is busy.
    /// </summary>
    [Parameter]
    public VetoUnderline Underline { get; set; } = VetoUnderline.None;

    /// <summary>The underline's colour. Defaults to the theme's accent.</summary>
    [Parameter]
    public string? UnderlineColor { get; set; }

    /// <summary>
    /// When true, opening a group closes the other groups at the same level, so only one branch
    /// of the tree is open at a time. A group holding the current page stays open regardless.
    /// </summary>
    [Parameter]
    public bool Accordion { get; set; }

    /// <summary>
    /// How far below the top of the viewport, in pixels, a section's top has to pass before an
    /// entry linking to it counts as current - the height of a fixed app bar, plus a little.
    /// </summary>
    [Parameter]
    public int ScrollSpyOffset { get; set; } = 96;

    /// <summary>How following a section link moves the page to that section.</summary>
    [Parameter]
    public VetoScrollBehavior ScrollBehavior { get; set; } = VetoScrollBehavior.Smooth;

    /// <summary>
    /// With <see cref="VetoScrollBehavior.Smooth"/>: how long the scroll to a section takes, in
    /// milliseconds - raise it for a slower scroll. 0, the default, uses the browser's own
    /// smooth scroll, whose speed cannot be set.
    /// </summary>
    [Parameter]
    public int ScrollDuration { get; set; }

    /// <summary>The effect class for the label, or null when the underline is off.</summary>
    private string? UnderlineClass => Underline.ToUnderlineClass();

    /// <summary>
    /// Marks the whole row as what the underline answers to. The line belongs to the label but
    /// the pointer target is the row, padding included.
    /// </summary>
    private string? UnderlineHostClass =>
        Underline == VetoUnderline.None
            ? null
            : "veto-underline-host";

    /// <summary><see cref="Items"/>, then the child entries.</summary>
    private IReadOnlyList<VetoNavEntry> Entries => _children.IsEmpty ? Items : [.. Items, .. _children.Entries()];

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        _tracker = new VetoNavTracker(Navigation, JS, () => InvokeAsync(StateHasChanged));
        _children = new VetoNavChildren(StateHasChanged);
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync ( bool firstRender )
    {
        if (await _children.AfterRenderAsync(JS, RootElement))
        {
            StateHasChanged();
        }

        await _tracker.WatchAsync(RootElement, Visible ? Entries : [], ScrollSpyOffset, ScrollBehavior, ScrollDuration);
    }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass () =>
        base.StartCssClass()
            .AddClass(Modifier("icons-only"), IconsOnly)
            .AddClass(Modifier("dense"), Dense);

    /// <inheritdoc />
    protected override StyleBuilder StartStyle ()
        => base.StartStyle()
            .AddStyle("--veto-underline-color", VetoEffects.SafeColor(UnderlineColor));

    /// <summary>
    /// An entry's own colour and border, as the <c>--veto-nav-menu-*</c> variables declared on
    /// its row, so they win there alone.
    /// </summary>
    private static string? ItemStyle ( VetoNavEntry entry )
        => StyleBuilder.Empty().AddLook("--veto-nav-menu", entry).Build();

    private bool IsActive ( VetoNavEntry entry ) => _tracker.IsCurrent(entry);

    private string? AriaCurrent ( VetoNavEntry entry ) => _tracker.AriaCurrent(entry);

    /// <summary>
    /// Groups are expanded unless explicitly collapsed, and a group holding the active entry
    /// cannot be collapsed by accident of navigation - it re-opens so the current page is
    /// always visible in the tree.
    /// </summary>
    private bool IsExpanded ( VetoNavEntry entry, string key )
        => ContainsActive(entry) || (_expanded.TryGetValue(entry.StateKey ?? key, out var open) ? open : !entry.Collapsed);

    private bool ContainsActive ( VetoNavEntry entry )
        => entry.Children.Any(child => IsActive(child) || ContainsActive(child));

    private void ToggleGroup ( VetoNavEntry entry, string key, IReadOnlyList<VetoNavEntry> siblings )
    {
        var open = !IsExpanded(entry, key);
        _expanded[entry.StateKey ?? key] = open;

        if (!open || !Accordion)
        {
            return;
        }

        var parent = key.Contains('.') ? key[..(key.LastIndexOf('.') + 1)] : string.Empty;

        for (var i = 0; i < siblings.Count; i++)
        {
            if (!ReferenceEquals(siblings[i], entry) && siblings[i].IsGroup)
            {
                _expanded[siblings[i].StateKey ?? $"{parent}{i}"] = false;
            }
        }
    }

    private string? EntryTestId ( VetoNavEntry entry ) =>
        TestId is null ? null : $"{TestId}-{entry.Slug}";

    /// <inheritdoc />
    public ValueTask DisposeAsync ()
    {
        _children.Close();
        return _tracker.DisposeAsync();
    }
}