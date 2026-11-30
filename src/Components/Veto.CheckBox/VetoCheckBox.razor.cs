using Microsoft.AspNetCore.Components;
using Veto.Components.Icon;
using Veto.Components.Switch;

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

    private string? BoxIcon => State switch
    {
        true => CheckedIcon,
        false => null,
        _ => ThreeState ? IndeterminateIcon : null
    };
}
