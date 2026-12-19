using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Veto.Core;

namespace Veto.Components.Navigation;

/// <summary>
/// What <see cref="VetoNavItem"/> and <see cref="VetoNavGroup"/> share: a label, an icon, the
/// entry's own look, and registering with the menu, bar or group around it.
/// </summary>
/// <remarks>
/// A child draws nothing visible. It becomes a <see cref="VetoNavEntry"/> that the enclosing
/// <see cref="VetoNavMenu"/> or <see cref="VetoNavBar"/> draws as if it had come from
/// <c>Items</c> - which is what lets the bar draw it twice, inline and in its folded menu.
/// </remarks>
public abstract class VetoNavChild : ComponentBase, IDisposable
{
    private object? _reported;

    /// <summary>The level this child belongs to.</summary>
    [CascadingParameter]
    internal VetoNavChildren? Parent { get; set; }

    /// <summary>The text shown for the entry, and its accessible name.</summary>
    [Parameter, EditorRequired]
    public string Label { get; set; } = "";

    /// <summary>SVG markup for the entry's icon, normally a constant from <c>VetoIcons</c>.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>This entry's colour, as any CSS colour: its text, and its mark while it is current.</summary>
    [Parameter]
    public string? Color { get; set; }

    /// <summary>This entry's border colour, as any CSS colour. On its own it gives a 1px border.</summary>
    [Parameter]
    public string? BorderColor { get; set; }

    /// <summary>This entry's border width, as any CSS length. On its own it draws the border in the text colour.</summary>
    [Parameter]
    public string? BorderWidth { get; set; }

    /// <summary>This entry's border style.</summary>
    [Parameter]
    public VetoBorderStyle? BorderStyle { get; set; }

    /// <summary>This entry's corner radius, as any CSS length - <c>999px</c> for a pill.</summary>
    [Parameter]
    public string? Radius { get; set; }

    /// <summary>The id of the hidden marker that tells the host where this child sits.</summary>
    internal string MarkerId { get; } = VetoChildOrder.NewMarkerId();

    /// <summary>This child as an entry, read by the host each time it draws.</summary>
    internal abstract VetoNavEntry ToEntry ();

    /// <summary>The entry with this child's own fields filled in.</summary>
    private protected VetoNavEntry Entry () => new()
    {
        Label = Label,
        Icon = Icon,
        Color = Color,
        BorderColor = BorderColor,
        BorderWidth = BorderWidth,
        BorderStyle = BorderStyle,
        Radius = Radius,
        StateKey = MarkerId
    };

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        if (Parent is null)
        {
            throw new InvalidOperationException(
                $"{GetType().Name} must be placed inside a {nameof(VetoNavMenu)}, a {nameof(VetoNavBar)} or a {nameof(VetoNavGroup)}.");
        }

        Parent.Add(this);
    }

    /// <summary>
    /// Redraws the host only when something it shows has changed. Children and content are left
    /// out of the comparison: each is a fresh object on every render, and content reads the
    /// page's state when it is drawn anyway.
    /// </summary>
    protected override void OnParametersSet ()
    {
        var entry = ToEntry();
        var shown = (entry with { Children = [], Content = null }, entry.Content is null);

        if (!shown.Equals(_reported))
        {
            _reported = shown;
            Parent!.Changed();
        }
    }

    /// <summary>The hidden marker.</summary>
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "hidden", true);
        builder.AddAttribute(2, "id", MarkerId);
        builder.AddAttribute(3, VetoNavChildren.MarkerAttribute, true);
        builder.CloseElement();
    }

    /// <inheritdoc />
    public void Dispose ()
    {
        Parent?.Remove(this);
        GC.SuppressFinalize(this);
    }
}
