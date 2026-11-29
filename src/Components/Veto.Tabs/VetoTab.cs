using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.Tabs;

/// <summary>
/// One tab of a <see cref="VetoTabs"/>: its title in the tab list, and its content as the panel.
/// </summary>
/// <remarks>
/// Draws nothing itself: it registers with the enclosing <see cref="VetoTabs"/>, which lays out
/// the tab list and decides which panels exist, so the roving focus, <c>aria-selected</c> and the
/// lazy rendering are worked out in one place.
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoTabs @bind-ActiveKey="_tab"&gt;
///     &lt;VetoTab Title="General"&gt;…&lt;/VetoTab&gt;
///     &lt;VetoTab Title="Billing" Icon="@VetoIcons.CreditCard"&gt;…&lt;/VetoTab&gt;
/// &lt;/VetoTabs&gt;
/// </code>
/// </example>
public class VetoTab : ComponentBase, IDisposable
{
    /// <summary>The tabs this tab belongs to.</summary>
    [CascadingParameter]
    private VetoTabs? Parent { get; set; }

    /// <summary>The text on the tab.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>
    /// What <c>ActiveKey</c> names this tab by. Defaults to <see cref="Title"/>; set it when titles
    /// repeat or are translated, so a bound key keeps meaning the same tab.
    /// </summary>
    [Parameter]
    public string? Key { get; set; }

    /// <summary>SVG markup drawn before the title, normally a constant from <c>VetoIcons</c>.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Greys the tab out and skips it, for the pointer and the arrow keys alike.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>
    /// The tab's own header markup, instead of <see cref="Title"/> and <see cref="Icon"/> - a
    /// second line, an avatar, anything. The tab around it - its role, its focus and its keys -
    /// stays the component's. Keep <see cref="Title"/> or <see cref="Key"/> set for ActiveKey.
    /// </summary>
    [Parameter]
    public RenderFragment? HeaderContent { get; set; }

    /// <summary>
    /// A count or short word after the title - unread messages, or a form's error count set
    /// from its OnInvalidSubmit. It is part of the tab's accessible name, so it is read out too.
    /// Null shows none.
    /// </summary>
    [Parameter]
    public string? Badge { get; set; }

    /// <summary>A small dot after the title, for "something here needs a look" without a number.</summary>
    [Parameter]
    public bool Dot { get; set; }

    /// <summary>What a screen reader hears for <see cref="Dot"/>, which is otherwise only seen.</summary>
    [Parameter]
    public string DotLabel { get; set; } = "needs attention";

    /// <summary>The colour of <see cref="Badge"/> and <see cref="Dot"/>.</summary>
    [Parameter]
    public VetoColor BadgeColor { get; set; } = VetoColor.Danger;

    /// <summary>The panel's content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// The parameters as of the last time the tabs were told about them. Compared rather than
    /// notified blindly: the tabs re-render their children, so an unconditional notification on
    /// every parameter set would re-render the tabs, which would set them again, for ever.
    /// ChildContent and HeaderContent are left out for the same reason - each is a new delegate
    /// on every render - and the tabs read them straight off this component when they draw the
    /// tab and the panel.
    /// </summary>
    private (string? Title, string? Key, string? Icon, bool Disabled, string? Badge, bool Dot, string DotLabel, VetoColor BadgeColor)? _reported;

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException($"{nameof(VetoTab)} must be placed inside a {nameof(VetoTabs)}.");
        }

        Parent.Register(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        var current = (Title, Key, Icon, Disabled, Badge, Dot, DotLabel, BadgeColor);

        if (_reported is not null && current != _reported)
        {
            Parent?.Refresh();
        }

        _reported = current;
    }

    /// <inheritdoc />
    public void Dispose ()
    {
        Parent?.Unregister(this);
        GC.SuppressFinalize(this);
    }

    /// <summary>Renders nothing: the tabs draw both the tab and the panel.</summary>
    protected override void BuildRenderTree ( Microsoft.AspNetCore.Components.Rendering.RenderTreeBuilder builder ) { }
}