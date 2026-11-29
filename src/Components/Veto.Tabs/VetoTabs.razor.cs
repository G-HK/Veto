using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Globalization;
using Veto.Core;

namespace Veto.Components.Tabs;

/// <summary>
/// A tab list and its panels. Each <see cref="VetoTab"/> child is a tab; the open one's content is
/// the panel. Follows the WAI-ARIA tabs pattern: one Tab stop for the whole list, the arrow keys
/// move between tabs, Home and End jump to the ends.
/// </summary>
/// <remarks>
/// Bind <see cref="ActiveKey"/> to follow or set the open tab - a key rather than an index, so it
/// keeps naming the same tab when tabs are added, removed or reordered. Panels are rendered
/// lazily by default: once a tab has been opened its panel stays alive while hidden, so its state
/// survives switching away. <see cref="PanelRendering"/> changes that.
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoTabs @bind-ActiveKey="_tab" Label="Account settings"&gt;
///     &lt;VetoTab Title="Profile"&gt;…&lt;/VetoTab&gt;
///     &lt;VetoTab Title="Billing"&gt;…&lt;/VetoTab&gt;
///     &lt;VetoTab Title="Danger zone" Disabled="true"&gt;…&lt;/VetoTab&gt;
/// &lt;/VetoTabs&gt;
/// </code>
/// </example>
public partial class VetoTabs : VetoComponentBase
{
    private readonly List<VetoTab> _tabs = [];
    private readonly Dictionary<VetoTab, ElementReference> _buttons = [];
    private readonly HashSet<string> _visited = [];
    private string? _active;
    private string? _lastActiveKeyParameter;

    /// <inheritdoc />
    protected override string RootClass => "veto-tabs";

    /// <summary>The <see cref="VetoTab"/> children.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// The open tab's key - its <c>Key</c>, or its <c>Title</c> when it has none. Bind it with
    /// <c>@bind-ActiveKey</c>. Null, unknown or disabled opens the first tab that is enabled.
    /// </summary>
    [Parameter]
    public string? ActiveKey { get; set; }

    /// <summary>Raised with the new key when the user opens another tab.</summary>
    [Parameter]
    public EventCallback<string?> ActiveKeyChanged { get; set; }

    /// <summary>
    /// How the tabs are drawn: <see cref="VetoVariant.Underlined"/> (a line under the open tab),
    /// <see cref="VetoVariant.Filled"/> or <see cref="VetoVariant.Soft"/> (pills), or
    /// <see cref="VetoVariant.Outlined"/> (folder tabs joined to the panel). Any other variant
    /// draws as Underlined.
    /// </summary>
    [Parameter]
    public VetoVariant Variant { get; set; } = VetoVariant.Underlined;

    /// <summary>A row of tabs above the panel, or a column of them beside it.</summary>
    [Parameter]
    public VetoOrientation Orientation { get; set; } = VetoOrientation.Horizontal;

    /// <summary>The colour of the open tab's marker.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    /// <summary>The size of the tabs.</summary>
    [Parameter]
    public VetoSize Size { get; set; } = VetoSize.Medium;

    /// <summary>Which panels exist: the visited ones (the default), only the open one, or all of them.</summary>
    [Parameter]
    public VetoTabsPanelRendering PanelRendering { get; set; } = VetoTabsPanelRendering.Lazy;

    /// <summary>
    /// When true an arrow key opens the tab it moves to. False only moves the focus, and Enter or
    /// Space opens it - better when opening a tab is slow, a fetch say.
    /// </summary>
    [Parameter]
    public bool ActivateOnFocus { get; set; } = true;

    /// <summary>The tab list's accessible name, when nothing on the page already names it.</summary>
    [Parameter]
    public string? Label { get; set; }

    private bool IsVertical => Orientation == VetoOrientation.Vertical;

    /// <summary>The open tab: the one ActiveKey names, else the first that is enabled.</summary>
    private VetoTab? ActiveTab =>
        _tabs.FirstOrDefault(tab => !tab.Disabled && KeyOf(tab) == _active) ?? _tabs.FirstOrDefault(tab => !tab.Disabled);

    internal void Register ( VetoTab tab )
    {
        _tabs.Add(tab);
        StateHasChanged();
    }

    internal void Unregister ( VetoTab tab )
    {
        _tabs.Remove(tab);
        _buttons.Remove(tab);
        StateHasChanged();
    }

    /// <summary>A tab's title, key, icon or disabled state changed.</summary>
    internal void Refresh () => StateHasChanged();

    private string KeyOf ( VetoTab tab ) =>
        tab.Key ?? tab.Title ?? _tabs.IndexOf(tab).ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();

        // Adopted only when the parent changes it, so a re-render that passes the old key again
        // does not undo a tab the user just opened.
        if (ActiveKey != _lastActiveKeyParameter)
        {
            _lastActiveKeyParameter = ActiveKey;
            _active = ActiveKey;
        }
    }

    private Task ActivateAsync ( VetoTab tab )
    {
        if (tab.Disabled || tab == ActiveTab)
        {
            return Task.CompletedTask;
        }

        _active = KeyOf(tab);
        _lastActiveKeyParameter = _active;
        return ActiveKeyChanged.InvokeAsync(_active);
    }

    private async Task OnKeyDownAsync ( KeyboardEventArgs e, VetoTab from )
    {
        var enabled = _tabs.Where(tab => !tab.Disabled).ToList();
        var at = enabled.IndexOf(from);

        if (at < 0)
        {
            return;
        }

        var previous = IsVertical ? "ArrowUp" : "ArrowLeft";
        var next = IsVertical ? "ArrowDown" : "ArrowRight";

        // Wraps, so holding an arrow cycles rather than stopping dead at the end.
        var target =
            e.Key == next ? enabled[(at + 1) % enabled.Count]
            : e.Key == previous ? enabled[(at - 1 + enabled.Count) % enabled.Count]
            : e.Key == "Home" ? enabled[0]
            : e.Key == "End" ? enabled[^1]
            : null;

        if (target is null)
        {
            return;
        }

        if (ActivateOnFocus)
        {
            await ActivateAsync(target);
        }

        if (_buttons.TryGetValue(target, out var button))
        {
            await button.FocusAsync();
        }
    }

    private string? Part ( string suffix ) => TestId is null ? null : $"{TestId}-{suffix}";

    private string TabId ( int index ) => $"{ElementId}-tab-{index}";

    private string PanelId ( int index ) => $"{ElementId}-panel-{index}";

    /// <summary>Whether a panel exists at all - open, or kept from an earlier visit.</summary>
    private bool RendersPanel ( string key, bool open )
    {
        if (open)
        {
            _visited.Add(key);
        }

        return open || PanelRendering switch
        {
            VetoTabsPanelRendering.Eager => true,
            VetoTabsPanelRendering.Lazy => _visited.Contains(key),
            _ => false
        };
    }

    private static string BadgeCss ( VetoTab tab, string element ) =>
        CssBuilder.Default(element)
            .AddClass($"veto-tabs__marker--{tab.BadgeColor.ToModifier()}")
            .ToString();

    private static string TabCss ( bool open ) =>
        CssBuilder.Default("veto-tabs__tab")
            .AddClass("veto-tabs__tab--active", open)
            .ToString();

    /// <inheritdoc />
    protected override CssBuilder StartCssClass () =>
        base.StartCssClass()
            .AddClass(Modifier(Variant switch
            {
                VetoVariant.Filled or VetoVariant.Soft or VetoVariant.Outlined => Variant.ToModifier(),
                _ => "underlined"
            }))
            .AddClass(Modifier(IsVertical ? "vertical" : "horizontal"))
            .AddClass(Modifier(Color.ToModifier()))
            .AddClass(Modifier(Size.ToModifier()));
}