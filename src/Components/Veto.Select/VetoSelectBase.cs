using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Veto.Core;

namespace Veto.Components.Select;

/// <summary>
/// What <see cref="VetoSelect{TValue}"/> and <c>VetoMultiSelect</c> share: the options and how
/// they are labelled, searching, the open list, the active (highlighted) option and the whole
/// keyboard model of the WAI-ARIA combobox pattern. A derived control decides what picking an
/// option means and draws its own trigger.
/// </summary>
/// <typeparam name="TItem">The type of each option.</typeparam>
/// <typeparam name="TValue">The bound value: the item itself, or a list of items.</typeparam>
public abstract class VetoSelectBase<TItem, TValue> : VetoInputBase<TValue>, IAsyncDisposable
{
    private const int PageJump = 10;

    private readonly VetoSelectOptions<TItem> _declared;
    private IJSObjectReference? _module;
    private bool _reveal;
    private bool _shown;
    private string _typeAhead = string.Empty;
    private DateTime _typeAheadAt;

    /// <summary>Starts with no options written as children.</summary>
    protected VetoSelectBase () => _declared = new(OnDeclaredChanged);

    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    /// <summary>The options. <see cref="VetoSelectOption{TItem}"/> children follow them.</summary>
    [Parameter]
    public IEnumerable<TItem>? Items { get; set; }

    /// <summary><see cref="VetoSelectOption{TItem}"/> children: options written in markup, listed after <see cref="Items"/> in markup order.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>An option's text: shown in the list, matched by search and type-ahead. Defaults to <c>ToString()</c>.</summary>
    [Parameter]
    public Func<TItem, string>? ItemText { get; set; }

    /// <summary>Whether an option is disabled: shown, but cannot be picked or highlighted.</summary>
    [Parameter]
    public Func<TItem, bool>? ItemDisabled { get; set; }

    /// <summary>Markup for an option in the list, in place of its text.</summary>
    [Parameter]
    public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>A search box in the field that filters the options as the user types.</summary>
    [Parameter]
    public bool Searchable { get; set; }

    /// <summary>How search matches an option. Defaults to a case-insensitive "contains" on its text.</summary>
    [Parameter]
    public Func<TItem, string, bool>? Filter { get; set; }

    /// <summary>Shown in the list when a search matches nothing.</summary>
    [Parameter]
    public string NoResultsText { get; set; } = "No matches";

    /// <summary>The list's tallest height, as a CSS length, before it scrolls.</summary>
    [Parameter]
    public string MaxListHeight { get; set; } = "16rem";

    /// <summary>A button that clears the value while there is one.</summary>
    [Parameter]
    public bool Clearable { get; set; }

    /// <summary>The clear button's accessible name.</summary>
    [Parameter]
    public string ClearLabel { get; set; } = "Clear";

    /// <summary>
    /// Whether the field draws a border. Off, it keeps the border's space and paints it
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

    /// <summary>The field's background, as any CSS background - a colour, a gradient. Null keeps the variant's.</summary>
    [Parameter]
    public string? Background { get; set; }

    /// <summary>Raised after the bound value changes, with the new value.</summary>
    [Parameter]
    public EventCallback<TValue?> OnValueChanged { get; set; }

    /// <summary>Whether the list is open.</summary>
    protected bool IsOpen { get; private set; }

    /// <summary>The search text, or null when the user has not typed since the list last closed.</summary>
    protected string? Query { get; set; }

    /// <summary>The highlighted option's index in <see cref="Options"/>, or -1.</summary>
    protected int ActiveIndex { get; private set; } = -1;

    /// <summary>The options the list shows: every item, or those matching <see cref="Query"/>.</summary>
    protected IReadOnlyList<TItem> Options { get; private set; } = [];

    /// <summary>The listbox's id.</summary>
    protected string ListId => $"{ElementId}-list";

    /// <summary>The label's id.</summary>
    protected string LabelId => $"{ElementId}-label";

    /// <summary>The id of the option at <paramref name="index"/>, for <c>aria-activedescendant</c>.</summary>
    protected string OptionId ( int index ) => $"{ElementId}-option-{index}";

    /// <summary>The highlighted option's id, or null.</summary>
    protected string? ActiveId => IsOpen && ActiveIndex >= 0 ? OptionId(ActiveIndex) : null;

    /// <summary>Whether input is accepted.</summary>
    protected bool Locked => Disabled || ReadOnly;

    /// <summary>Whether there is a value to clear.</summary>
    protected abstract bool HasValue { get; }

    /// <summary>Whether <paramref name="item"/> is part of the value.</summary>
    protected internal abstract bool IsSelected ( TItem item );

    /// <summary>Applies a pick of <paramref name="item"/> to the value.</summary>
    protected abstract Task ApplyPickAsync ( TItem item );

    /// <summary>Empties the value.</summary>
    protected abstract TValue EmptyValue { get; }

    /// <summary>Whether picking an option closes the list - true for a single choice.</summary>
    protected abstract bool CloseOnPick { get; }

    /// <summary><see cref="Items"/>, then the <see cref="VetoSelectOption{TItem}"/> children.</summary>
    protected IEnumerable<TItem> AllItems => _declared.IsEmpty ? Items ?? [] : (Items ?? []).Concat(_declared.Values);

    /// <summary>The options written as children, cascaded to them.</summary>
    private protected VetoSelectOptions<TItem> DeclaredOptions => _declared;

    /// <summary>The id of the hidden element that holds the children's markers.</summary>
    protected string DeclaredOptionsId => $"{ElementId}-options";

    /// <summary>The text of an option: a child option's own <c>Text</c>, <see cref="ItemText"/>, or <c>ToString()</c>.</summary>
    protected internal string TextOf ( TItem item )
        => _declared.For(item)?.Text ?? ItemText?.Invoke(item) ?? item?.ToString() ?? string.Empty;

    /// <summary>Whether an option is disabled, by its own <c>Disabled</c> or by <see cref="ItemDisabled"/>.</summary>
    protected internal bool IsItemDisabled ( TItem item )
        => _declared.For(item)?.Disabled == true || (ItemDisabled?.Invoke(item) ?? false);

    /// <summary>Markup for an option's row: a child option's own content, then <see cref="ItemTemplate"/>. Null leaves its text.</summary>
    protected RenderFragment<TItem>? RowTemplate => _declared.IsEmpty ? ItemTemplate : RowContent;

    private RenderFragment RowContent ( TItem item )
        => _declared.For(item)?.ChildContent ?? ItemTemplate?.Invoke(item) ?? (builder => builder.AddContent(0, TextOf(item)));

    // A child option arrived, left or changed what it shows.
    private void OnDeclaredChanged ()
    {
        RefreshOptions();
        StateHasChanged();
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();
        RefreshOptions();
    }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass () =>
        base.StartCssClass()
            .AddClass(Modifier("open"), IsOpen)
            .AddClass(Modifier("searchable"), Searchable);

    /// <inheritdoc />
    /// <remarks>
    /// The border and background reach the shared field as custom properties. A custom colour
    /// goes into <c>--veto-select-border</c>, which beats the variant's; the invalid colour has
    /// its own property, which beats both, and focus uses the accent - so neither is hidden.
    /// </remarks>
    protected override StyleBuilder StartStyle () =>
        base.StartStyle()
            .AddStyle("--veto-select-border-style", BorderStyle.ToString().ToLowerInvariant(), BorderStyle != VetoBorderStyle.Solid)
            .AddStyle("--veto-select-border-width", VetoEffects.SafeColor(BorderWidth), BorderWidth is not null)
            .AddStyle("--veto-select-border", Bordered ? VetoEffects.SafeColor(BorderColor) : "transparent", !Bordered || BorderColor is not null)
            .AddStyle("--veto-select-border-hover", "transparent", !Bordered)
            .AddStyle("--veto-select-border-focus", "transparent", !Bordered)
            .AddStyle("--veto-select-background", VetoEffects.SafeColor(Background), Background is not null);

    private void RefreshOptions ()
    {
        var items = AllItems;
        var query = Searchable ? Query : null;

        Options = string.IsNullOrEmpty(query)
            ? items as IReadOnlyList<TItem> ?? items.ToList()
            : items.Where(item => Filter?.Invoke(item, query) ?? TextOf(item).Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToList();

        if (ActiveIndex >= Options.Count)
        {
            ActiveIndex = -1;
        }
    }

    /// <summary>Opens the list with the first selected option highlighted, or the first enabled one.</summary>
    protected void Open ( bool fromEnd = false )
    {
        if (Locked)
        {
            return;
        }

        IsOpen = true;
        RefreshOptions();

        var selected = IndexWhere(i => IsSelected(Options[i]) && !IsItemDisabled(Options[i]));
        Highlight(selected >= 0 ? selected : fromEnd ? LastEnabled() : FirstEnabled());
    }

    /// <summary>Closes the list and forgets the search.</summary>
    protected void Close ()
    {
        IsOpen = false;
        Query = null;
        ActiveIndex = -1;
        RefreshOptions();
    }

    /// <summary>Opens the list if it is closed, closes it if it is open.</summary>
    protected void Toggle ()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    /// <summary>The search box's input: filters and highlights the first match.</summary>
    protected void OnSearchInput ( ChangeEventArgs args )
    {
        Query = args.Value?.ToString() ?? string.Empty;

        IsOpen = true;
        RefreshOptions();
        Highlight(FirstEnabled());
    }

    /// <summary>Picks an option, as a click or Enter on it does.</summary>
    protected async Task PickAsync ( TItem item )
    {
        if (Locked || IsItemDisabled(item))
        {
            return;
        }

        var index = IndexWhere(i => EqualityComparer<TItem>.Default.Equals(Options[i], item));
        await ApplyPickAsync(item);

        if (CloseOnPick)
        {
            Close();
        }
        else
        {
            if (Searchable && !string.IsNullOrEmpty(Query))
            {
                Query = null;
                RefreshOptions();
                index = IndexWhere(i => EqualityComparer<TItem>.Default.Equals(Options[i], item));
            }

            Highlight(index);
        }

        await NotifyAsync();
        await FocusAsync();
    }

    /// <summary>Clears the value.</summary>
    protected async Task ClearAsync ()
    {
        if (Locked)
        {
            return;
        }

        CurrentValue = EmptyValue;
        Close();
        await NotifyAsync();
        await FocusAsync();
    }

    /// <summary>Raises <see cref="OnValueChanged"/>.</summary>
    protected Task NotifyAsync () =>
        OnValueChanged.HasDelegate
            ? OnValueChanged.InvokeAsync(CurrentValue)
            : Task.CompletedTask;

    /// <summary>The combobox's keyboard model, shared by the select-only trigger and the search box.</summary>
    protected async Task OnKeyDownAsync ( KeyboardEventArgs args )
    {
        if (Locked)
        {
            return;
        }

        if (!IsOpen)
        {
            switch (args.Key)
            {
                case "ArrowDown" or "Enter":
                case " " when !Searchable:
                    Open();
                    return;
                case "ArrowUp":
                    Open(fromEnd: true);
                    return;
                case "Home" when !Searchable:
                    Open();
                    Highlight(FirstEnabled());
                    return;
                case "End" when !Searchable:
                    Open();
                    Highlight(LastEnabled());
                    return;
                default:
                    if (!Searchable && IsPrintable(args))
                    {
                        Open();
                        TypeAhead(args.Key);
                    }

                    return;
            }
        }

        switch (args.Key)
        {
            case "ArrowDown":
                Move(1);
                break;
            case "ArrowUp" when args.AltKey:
                Close();
                break;
            case "ArrowUp":
                Move(-1);
                break;
            case "PageDown":
                Move(PageJump);
                break;
            case "PageUp":
                Move(-PageJump);
                break;
            case "Home" when !Searchable:
                Highlight(FirstEnabled());
                break;
            case "End" when !Searchable:
                Highlight(LastEnabled());
                break;
            case "Enter":
            case " " when !Searchable:
                if (ActiveIndex >= 0)
                {
                    await PickAsync(Options[ActiveIndex]);
                }
                else if (CloseOnPick)
                {
                    Close();
                }

                break;
            case "Escape" or "Tab":
                Close();
                break;
            default:
                if (!Searchable && IsPrintable(args))
                {
                    TypeAhead(args.Key);
                }

                break;
        }
    }

    private static bool IsPrintable ( KeyboardEventArgs args ) => args.Key.Length == 1 && !args.CtrlKey && !args.AltKey && !args.MetaKey;

    // Typing on a closed or open select-only list jumps to the next option starting with the
    // letters typed in the last half second, as a native select does - and, like one, the same
    // letter pressed again cycles through the options that start with it.
    private void TypeAhead ( string key )
    {
        var now = DateTime.UtcNow;
        _typeAhead = (now - _typeAheadAt).TotalMilliseconds < 500 ? _typeAhead + key : key;
        _typeAheadAt = now;

        var repeated = _typeAhead.All(c => char.ToLowerInvariant(c) == char.ToLowerInvariant(_typeAhead[0]));
        var search = repeated ? _typeAhead[..1] : _typeAhead;
        var count = Options.Count;
        var start = search.Length == 1 ? ActiveIndex + 1 : Math.Max(ActiveIndex, 0);

        for (var step = 0; step < count; step++)
        {
            var index = (start + step) % count;

            if (!IsItemDisabled(Options[index])
                && TextOf(Options[index]).StartsWith(search, StringComparison.CurrentCultureIgnoreCase))
            {
                Highlight(index);
                return;
            }
        }
    }

    private void Move ( int delta )
    {
        if (Options.Count == 0)
        {
            return;
        }

        // Step over disabled options; a page jump that overshoots settles on the last enabled one.
        var direction = Math.Sign(delta);
        var index = ActiveIndex < 0 ? (direction > 0 ? -1 : Options.Count) : ActiveIndex;
        var target = Math.Clamp(index + delta, 0, Options.Count - 1);

        while (target >= 0 && target < Options.Count && IsItemDisabled(Options[target]))
        {
            target += direction;
        }

        if (target >= 0 && target < Options.Count)
        {
            Highlight(target);
        }
        else if (Math.Abs(delta) > 1)
        {
            Highlight(direction > 0 ? LastEnabled() : FirstEnabled());
        }
    }

    private void Highlight ( int index )
    {
        ActiveIndex = index;
        _reveal = index >= 0;
    }

    private int FirstEnabled () => IndexWhere(i => !IsItemDisabled(Options[i]));

    private int LastEnabled ()
    {
        for (var i = Options.Count - 1; i >= 0; i--)
        {
            if (!IsItemDisabled(Options[i]))
            {
                return i;
            }
        }

        return -1;
    }

    private int IndexWhere ( Func<int, bool> predicate )
    {
        for (var i = 0; i < Options.Count; i++)
        {
            if (predicate(i))
            {
                return i;
            }
        }

        return -1;
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync ( bool firstRender )
    {
        if (_declared.TakeUnsorted() && await DeclaredOrderAsync() is { } ids && _declared.Sort(ids))
        {
            RefreshOptions();
            StateHasChanged();
        }

        var show = IsOpen && !_shown;
        _shown = IsOpen;
        var reveal = _reveal && ActiveId is not null;

        if (!show && !reveal)
        {
            return;
        }

        _reveal = false;

        try
        {
            _module ??= await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);

            // The list is a popover, hidden until shown: open scrolls the option only once it is visible.
            if (show)
            {
                await _module.InvokeVoidAsync("open", ListId, reveal ? ActiveId : null);
            }
            else
            {
                await _module.InvokeVoidAsync("reveal", ActiveId);
            }
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
        {
            // Prerendering or a dead page: the option is highlighted, just not scrolled to.
        }
    }

    private const string ModulePath = "./_content/Veto.Select/veto-select.js";

    // The children's markers in markup order, or null when the page cannot be asked.
    private async Task<string[]?> DeclaredOrderAsync ()
    {
        try
        {
            _module ??= await JS.InvokeAsync<IJSObjectReference>("import", ModulePath);
            return await _module.InvokeAsync<string[]>("idsInOrder", DeclaredOptionsId, $"[{VetoSelectOptions.MarkerAttribute}]");
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException or TaskCanceledException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync ()
    {
        _declared.Close();

        try
        {
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The page is gone.
        }

        Dispose(true);
        GC.SuppressFinalize(this);
    }
}