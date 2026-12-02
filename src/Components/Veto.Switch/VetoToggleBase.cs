using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Veto.Core;

namespace Veto.Components.Switch;

/// <summary>
/// The state machine <see cref="VetoSwitch{TValue}"/> and <c>VetoCheckBox</c> share: a control
/// bound to <see cref="bool"/> for on/off, or to <see cref="bool"/>? with <see cref="ThreeState"/>
/// for off/on/indeterminate (null). It owns the cycle order, the state texts, the
/// <see cref="BeforeChange"/> veto and busy state, and the route through InputBase's change
/// pipeline; a derived control supplies only its markup, role and keys.
/// </summary>
/// <typeparam name="TValue"><see cref="bool"/> for on/off, <see cref="bool"/>? for three-state.</typeparam>
public abstract class VetoToggleBase<TValue> : VetoInputBase<TValue>
{
    private static readonly bool IsBool = typeof(TValue) == typeof(bool);
    private static readonly bool IsNullableBool = typeof(TValue) == typeof(bool?);

    /// <summary>
    /// When true the switch cycles through three states - off, on and indeterminate - instead
    /// of two. Requires <typeparamref name="TValue"/> to be <see cref="bool"/>?; the
    /// indeterminate state is <c>null</c>.
    /// </summary>
    [Parameter]
    public bool ThreeState { get; set; }

    /// <summary>The order a three-state switch walks its states in. Ignored when <see cref="ThreeState"/> is false.</summary>
    [Parameter]
    public VetoSwitchOrder Order { get; set; } = VetoSwitchOrder.OffOnIndeterminate;

    /// <summary>The accent the control takes when it is on.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    /// <summary>Which side of the control the label sits on.</summary>
    [Parameter]
    public VetoSwitchLabelPlacement LabelPlacement { get; set; } = VetoSwitchLabelPlacement.End;

    /// <summary>When true the current state's text is rendered beside the control.</summary>
    [Parameter]
    public bool ShowStateText { get; set; }

    /// <summary>
    /// Text for the on state. Used by <see cref="ShowStateText"/>, and as the accessible name
    /// when no <c>Label</c> is supplied.
    /// </summary>
    [Parameter]
    public string OnText { get; set; } = "On";

    /// <summary>Text for the off state.</summary>
    [Parameter]
    public string OffText { get; set; } = "Off";

    /// <summary>Text for the indeterminate state.</summary>
    [Parameter]
    public string IndeterminateText { get; set; } = "Indeterminate";

    /// <summary>
    /// Asked before every change, with the state the switch is about to take. Return false to
    /// keep the current state - after a confirmation the user declined, or a save that failed.
    /// While it runs the switch is busy: it ignores further input and shows a spinner in the
    /// thumb.
    /// </summary>
    [Parameter]
    public Func<bool?, Task<bool>>? BeforeChange { get; set; }

    /// <summary>
    /// Shows the busy state without a <see cref="BeforeChange"/> - for a switch whose value is
    /// being loaded or saved elsewhere. Input is ignored while it is set.
    /// </summary>
    [Parameter]
    public bool Loading { get; set; }

    private bool _busy;

    /// <summary>True while <see cref="BeforeChange"/> runs or <see cref="Loading"/> is set; input is ignored.</summary>
    protected bool IsBusy => _busy || Loading;

    /// <summary>Raised after the bound value changes, with the new value.</summary>
    [Parameter]
    public EventCallback<TValue?> OnValueChanged { get; set; }

    /// <summary>The current state: true for on, false for off, null for indeterminate.</summary>
    public bool? State => (object?)CurrentValue as bool?;

    /// <summary>The state as a modifier and <c>data-state</c> value: on, off or indeterminate.</summary>
    protected string StateName => State switch
    {
        true => "on",
        false => "off",
        _ => "indeterminate"
    };

    /// <summary>The text for the current state.</summary>
    protected string StateText => State switch
    {
        true => OnText,
        false => OffText,
        _ => IndeterminateText
    };

    /// <summary>The <c>aria-checked</c> value; <c>mixed</c> only for a three-state control.</summary>
    protected string AriaChecked => State switch
    {
        true => "true",
        false => "false",
        _ => ThreeState ? "mixed" : "false"
    };

    /// <summary>Whether a label was supplied.</summary>
    protected bool HasLabel => !string.IsNullOrWhiteSpace(Label);


    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();

        if (!IsBool && !IsNullableBool)
        {
            throw new InvalidOperationException(
                $"{GetType().Name.Split('`')[0]} binds to bool or bool? only, but TValue was {typeof(TValue)}.");
        }

        if (ThreeState && !IsNullableBool)
        {
            throw new InvalidOperationException(
                "ThreeState requires TValue to be bool?, because a bool has nowhere to hold the indeterminate state.");
        }
    }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass()
            .AddClass(Modifier(Color.ToModifier()))
            .AddClass(Modifier(StateName))
            .AddClass(Modifier("three-state"), ThreeState)
            .AddClass(Modifier("busy"), IsBusy)
            .AddClass(Modifier($"label-{LabelPlacement.ToString().ToLowerInvariant()}"));

    /// <summary>Moves to the next state, as if the user had activated the control.</summary>
    public Task ToggleAsync () => SetStateAsync(NextState(State));

    /// <summary>Sets the control to a given state, honouring <c>Disabled</c> and <c>ReadOnly</c>.</summary>
    /// <param name="state">True for on, false for off, null for indeterminate.</param>
    public async Task SetStateAsync ( bool? state )
    {
        if (Disabled || ReadOnly || IsBusy || state == State)
        {
            return;
        }

        if (BeforeChange is not null)
        {
            _busy = true;
            StateHasChanged();

            try
            {
                if (!await BeforeChange(state))
                {
                    return;
                }
            }
            finally
            {
                _busy = false;
            }
        }

        // CurrentValue runs InputBase's change pipeline, so @bind-Value, the EditContext and
        // field validation all stay in step - the same route VetoTextBox takes.
        CurrentValue = state is null ? default! : (TValue)(object)state.Value;

        if (OnValueChanged.HasDelegate)
        {
            await OnValueChanged.InvokeAsync(CurrentValue);
        }
    }

    /// <summary>The state after <paramref name="current"/> in the cycle <see cref="Order"/> describes.</summary>
    protected bool? NextState ( bool? current )
    {
        if (!ThreeState)
        {
            return current is not true;
        }

        return Order == VetoSwitchOrder.OffOnIndeterminate
            ? current switch { false => true, true => null, _ => false }
            : current switch { false => null, null => true, _ => false };
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString (
        string? value,
        [MaybeNullWhen( false )] out TValue result,
        [NotNullWhen( false )] out string? validationErrorMessage )
    {
        if (BindConverter.TryConvertTo<TValue>(value, CultureInfo.InvariantCulture, out var converted))
        {
            result = converted!;
            validationErrorMessage = null;
            return true;
        }

        result = default;
        validationErrorMessage = $"The {DisplayName ?? FieldIdentifier.FieldName} field is not valid.";
        return false;
    }
}
