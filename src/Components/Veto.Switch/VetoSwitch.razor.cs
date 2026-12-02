using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Veto.Components.Icon;
using Veto.Core;

namespace Veto.Components.Switch;

/// <summary>
/// A sliding on/off control, and - bound to a <see cref="bool"/>? with
/// <see cref="VetoToggleBase{TValue}.ThreeState"/> set - a three-state one that also carries an indeterminate
/// value for "not answered yet".
/// </summary>
/// <remarks>
/// <para>
/// <typeparamref name="TValue"/> must be <see cref="bool"/> or <see cref="bool"/>?;
/// anything else throws at first render rather than silently binding nothing. Three-state
/// needs <see cref="bool"/>?, because a <see cref="bool"/> has nowhere to put the third
/// state.
/// </para>
/// <para>
/// The two modes are deliberately different to assistive technology. A two-state switch is
/// an ARIA <c>switch</c>, which is only allowed to be on or off. A three-state one is an
/// ARIA <c>checkbox</c>, the only role whose <c>aria-checked</c> accepts <c>mixed</c>. The
/// visual treatment is the same either way; only the role and the announced state differ.
/// </para>
/// </remarks>
/// <typeparam name="TValue"><see cref="bool"/> for on/off, <see cref="bool"/>? for three-state.</typeparam>
/// <example>
/// <code>
/// &lt;VetoSwitch TValue="bool" Label="Notifications" @bind-Value="_enabled" /&gt;
/// &lt;VetoSwitch TValue="bool?" Label="Archived" ThreeState="true" @bind-Value="_archived" /&gt;
/// </code>
/// </example>
public partial class VetoSwitch<TValue> : VetoToggleBase<TValue>
{
    /// <inheritdoc />
    protected override string RootClass => "veto-switch";

    /// <summary>When true the thumb carries an icon for the current state.</summary>
    [Parameter]
    public bool ShowIcons { get; set; }

    /// <summary>Thumb icon shown in the on state when <see cref="ShowIcons"/> is set.</summary>
    [Parameter]
    public string? OnIcon { get; set; } = VetoIcons.Check;

    /// <summary>Thumb icon shown in the off state when <see cref="ShowIcons"/> is set.</summary>
    [Parameter]
    public string? OffIcon { get; set; } = VetoIcons.Close;

    /// <summary>Thumb icon shown in the indeterminate state when <see cref="ShowIcons"/> is set.</summary>
    [Parameter]
    public string? IndeterminateIcon { get; set; } = VetoIcons.Minus;

    private string? ThumbIcon => State switch
    {
        true => OnIcon,
        false => OffIcon,
        _ => IndeterminateIcon
    };

    // A two-state switch is an ARIA switch; only checkbox may report aria-checked="mixed".
    private string Role => ThreeState ? "checkbox" : "switch";

    private string AccessibleName => StateText;

    private Task AdvanceAsync () => ToggleAsync();

    private Task OnKeyDownAsync ( KeyboardEventArgs args ) => args.Key switch
    {
        // Space and Enter already activate a button natively. The arrows are the extra
        // affordance a switch is expected to have: they set a state outright rather than
        // cycling, so any state of a three-state switch is one keypress away.
        "ArrowRight" or "End" => SetStateAsync(true),
        "ArrowLeft" or "Home" => SetStateAsync(false),
        "ArrowUp" or "ArrowDown" when ThreeState => SetStateAsync(null),
        _ => Task.CompletedTask
    };
}
