using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Veto.Components.Select;

/// <summary>
/// One option of a <see cref="VetoSelect{TValue}"/>, <c>VetoMultiSelect</c> or
/// <see cref="VetoKeyedSelect{TItem, TKey}"/>, written in markup instead of <c>Items</c>: for a
/// short fixed list, a label from the page's localizer or fields, an option behind an <c>@if</c>,
/// or one option drawn its own way.
/// </summary>
/// <remarks>
/// It draws nothing but a hidden marker: it registers with the enclosing select, which lists it
/// after any <c>Items</c>, in markup order - one that an <c>@if</c> adds later still lands where
/// it is written. Search, type-ahead, the keyboard, chips and validation treat it like any item.
/// Its type comes from <see cref="Value"/>: set <c>TItem</c> only when a literal's type differs
/// from the select's, such as <c>Value="1"</c> in a select of <c>long</c>.
/// </remarks>
/// <typeparam name="TItem">The type of the select's options.</typeparam>
public sealed class VetoSelectOption<TItem> : ComponentBase, IDisposable
{
    private VetoSelectOptions<TItem>? _host;
    private (TItem Value, string? Text, bool Disabled, bool HasContent) _reported;

    [CascadingParameter]
    internal VetoSelectOptions? Host { get; set; }

    /// <summary>The option: what picking it gives the select.</summary>
    [Parameter, EditorRequired]
    public TItem Value { get; set; } = default!;

    /// <summary>Shown in the list and the field, matched by search and type-ahead. Defaults to the select's <c>ItemText</c>, then <c>ToString()</c>.</summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>Shown, but cannot be picked or highlighted.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>This option's row in the list, ahead of the select's <c>ItemTemplate</c>. The field and chips still show <see cref="Text"/>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>The id of the marker that tells the select where this option is written.</summary>
    internal string MarkerId { get; } = $"veto-option-{Guid.NewGuid():N}";

    private (TItem, string?, bool, bool) Shown => (Value, Text, Disabled, ChildContent is not null);

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        _host = Host as VetoSelectOptions<TItem> ?? throw new InvalidOperationException(Host is null
            ? "VetoSelectOption must be inside a VetoSelect, VetoMultiSelect or VetoKeyedSelect."
            : $"A VetoSelectOption of {typeof(TItem).Name} is inside a select of {Host.ItemType.Name}. Give it a {Host.ItemType.Name} Value, or set TItem=\"{Host.ItemType.Name}\".");

        _reported = Shown;
        _host.Add(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        // Only a change the select shows redraws it: content is a fresh delegate on every render.
        var shown = Shown;

        if (!shown.Equals(_reported))
        {
            _reported = shown;
            _host!.Changed();
        }
    }

    /// <inheritdoc />
    protected override void BuildRenderTree ( RenderTreeBuilder builder )
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "id", MarkerId);
        builder.AddAttribute(2, VetoSelectOptions.MarkerAttribute, true);
        builder.CloseElement();
    }

    /// <inheritdoc />
    public void Dispose () => _host?.Remove(this);
}

/// <summary>What an option finds above it, whatever its type, so a mismatch can name both types.</summary>
internal abstract class VetoSelectOptions
{
    internal const string MarkerAttribute = "data-veto-option";

    internal abstract Type ItemType { get; }
}

/// <summary>The <see cref="VetoSelectOption{TItem}"/> children of one select, in markup order.</summary>
internal sealed class VetoSelectOptions<TItem> ( Action changed ) : VetoSelectOptions
{
    private readonly List<VetoSelectOption<TItem>> _all = [];
    private Action? _changed = changed;
    private bool _rendered;
    private bool _unsorted;

    internal override Type ItemType => typeof(TItem);

    internal bool IsEmpty => _all.Count == 0;

    internal IEnumerable<TItem> Values => _all.Select(option => option.Value);

    // ponytail: a linear scan per lookup, fine for hand-written lists; a dictionary if hundreds appear.
    internal VetoSelectOption<TItem>? For ( TItem item )
    {
        foreach (var option in _all)
        {
            if (EqualityComparer<TItem>.Default.Equals(option.Value, item))
            {
                return option;
            }
        }

        return null;
    }

    internal void Add ( VetoSelectOption<TItem> option )
    {
        _all.Add(option);
        _unsorted |= _rendered;
        Changed();
    }

    internal void Remove ( VetoSelectOption<TItem> option )
    {
        if (_all.Remove(option))
        {
            Changed();
        }
    }

    internal void Changed () => _changed?.Invoke();

    /// <summary>Stops redrawing the select, which is going away.</summary>
    internal void Close () => _changed = null;

    /// <summary>
    /// Called after each render. True when an option registered after an earlier one - an
    /// <c>@if</c> turning true - and so sits at the end instead of where it is written.
    /// </summary>
    internal bool TakeUnsorted ()
    {
        _rendered = true;
        var unsorted = _unsorted;
        _unsorted = false;
        return unsorted;
    }

    /// <summary>Puts the options in the order of their markers' ids; true when that moved one.</summary>
    internal bool Sort ( string[] ids )
    {
        var sorted = _all.OrderBy(option => Array.IndexOf(ids, option.MarkerId)).ToList();

        if (sorted.SequenceEqual(_all))
        {
            return false;
        }

        _all.Clear();
        _all.AddRange(sorted);
        return true;
    }
}
