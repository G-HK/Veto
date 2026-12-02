using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Veto.Core;

namespace Veto.Components.Select;

/// <summary>
/// Picks any number of values from a list, shown as removable chips in the field, with
/// select-all and optional search. Bound to an <see cref="IReadOnlyList{T}"/> of the items.
/// </summary>
/// <remarks>
/// <para>
/// It shares <see cref="VetoSelectBase{TItem, TValue}"/> with <see cref="VetoSelect{TValue}"/>, so
/// the keyboard model is the same - except that Enter and Space toggle the highlighted option and
/// the list stays open. Ctrl+A selects (or clears) every visible option, Backspace in an empty
/// field removes the last chip, and each chip has its own remove button.
/// </para>
/// <para>
/// Values keep the order they were picked in. Declare the bound field as
/// <c>IReadOnlyList&lt;T&gt;</c> so <c>@bind-Value</c> can assign it back.
/// </para>
/// </remarks>
/// <typeparam name="TItem">The type of each option.</typeparam>
public partial class VetoMultiSelect<TItem> : VetoSelectBase<TItem, IReadOnlyList<TItem>>
{
    /// <inheritdoc />
    protected override string RootClass => "veto-multi-select";

    /// <summary>Shows a "Select all" row at the top of the list, acting on the options in view.</summary>
    [Parameter]
    public bool ShowSelectAll { get; set; }

    /// <summary>The select-all row's text.</summary>
    [Parameter]
    public string SelectAllText { get; set; } = "Select all";

    /// <summary>The most options that may be chosen. Null for no limit; further options are refused once it is reached.</summary>
    [Parameter]
    public int? MaxSelected { get; set; }

    /// <summary>The most chips shown in the field; the rest collapse into a "+N" chip. Null shows them all.</summary>
    [Parameter]
    public int? MaxChips { get; set; }

    /// <summary>Markup for a chip, in place of its option's text.</summary>
    [Parameter]
    public RenderFragment<TItem>? ChipTemplate { get; set; }

    /// <summary>A chip's remove button's accessible name, given the option's text.</summary>
    [Parameter]
    public Func<string, string> RemoveLabel { get; set; } = text => $"Remove {text}";

    /// <summary>How the field announces the count, given it - e.g. "3 selected".</summary>
    [Parameter]
    public Func<int, string> CountText { get; set; } = count => $"{count} selected";

    /// <summary>The accent of the open field, the chips and the checks.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    private IReadOnlyList<TItem> Selected => CurrentValue ?? [];

    private bool AtLimit => MaxSelected is { } max && Selected.Count >= max;

    private IEnumerable<TItem> VisibleChips => MaxChips is { } max ? Selected.Take(max) : Selected;

    private int HiddenChips => MaxChips is { } max ? Math.Max(0, Selected.Count - max) : 0;

    private IEnumerable<TItem> SelectableInView => Options.Where(item => !IsItemDisabled(item));

    // Tri-state for the select-all row: everything in view, some of it, or none.
    private bool? AllInViewState
    {
        get
        {
            var inView = SelectableInView.ToList();

            if (inView.Count == 0)
            {
                return false;
            }

            var chosen = inView.Count(IsSelected);
            return chosen == inView.Count ? true : chosen == 0 ? false : null;
        }
    }

    /// <inheritdoc />
    protected override bool HasValue => Selected.Count > 0;

    /// <inheritdoc />
    protected override IReadOnlyList<TItem> EmptyValue => [];

    /// <inheritdoc />
    protected override bool CloseOnPick => false;

    /// <inheritdoc />
    protected internal override bool IsSelected ( TItem item )
        => Selected.Contains(item, EqualityComparer<TItem>.Default);

    /// <inheritdoc />
    protected override Task ApplyPickAsync ( TItem item )
    {
        if (IsSelected(item))
        {
            CurrentValue = Selected.Where(x => !EqualityComparer<TItem>.Default.Equals(x, item)).ToList();
        }
        else if (!AtLimit)
        {
            CurrentValue = [.. Selected, item];
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass()
            .AddClass(Modifier(Color.ToModifier()))
            .AddClass(Modifier("at-limit"), AtLimit);

    /// <summary>Removes one chosen option.</summary>
    public async Task RemoveAsync ( TItem item )
    {
        if (Locked || !IsSelected(item))
        {
            return;
        }

        await ApplyPickAsync(item);
        await NotifyAsync();
    }

    /// <summary>Selects every enabled option in view - or, when they are all chosen already, clears them.</summary>
    public async Task ToggleAllInViewAsync ()
    {
        if (Locked)
        {
            return;
        }

        var inView = SelectableInView.ToList();

        if (inView.All(IsSelected))
        {
            CurrentValue = Selected.Where(item => !inView.Contains(item, EqualityComparer<TItem>.Default)).ToList();
        }
        else
        {
            var added = inView.Where(item => !IsSelected(item));

            if (MaxSelected is { } max)
            {
                added = added.Take(Math.Max(0, max - Selected.Count));
            }

            CurrentValue = [.. Selected, .. added];
        }

        await NotifyAsync();
    }

    private async Task OnMultiKeyDownAsync ( KeyboardEventArgs args )
    {
        if (Locked)
        {
            return;
        }

        if (args.Key == "Backspace" && string.IsNullOrEmpty(Query) && Selected.Count > 0)
        {
            await RemoveAsync(Selected[^1]);
            return;
        }

        if (IsOpen && args.Key is "a" or "A" && (args.CtrlKey || args.MetaKey) && string.IsNullOrEmpty(Query))
        {
            await ToggleAllInViewAsync();
            return;
        }

        await OnKeyDownAsync(args);
    }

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
    protected override string? FormatValueAsString ( IReadOnlyList<TItem>? value )
        => value is null ? null : string.Join(", ", value.Select(TextOf));

    /// <inheritdoc />
    protected override bool TryParseValueFromString (
        string? value,
        [MaybeNullWhen( false )] out IReadOnlyList<TItem> result,
        [NotNullWhen( false )] out string? validationErrorMessage )
    {
        // A posted form sends one field per chosen option; a single joined string cannot be split
        // back reliably, so the list is only ever set through the component itself.
        result = null;
        validationErrorMessage = $"The {DisplayName ?? FieldIdentifier.FieldName} field cannot be parsed from text.";
        return false;
    }
}
