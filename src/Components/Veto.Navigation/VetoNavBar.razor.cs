using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Veto.Core;

namespace Veto.Components.Navigation;

/// <summary>
/// A horizontal navigation bar for an app bar: inline links on wide screens, folded into a menu
/// below a breakpoint. Takes the same <see cref="VetoNavEntry"/> list as <see cref="VetoNavMenu"/>,
/// so one list feeds the drawer, the bar and the footer - or the same <see cref="VetoNavItem"/>
/// and <see cref="VetoNavGroup"/> children.
/// </summary>
/// <remarks>
/// <para>
/// Built for a one-page site header as much as for links between pages. An entry linking to a
/// section of the current page - <c>/#services</c>, or <c>/nl#services</c> with a language
/// prefix - is marked <c>aria-current="true"</c> while that section is the one on screen; a link
/// to the page being shown gets <c>aria-current="page"</c>.
/// </para>
/// <para>
/// A group renders as a dropdown inline and as a labelled run of items in the collapsed menu.
/// One level of children is shown.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoNavBar Items="_nav" /&gt;
///
/// @code {
///     private readonly VetoNavEntry[] _nav =
///     [
///         new() { Label = "Home", Href = "/", MatchExact = true },
///         new() { Label = "Services", Href = "/#services" },
///         new() { Label = "Contact", Href = "/#contact" },
///         new() { Label = "Tools", Href = "/tools" }
///     ];
/// }
/// </code>
/// </example>
public partial class VetoNavBar : VetoComponentBase, IAsyncDisposable
{
    private VetoNavTracker _tracker = default!;
    private VetoNavChildren _children = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    /// <inheritdoc />
    protected override string RootClass => "veto-nav-bar";

    /// <summary>The entries to render. <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> children follow them.</summary>
    [Parameter]
    public IReadOnlyList<VetoNavEntry> Items { get; set; } = [];

    /// <summary>
    /// <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> entries, drawn after
    /// <see cref="Items"/> in markup order, and any other content, rendered after the links.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Replaces each entry's contents - icon, label and badge - inline, in the dropdowns and in
    /// the collapsed menu. The link around it, its href, its active state and
    /// <c>aria-current</c> stay the component's. <see cref="Underline"/> applies only to the
    /// default contents.
    /// </summary>
    [Parameter]
    public RenderFragment<VetoNavEntry>? ItemTemplate { get; set; }

    /// <summary>The bar's accessible name, which distinguishes it from other nav landmarks.</summary>
    [Parameter]
    public string Label { get; set; } = "Main";

    /// <summary>
    /// Below this screen width the links fold into a menu. <c>ExtraSmall</c> never folds them.
    /// </summary>
    [Parameter]
    public VetoBreakpoint CollapseBelow { get; set; } = VetoBreakpoint.Medium;

    /// <summary>The accessible name of the menu button shown below the breakpoint.</summary>
    [Parameter]
    public string MenuLabel { get; set; } = "Menu";

    /// <summary>
    /// How the current page or section is marked: <c>Text</c> colours it (the default),
    /// <c>Underlined</c> adds a line under it, <c>Filled</c> and <c>Soft</c> put it on a solid or
    /// tinted pill, <c>Outlined</c> rings it. <c>Ghost</c> and <c>Elevated</c> draw as <c>Text</c>.
    /// </summary>
    [Parameter]
    public VetoVariant Variant { get; set; } = VetoVariant.Text;

    /// <summary>The colour of that mark, and of the badges.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    /// <summary>The links' padding and text size.</summary>
    [Parameter]
    public VetoSize Size { get; set; } = VetoSize.Medium;

    /// <summary>The space between the links: any CSS length. Defaults to the theme's smallest step.</summary>
    [Parameter]
    public string? Gap { get; set; }

    /// <summary>
    /// The mark's colour as any CSS colour, for a colour the theme does not have. Wins over
    /// <see cref="Color"/>.
    /// </summary>
    [Parameter]
    public string? MarkColor { get; set; }

    /// <summary>
    /// The links' text colour, as any CSS colour - light text for a bar on a dark app bar, say.
    /// Defaults to the theme's muted text, darkening on hover.
    /// </summary>
    [Parameter]
    public string? TextColor { get; set; }

    /// <summary>Every link's border colour, as any CSS colour. On its own it gives a 1px border.</summary>
    [Parameter]
    public string? BorderColor { get; set; }

    /// <summary>
    /// Every link's border width, as any CSS length. On its own it draws the border in the text
    /// colour. No border by default.
    /// </summary>
    [Parameter]
    public string? BorderWidth { get; set; }

    /// <summary>Every link's border style.</summary>
    [Parameter]
    public VetoBorderStyle BorderStyle { get; set; } = VetoBorderStyle.Solid;

    /// <summary>Every link's corner radius, as any CSS length - <c>999px</c> for pills. Defaults to the theme's.</summary>
    [Parameter]
    public string? Radius { get; set; }

    /// <summary>
    /// The underline on each inline link: a thin line growing out from the middle of the label as
    /// it is hovered or focused, by default.
    /// </summary>
    [Parameter]
    public VetoUnderline Underline { get; set; } = VetoUnderline.Reveal;

    /// <summary>The underline's colour. Defaults to the theme's accent.</summary>
    [Parameter]
    public string? UnderlineColor { get; set; }

    /// <summary>
    /// How far below the top of the viewport, in pixels, a section's top has to pass before the
    /// link to it counts as current - the height of a fixed app bar, plus a little.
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

    private string? UnderlineClass => Underline.ToUnderlineClass();

    private string? UnderlineHostClass =>
        Underline == VetoUnderline.None ? null : "veto-underline-host";

    /// <summary><see cref="Items"/>, then the child entries.</summary>
    private IReadOnlyList<VetoNavEntry> Entries => _children.IsEmpty ? Items : [.. Items, .. _children.Entries()];

    /// <summary>An entry's own content, else the <see cref="ItemTemplate"/>; null for the default.</summary>
    private RenderFragment? CustomContent ( VetoNavEntry entry ) => entry.Content ?? ItemTemplate?.Invoke(entry);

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

    // The fold at the breakpoint, from Core's display utilities: CSS only, right on the first paint.
    private string? ListClass =>
        CollapseBelow == VetoBreakpoint.ExtraSmall ? null : $"veto-hide-below-{CollapseBelow.ToModifier()}";

    private string MenuClass =>
        CollapseBelow == VetoBreakpoint.ExtraSmall ? "veto-hide" : $"veto-hide-from-{CollapseBelow.ToModifier()}";

    /// <inheritdoc />
    protected override CssBuilder StartCssClass () =>
        base.StartCssClass()
            .AddClass(Modifier(Variant.ToModifier()))
            .AddClass(Modifier(Color.ToModifier()))
            .AddClass(Modifier(Size.ToModifier()));

    /// <inheritdoc />
    protected override StyleBuilder StartStyle () =>
        base.StartStyle()
            .AddStyle("--veto-underline-color", VetoEffects.SafeColor(UnderlineColor))
            .AddStyle("--veto-nav-bar-gap", VetoEffects.SafeColor(Gap))
            .AddLook("--veto-nav-bar", MarkColor, TextColor, BorderColor, BorderWidth, BorderStyle == VetoBorderStyle.Solid ? null : BorderStyle, Radius);

    /// <summary>
    /// An entry's own colour and border, as the same variables the bar sets - declared on the
    /// entry's link, they win over the bar's for that link alone.
    /// </summary>
    private static string? ItemStyle ( VetoNavEntry entry )
        => StyleBuilder.Empty().AddLook("--veto-nav-bar", entry).Build();

    /// <summary>An entry's own colour in the collapsed menu, whose rows have their own look.</summary>
    private static string? MenuItemStyle ( VetoNavEntry entry )
        => StyleBuilder.Empty().AddStyle("color", VetoEffects.SafeColor(entry.Color)).Build();

    private bool IsCurrent ( VetoNavEntry entry ) => _tracker.IsCurrent(entry);

    private string? AriaCurrent ( VetoNavEntry entry ) => _tracker.AriaCurrent(entry);

    private string? EntryTestId ( VetoNavEntry entry ) =>
        TestId is null ? null : $"{TestId}-{entry.Slug}";

    private string? MenuItemTestId ( VetoNavEntry entry ) =>
        TestId is null ? null : $"{TestId}-menu-{entry.Slug}";

    /// <inheritdoc />
    public ValueTask DisposeAsync ()
    {
        _children.Close();
        return _tracker.DisposeAsync();
    }
}