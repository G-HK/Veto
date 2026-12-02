using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.RadioGroup;

/// <summary>One option of a <see cref="VetoRadioGroup{TValue}"/>. Renders nothing outside a group.</summary>
/// <typeparam name="TValue">The group's value type; inferred from the group.</typeparam>
public partial class VetoRadio<TValue> : VetoComponentBase
{
    /// <inheritdoc />
    protected override string RootClass => "veto-radio";

    [CascadingParameter]
    private VetoRadioGroup<TValue>? Group { get; set; }

    /// <summary>The value the group takes when this option is chosen.</summary>
    [Parameter, EditorRequired]
    public TValue Value { get; set; } = default!;

    /// <summary>The option's text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Markup for the option's label, in place of <see cref="Label"/>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Disables this option alone. A disabled group disables them all.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    private bool IsChecked => Group?.IsSelected(Value) ?? false;

    private bool IsDisabled => Disabled || (Group is not null && (Group.IsDisabled || Group.IsLockedByLimit(Value)));

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass()
            .AddClass(Modifier("checked"), IsChecked)
            .AddClass(Modifier("disabled"), IsDisabled);

    private Task SelectAsync () => Group?.SelectAsync(Value) ?? Task.CompletedTask;
}
