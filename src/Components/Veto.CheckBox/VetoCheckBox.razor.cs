using Microsoft.AspNetCore.Components;
using Veto.Components.Icon;
using Veto.Components.Switch;
using Veto.Core;

namespace Veto.Components.CheckBox;

/// <summary>
/// A check box bound to <see cref="bool"/>, or to <see cref="bool"/>? with
/// <c>ThreeState</c> for checked / unchecked / indeterminate (null) - the "some of these"
/// state of a select-all box.
/// </summary>
/// <remarks>
/// It shares <see cref="VetoToggleBase{TValue}"/> with <see cref="VetoSwitch{TValue}"/>: the
/// same states, cycle <c>Order</c>, state texts, <c>BeforeChange</c> veto and <c>Loading</c>,
/// in a square skin. It is always an ARIA <c>checkbox</c>, so <c>aria-checked</c> reports
/// <c>mixed</c> for indeterminate. Space toggles it, as on a native check box.
/// </remarks>
/// <typeparam name="TValue"><see cref="bool"/> for on/off, <see cref="bool"/>? for three-state.</typeparam>
public partial class VetoCheckBox<TValue> : VetoToggleBase<TValue>
{
    /// <inheritdoc />
    protected override string RootClass => "veto-checkbox";

    /// <summary>The mark shown when checked.</summary>
    [Parameter]
    public string? CheckedIcon { get; set; } = VetoIcons.Check;

    /// <summary>The mark shown when indeterminate.</summary>
    [Parameter]
    public string? IndeterminateIcon { get; set; } = VetoIcons.Minus;

    /// <summary>
    /// Whether the box draws a border. Off, it keeps the border's space and paints it
    /// transparent; focus still shows as a ring, and an invalid field still turns red.
    /// </summary>
    [Parameter]
    public bool Bordered { get; set; } = true;

    /// <summary>The border's line: solid, dashed, dotted or double.</summary>
    [Parameter]
    public VetoBorderStyle BorderStyle { get; set; } = VetoBorderStyle.Solid;

    /// <summary>The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win.</summary>
    [Parameter]
    public string? BorderColor { get; set; }

    /// <summary>The border's width, as a CSS length such as <c>2px</c>. Null keeps the default.</summary>
    [Parameter]
    public string? BorderWidth { get; set; }

    /// <summary>The box's background, as any CSS background - a colour, a gradient. Null keeps the variant's.</summary>
    [Parameter]
    public string? Background { get; set; }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass () =>
        base.StartCssClass()
            .AddClass(Modifier("borderless"), !Bordered)
            .AddClass(Modifier("border-color"), Bordered && BorderColor is not null)
            .AddClass(Modifier("background"), Background is not null);

    /// <inheritdoc />
    protected override StyleBuilder StartStyle () =>
        base.StartStyle()
            .AddStyle("--veto-checkbox-border-style", BorderStyle.ToString().ToLowerInvariant(), BorderStyle != VetoBorderStyle.Solid)
            .AddStyle("--veto-checkbox-border-width", VetoEffects.SafeColor(BorderWidth), BorderWidth is not null)
            .AddStyle("--veto-checkbox-border-color", VetoEffects.SafeColor(BorderColor), BorderColor is not null)
            .AddStyle("--veto-checkbox-background", VetoEffects.SafeColor(Background), Background is not null);

    private string? BoxIcon =>
        State switch
        {
            true => CheckedIcon,
            false => null,
            _ => ThreeState ? IndeterminateIcon : null
        };
}