using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Navigation;

/// <summary>
/// A collapsible group of a <see cref="VetoNavMenu"/>, or a dropdown of a <see cref="VetoNavBar"/>,
/// written as a child. Its own children are its entries.
/// </summary>
/// <remarks>
/// Groups nest in <see cref="VetoNavMenu"/> as deep as data groups do. A group holding the
/// current page always opens. Its label is drawn by the host's <c>ItemTemplate</c>, if it has one.
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoNavGroup Label="Guides" Icon="@VetoIcons.Document"&gt;
///     &lt;VetoNavItem Href="/guides/install" Label="Install" /&gt;
///     &lt;VetoNavItem Href="/guides/config" Label="Configuration" /&gt;
/// &lt;/VetoNavGroup&gt;
/// </code>
/// </example>
public sealed class VetoNavGroup : VetoNavChild
{
    /// <summary>Starts the group closed. The reader can still open it, and a group holding the current page is always open.</summary>
    [Parameter]
    public bool Collapsed { get; set; }

    /// <summary>The group's entries: <see cref="VetoNavItem"/> and nested <see cref="VetoNavGroup"/> children.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>This group's entries.</summary>
    internal VetoNavChildren Children { get; private set; } = null!;

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        base.OnInitialized();
        Children = new VetoNavChildren(Parent!);
    }

    internal override VetoNavEntry ToEntry () => Entry() with
    {
        Collapsed = Collapsed,
        Children = Children.Entries()
    };

    /// <summary>The marker, then the entries, which register with this group.</summary>
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
        base.BuildRenderTree(builder);
        builder.OpenComponent<CascadingValue<VetoNavChildren>>(4);
        builder.AddComponentParameter(5, "Value", Children);
        builder.AddComponentParameter(6, "IsFixed", true);
        builder.AddComponentParameter(7, "ChildContent", ChildContent);
        builder.CloseComponent();
    }
}
