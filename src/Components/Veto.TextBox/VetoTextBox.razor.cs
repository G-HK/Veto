using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Veto.Core;

namespace Veto.Components.TextBox;

/// <summary>
/// A single-line text input with a label, helper text, and validation message.
/// This is the reference implementation of the Veto component contract - new
/// components should follow its shape (see <c>docs/Contributing.md</c>).
/// </summary>
/// <typeparam name="TValue">
/// The bound type. <see cref="string"/>, numeric types, <see cref="DateTime"/>,
/// <see cref="DateOnly"/>, <see cref="Guid"/>, enums and their nullable forms are
/// converted with Blazor's <see cref="BindConverter"/>.
/// </typeparam>
public partial class VetoTextBox<TValue> : VetoInputBase<TValue>, IAsyncDisposable
{
    /// <inheritdoc />
    protected override string RootClass => "veto-textbox";

    /// <summary>
    /// The input's <c>type</c> attribute: <c>text</c>, <c>email</c>, <c>password</c>,
    /// <c>search</c>, <c>tel</c>, <c>url</c>, or <c>number</c>.
    /// </summary>
    [Parameter]
    public string Type { get; set; } = "text";

    /// <summary>Renders a <c>&lt;textarea&gt;</c> instead of an <c>&lt;input&gt;</c>. <see cref="Type"/> is ignored.</summary>
    [Parameter]
    public bool Multiline { get; set; }

    /// <summary>
    /// The textarea's visible line count when <see cref="Multiline"/> is on - with
    /// <see cref="AutoGrow"/>, the height it starts at and never shrinks below.
    /// </summary>
    [Parameter]
    public int Rows { get; set; } = 3;

    /// <summary>
    /// With <see cref="Multiline"/>, the textarea grows with its content from <see cref="Rows"/>
    /// lines up to <see cref="MaxRows"/>, then scrolls. Uses CSS <c>field-sizing</c> where the
    /// browser has it, and measures on input where it does not.
    /// </summary>
    [Parameter]
    public bool AutoGrow { get; set; }

    /// <summary>With <see cref="AutoGrow"/>, the most lines it grows to before scrolling. Null grows without limit.</summary>
    [Parameter]
    public int? MaxRows { get; set; }

    /// <summary>Which way the user may drag-resize a multiline field. An auto-growing one has no handle.</summary>
    [Parameter]
    public VetoTextResize Resize { get; set; } = VetoTextResize.Vertical;

    /// <summary>
    /// With <see cref="Multiline"/>, a button that collapses the field to <see cref="CollapsedRows"/>
    /// lines and expands it again. While collapsed the text scrolls and the field cannot grow.
    /// </summary>
    [Parameter]
    public bool Collapsible { get; set; }

    /// <summary>Whether the field is collapsed. Two-way bindable with <c>@bind-Collapsed</c>.</summary>
    [Parameter]
    public bool Collapsed { get; set; }

    /// <summary>Raised when the collapse button changes <see cref="Collapsed"/>.</summary>
    [Parameter]
    public EventCallback<bool> CollapsedChanged { get; set; }

    /// <summary>How many lines a collapsed field shows.</summary>
    [Parameter]
    public int CollapsedRows { get; set; } = 2;

    /// <summary>The collapse button's accessible name while the field is expanded.</summary>
    [Parameter]
    public string CollapseLabel { get; set; } = "Collapse";

    /// <summary>The collapse button's accessible name while the field is collapsed.</summary>
    [Parameter]
    public string ExpandLabel { get; set; } = "Expand";

    /// <summary>With <see cref="Multiline"/>, a button that copies the text to the clipboard.</summary>
    [Parameter]
    public bool Copyable { get; set; }

    /// <summary>The copy button's accessible name.</summary>
    [Parameter]
    public string CopyLabel { get; set; } = "Copy to clipboard";

    /// <summary>The copy button's accessible name for a moment after a successful copy.</summary>
    [Parameter]
    public string CopiedLabel { get; set; } = "Copied";

    /// <summary>Raised after a copy, with whether the browser allowed it.</summary>
    [Parameter]
    public EventCallback<bool> OnCopied { get; set; }

    /// <summary>Which top corner the copy and collapse buttons sit in.</summary>
    [Parameter]
    public VetoTextCorner ActionsCorner { get; set; } = VetoTextCorner.TopEnd;

    /// <summary>
    /// Whether the field draws a border. Off, it keeps its padding and the border's space, and
    /// focus still shows as a ring; an invalid field still turns its border red.
    /// </summary>
    [Parameter]
    public bool Bordered { get; set; } = true;

    /// <summary>The border's line: solid, dashed, dotted or double.</summary>
    [Parameter]
    public VetoBorderStyle BorderStyle { get; set; } = VetoBorderStyle.Solid;

    /// <summary>The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win.</summary>
    [Parameter]
    public string? BorderColor { get; set; }

    /// <summary>The border's width, as a CSS length such as <c>2px</c>. Null keeps 1px.</summary>
    [Parameter]
    public string? BorderWidth { get; set; }

    /// <summary>The field's background, as any CSS background - a colour, a gradient. Null keeps the variant's.</summary>
    [Parameter]
    public string? Background { get; set; }

    /// <summary>Whether the copy and collapse buttons are always shown, or only on hover and focus.</summary>
    [Parameter]
    public VetoTextActionsReveal ActionsReveal { get; set; } = VetoTextActionsReveal.Always;

    /// <summary>How long collapsing and expanding slide, in milliseconds. 0 switches at once; reduced motion always does.</summary>
    [Parameter]
    public int CollapseDuration { get; set; } = 250;

    // The height before a collapse or expand, so the slide after the render knows where it starts.
    private double? _slideFrom;

    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    private bool _copied;

    private bool IsAutoGrow => Multiline && AutoGrow && !IsCollapsed;

    private bool IsCollapsed => Multiline && Collapsible && Collapsed;

    private int ActionCount => !Multiline ? 0 : (Copyable ? 1 : 0) + (Collapsible ? 1 : 0);

    /// <inheritdoc />
    protected override CssBuilder StartCssClass () =>
        base.StartCssClass()
            .AddClass(Modifier("multiline"), Multiline)
            .AddClass(Modifier("autogrow"), IsAutoGrow)
            .AddClass(Modifier("collapsed"), IsCollapsed)
            .AddClass(Modifier(ActionsCorner == VetoTextCorner.TopStart ? "actions-start" : "actions-end"), ActionCount > 0)
            .AddClass(Modifier("actions-hover"), ActionCount > 0 && ActionsReveal == VetoTextActionsReveal.Hover)
            .AddClass(Modifier("borderless"), !Bordered)
            .AddClass(Modifier("border-color"), Bordered && BorderColor is not null)
            .AddClass(Modifier("background"), Background is not null)
            .AddClass(Modifier("max-rows"), IsAutoGrow && MaxRows is not null)
            .AddClass(Modifier($"resize-{Resize.ToString().ToLowerInvariant()}"), Multiline && !IsAutoGrow);

    /// <inheritdoc />
    protected override StyleBuilder StartStyle () =>
        base.StartStyle()
            .AddStyle("--veto-textbox-rows", Rows.ToString(CultureInfo.InvariantCulture), IsAutoGrow)
            .AddStyle("--veto-textbox-max-rows", MaxRows?.ToString(CultureInfo.InvariantCulture), IsAutoGrow && MaxRows is not null)
            .AddStyle("--veto-textbox-collapsed-rows", CollapsedRows.ToString(CultureInfo.InvariantCulture), IsCollapsed)
            .AddStyle("--veto-textbox-actions", ActionCount.ToString(CultureInfo.InvariantCulture), ActionCount > 0)
            .AddStyle("--veto-textbox-border-style", BorderStyle.ToString().ToLowerInvariant(), BorderStyle != VetoBorderStyle.Solid)
            .AddStyle("--veto-textbox-border-width", VetoEffects.SafeColor(BorderWidth), BorderWidth is not null)
            .AddStyle("--veto-textbox-border-color", VetoEffects.SafeColor(BorderColor), BorderColor is not null)
            .AddStyle("--veto-textbox-background", VetoEffects.SafeColor(Background), Background is not null);

    private async Task ToggleCollapsedAsync ()
    {
        if (CollapseDuration > 0)
        {
            try
            {
                _slideFrom = await (await ModuleAsync()).InvokeAsync<double>("measure", InputElement);
            }
            catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
            {
                _slideFrom = null;
            }
        }

        Collapsed = !Collapsed;
        await CollapsedChanged.InvokeAsync(Collapsed);
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync ( bool firstRender )
    {
        if (_slideFrom is not { } from)
        {
            return;
        }

        _slideFrom = null;

        try
        {
            await (await ModuleAsync()).InvokeVoidAsync("slide", InputElement, from, CollapseDuration);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
        {
            // The field has switched state already; it just did not slide.
        }
    }

    private IJSObjectReference? _module;

    // Every caller wraps this in its own try/catch, where it knows what a failure should mean.
#pragma warning disable BL0016
    private async Task<IJSObjectReference> ModuleAsync () =>
        _module ??= await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Veto.TextBox/veto-textbox.js");
#pragma warning restore BL0016

    /// <inheritdoc />
    public async ValueTask DisposeAsync ()
    {
        try
        {
            if (_module is not null)
            {
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The page is gone, and the module with it.
        }

        // The renderer calls DisposeAsync instead of Dispose, so InputBase's cleanup runs from here.
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private async Task CopyAsync ()
    {
        var text = DisplayText;

        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        bool copied;

        try
        {
            copied = await (await ModuleAsync()).InvokeAsync<bool>("copyText", text);
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
        {
            copied = false;
        }

        if (OnCopied.HasDelegate)
        {
            await OnCopied.InvokeAsync(copied);
        }

        if (!copied)
        {
            return;
        }

        // Rendered now: this handler waits out the confirmation, so the render that follows the
        // event would come only after the flag is already false again.
        _copied = true;
        StateHasChanged();
        await Task.Delay(1500);
        _copied = false;
    }

    /// <summary>
    /// When true the bound value updates on every keystroke; when false (the default)
    /// it updates when the field loses focus, matching plain <c>@bind-Value</c>.
    /// </summary>
    [Parameter]
    public bool Immediate { get; set; }

    /// <summary>
    /// The format passed to <see cref="BindConverter"/> when converting the value to and
    /// from its string form, e.g. <c>yyyy-MM-dd</c> for a date.
    /// </summary>
    [Parameter]
    public string? Format { get; set; }

    /// <summary>Raised after the bound value changes, with the new value.</summary>
    [Parameter]
    public EventCallback<TValue?> OnValueChanged { get; set; }

    /// <summary>The input's <c>maxlength</c>: the most characters the browser lets the user type.</summary>
    [Parameter]
    public int? MaxLength { get; set; }

    /// <summary>Shows a character counter under the field: "length / MaxLength", or just the length without a <see cref="MaxLength"/>.</summary>
    [Parameter]
    public bool ShowCounter { get; set; }

    /// <summary>Shows a button that clears the field while it has a value and can be edited.</summary>
    [Parameter]
    public bool Clearable { get; set; }

    /// <summary>The clear button's accessible name.</summary>
    [Parameter]
    public string ClearLabel { get; set; } = "Clear";

    /// <summary>Text shown inside the field before the value, e.g. <c>$</c> or <c>https://</c>.</summary>
    [Parameter]
    public string? Prefix { get; set; }

    /// <summary>Text shown inside the field after the value, e.g. <c>kg</c> or <c>.com</c>.</summary>
    [Parameter]
    public string? Suffix { get; set; }

    // What is in the box right now. Differs from CurrentValueAsString while the user types
    // without Immediate, which is exactly when the counter and clear button still need it.
    private string? _typed;

    private string? DisplayText => _typed ?? CurrentValueAsString;

    private int TextLength => DisplayText?.Length ?? 0;

    private bool ShowClearButton => Clearable && !Disabled && !ReadOnly && !string.IsNullOrEmpty(DisplayText);

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();
        _typed = null;
    }

    private Task OnInputAsync ( ChangeEventArgs args )
    {
        _typed = args.Value?.ToString();
        return Immediate ? SetCurrentValueAsync(_typed) : Task.CompletedTask;
    }

    private Task OnChangeAsync ( ChangeEventArgs args )
    {
        _typed = null;
        return Immediate ? Task.CompletedTask : SetCurrentValueAsync(args.Value?.ToString());
    }

    private async Task ClearAsync ()
    {
        _typed = null;
        CurrentValue = default;

        if (OnValueChanged.HasDelegate)
        {
            await OnValueChanged.InvokeAsync(CurrentValue);
        }

        await FocusAsync();
    }

    private async Task SetCurrentValueAsync ( string? value )
    {
        // CurrentValueAsString runs InputBase's parse + validation pipeline and raises
        // ValueChanged, so @bind-Value and the EditContext both stay in sync.
        CurrentValueAsString = value;

        if (OnValueChanged.HasDelegate)
        {
            await OnValueChanged.InvokeAsync(CurrentValue);
        }
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString ( TValue? value ) =>
        Format is not null && value is IFormattable formattable
            ? formattable.ToString(Format, CultureInfo.InvariantCulture)
            : base.FormatValueAsString(value);

    /// <inheritdoc />
    protected override bool TryParseValueFromString (
        string? value,
        [MaybeNullWhen(false)] out TValue result,
        [NotNullWhen(false)] out string? validationErrorMessage )
    {
        var parsed = Format is null
            ? BindConverter.TryConvertTo<TValue>(value, CultureInfo.CurrentCulture, out var converted)
            : TryParseFormatted(value, Format, out converted);

        if (parsed)
        {
            result = converted!;
            validationErrorMessage = null;
            return true;
        }

        result = default;
        validationErrorMessage = $"The {DisplayName ?? FieldIdentifier.FieldName} field is not valid.";
        return false;
    }

    // BindConverter.TryConvertTo<T> has no format argument, so a date shown as "dd/MM/yyyy"
    // could be displayed but never read back. The date and time types have format-aware
    // overloads; everything else parses as before.
    private static bool TryParseFormatted ( string? value, string format, out TValue? result )
    {
        var type = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);
        var culture = CultureInfo.InvariantCulture;
        object? parsed;
        bool ok;

        if (type == typeof(DateTime))
        {
            ok = BindConverter.TryConvertToNullableDateTime(value, culture, format, out var v);
            parsed = v;
        }
        else if (type == typeof(DateTimeOffset))
        {
            ok = BindConverter.TryConvertToNullableDateTimeOffset(value, culture, format, out var v);
            parsed = v;
        }
        else if (type == typeof(DateOnly))
        {
            ok = BindConverter.TryConvertToNullableDateOnly(value, culture, format, out var v);
            parsed = v;
        }
        else if (type == typeof(TimeOnly))
        {
            ok = BindConverter.TryConvertToNullableTimeOnly(value, culture, format, out var v);
            parsed = v;
        }
        else
        {
            return BindConverter.TryConvertTo(value, culture, out result);
        }

        // An empty box is null: fine for DateTime?, a parse failure for DateTime.
        if (!ok || (parsed is null && type == typeof(TValue)))
        {
            result = default;
            return false;
        }

        result = (TValue?)parsed;
        return true;
    }
}