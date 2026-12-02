using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.Select;

/// <summary>
/// The field and list of a single-choice select, shared by <see cref="VetoSelect{TValue}"/>
/// (the value is the item) and <see cref="VetoKeyedSelect{TItem, TKey}"/> (the value is the item's key).
/// A derived control only says how an item maps to the value.
/// </summary>
/// <typeparam name="TItem">The type of each option.</typeparam>
/// <typeparam name="TValue">The bound value.</typeparam>
public abstract partial class VetoSingleSelectBase<TItem, TValue>
{
    /// <inheritdoc />
    protected override string RootClass => "veto-select";

    /// <summary>Markup for the chosen option in the closed field, in place of its text.</summary>
    [Parameter]
    public RenderFragment<TItem>? ValueTemplate { get; set; }

    /// <summary>
    /// The chosen option's text in the field, when it should differ from its text in the list -
    /// say a car's engine and power after its name. Defaults to <c>ItemText</c>.
    /// </summary>
    [Parameter]
    public Func<TItem, string>? ValueText { get; set; }

    /// <summary>The accent of the open field and the highlighted option.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    /// <summary>The chosen option, or default with nothing chosen or a value matching no option.</summary>
    protected abstract TItem? SelectedItem { get; }

    /// <inheritdoc />
    protected override bool CloseOnPick => true;

    /// <summary>The chosen option's text in the field, or null with nothing chosen.</summary>
    protected string? SelectedText
        => HasValue && SelectedItem is { } item ? ValueText?.Invoke(item) ?? TextOf(item) : null;

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass().AddClass(Modifier(Color.ToModifier()));

    private Task OnBoxClickAsync ()
    {
        if (!Searchable)
        {
            Toggle();
        }
        else if (!IsOpen)
        {
            Open();
        }

        return FocusAsync().AsTask();
    }
}