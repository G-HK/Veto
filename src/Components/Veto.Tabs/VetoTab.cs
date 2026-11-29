using Microsoft.AspNetCore.Components;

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

    /// <summary>The panel's content.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// The parameters as of the last time the tabs were told about them. Compared rather than
    /// notified blindly: the tabs re-render their children, so an unconditional notification on
    /// every parameter set would re-render the tabs, which would set them again, for ever.
    /// ChildContent is left out for the same reason - it is a new delegate on every render - and
    /// the tabs read it straight off this component when they draw the panel.
    /// </summary>
    private (string? Title, string? Key, string? Icon, bool Disabled)? _reported;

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
        var current = (Title, Key, Icon, Disabled);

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
