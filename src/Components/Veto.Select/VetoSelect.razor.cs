using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.Select;

/// <summary>
/// Picks one value from a list - a styled, keyboard-complete replacement for a native select,
/// generic over the value type, with optional search.
/// </summary>
/// <remarks>
/// <para>
/// It follows the WAI-ARIA combobox pattern. Without <c>Searchable</c> the trigger is a
/// select-only combobox: Arrow Down/Up, Enter and Space open the list; arrows, Home/End and
/// Page Up/Down move the highlight; typing letters jumps to the next option starting with them;
/// Enter or Space picks; Escape and Tab close. With <c>Searchable</c> the trigger is a text box
/// that filters the options as the user types. Focus stays on the trigger throughout and the
/// highlighted option is announced through <c>aria-activedescendant</c>.
/// </para>
/// <para>
/// The list is positioned under the field in CSS, like <c>VetoMenu</c>'s panel - so it does not
/// flip above a field near the bottom of the viewport, and an ancestor with
/// <c>overflow: hidden</c> clips it. Both are what <c>VetoPopover</c> is planned for.
/// </para>
/// </remarks>
/// <typeparam name="TValue">The type of the options and of the bound value.</typeparam>
public partial class VetoSelect<TValue> : VetoSelectBase<TValue, TValue>
{
    /// <inheritdoc />
    protected override string RootClass => "veto-select";

    /// <summary>Markup for the chosen value in the closed field, in place of its text.</summary>
    [Parameter]
    public RenderFragment<TValue>? ValueTemplate { get; set; }

    /// <summary>The accent of the open field and the highlighted option.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    /// <inheritdoc />
    protected override bool HasValue => CurrentValue is not null && !EqualityComparer<TValue>.Default.Equals(CurrentValue, default);

    /// <inheritdoc />
    protected override TValue EmptyValue => default!;

    /// <inheritdoc />
    protected override bool CloseOnPick => true;

    /// <summary>The chosen option's text, or null with nothing chosen.</summary>
    protected string? SelectedText => HasValue ? TextOf(CurrentValue!) : null;

    /// <inheritdoc />
    protected internal override bool IsSelected ( TValue item )
        => HasValue && EqualityComparer<TValue>.Default.Equals(item, CurrentValue);

    /// <inheritdoc />
    protected override Task ApplyPickAsync ( TValue item )
    {
        // CurrentValue runs InputBase's change pipeline: @bind-Value and the EditContext stay in step.
        CurrentValue = item;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass().AddClass(Modifier(Color.ToModifier()));

    private Task OnBoxClickAsync ()
    {
        if (Searchable)
        {
            if (!IsOpen)
            {
                Open();
            }
        }
        else
        {
            Toggle();
        }

        return FocusAsync().AsTask();
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString ( TValue? value )
        => value is null ? null : TextOf(value);

    /// <inheritdoc />
    protected override bool TryParseValueFromString (
        string? value,
        [MaybeNullWhen( false )] out TValue result,
        [NotNullWhen( false )] out string? validationErrorMessage )
    {
        // Text comes back only from a posted form; it names an option by its text.
        foreach (var item in Items ?? [])
        {
            if (string.Equals(TextOf(item), value, StringComparison.Ordinal))
            {
                result = item;
                validationErrorMessage = null;
                return true;
            }
        }

        result = default;
        validationErrorMessage = $"The {DisplayName ?? FieldIdentifier.FieldName} field is not one of the options.";
        return false;
    }
}
