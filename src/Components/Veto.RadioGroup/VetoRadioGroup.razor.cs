using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Veto.Core;

namespace Veto.Components.RadioGroup;

/// <summary>
/// One choice out of several, generic over the value type. Options are <see cref="VetoRadio{TValue}"/>
/// children - each can carry markup of its own - or generated from <see cref="Items"/>, or both.
/// </summary>
/// <remarks>
/// The options are native radio inputs sharing one <c>name</c>, so the browser supplies the
/// keyboard model: one Tab stop for the group, arrow keys to move and select. The group is an
/// ARIA <c>radiogroup</c> named by its <c>Label</c>.
/// </remarks>
/// <typeparam name="TValue">The type of each option's value - an enum, a string, an id, a record.</typeparam>
/// <example>
/// <code>
/// &lt;VetoRadioGroup Label="Plan" @bind-Value="_plan"&gt;
///     &lt;VetoRadio Value="Plan.Free" Label="Free" /&gt;
///     &lt;VetoRadio Value="Plan.Pro" Label="Pro" /&gt;
/// &lt;/VetoRadioGroup&gt;
/// </code>
/// </example>
public partial class VetoRadioGroup<TValue> : VetoInputBase<TValue>
{
    /// <inheritdoc />
    protected override string RootClass => "veto-radio-group";

    /// <summary>The options, as <see cref="VetoRadio{TValue}"/> children. Rendered after any <see cref="Items"/>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Options generated from data, one radio per item.</summary>
    [Parameter]
    public IEnumerable<TValue>? Items { get; set; }

    /// <summary>The label of an <see cref="Items"/> option. Defaults to its <c>ToString()</c>.</summary>
    [Parameter]
    public Func<TValue, string>? ItemText { get; set; }

    /// <summary>Whether an <see cref="Items"/> option is disabled.</summary>
    [Parameter]
    public Func<TValue, bool>? ItemDisabled { get; set; }

    /// <summary>Options in a column (the default) or a wrapping row.</summary>
    [Parameter]
    public VetoOrientation Orientation { get; set; } = VetoOrientation.Vertical;

    /// <summary>The accent of the selected option.</summary>
    [Parameter]
    public VetoColor Color { get; set; } = VetoColor.Primary;

    /// <summary>
    /// Whether the radio circles draw a border. Off, it keeps the border's space and paints it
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

    /// <summary>The radio circles's background, as any CSS background - a colour, a gradient. Null keeps the variant's.</summary>
    [Parameter]
    public string? Background { get; set; }

    /// <summary>The accessible name when there is no <c>Label</c>.</summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <summary>Raised after the bound value changes, with the new value. Single choice only; see <see cref="ValuesChanged"/>.</summary>
    [Parameter]
    public EventCallback<TValue?> OnValueChanged { get; set; }

    /// <summary>
    /// Any number of options can be chosen: they render as check boxes in the group's style, the
    /// group becomes an ARIA <c>group</c>, and the choice binds through <c>@bind-Values</c>
    /// instead of <c>@bind-Value</c>.
    /// </summary>
    [Parameter]
    public bool Multiple { get; set; }

    /// <summary>The chosen options with <see cref="Multiple"/>, in the order they were chosen. Use <c>@bind-Values</c>.</summary>
    [Parameter]
    public IReadOnlyList<TValue>? Values { get; set; }

    /// <summary>Raised with the new list when <see cref="Values"/> changes.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<TValue>> ValuesChanged { get; set; }

    /// <summary>Identifies the bound list for validation. Set by <c>@bind-Values</c>.</summary>
    [Parameter]
    public Expression<Func<IReadOnlyList<TValue>>>? ValuesExpression { get; set; }

    /// <summary>With <see cref="Multiple"/>, the most options that can be chosen; the rest disable once it is reached. Null for no limit.</summary>
    [Parameter]
    public int? MaxSelected { get; set; }

    // InputBase insists on a ValueExpression; with Multiple nothing binds Value, so it gets this stand-in.
    private TValue _unbound = default!;

    private bool HasLabel => !string.IsNullOrWhiteSpace(Label);

    private string LabelId => $"{ElementId}-label";

    /// <summary>
    /// The <c>name</c> every option shares, which is what groups radios for the browser. Check
    /// boxes take the element id, since their stand-in <c>ValueExpression</c> names nothing real.
    /// </summary>
    internal string GroupName => !Multiple && NameAttributeValue is { Length: > 0 } name ? name : ElementId;

    internal bool IsSelected ( TValue value )
        => Multiple
            ? Values?.Contains(value) ?? false
            : EqualityComparer<TValue>.Default.Equals(CurrentValue, value);

    /// <summary>Whether <paramref name="value"/> is disabled because <see cref="MaxSelected"/> is reached and it is not chosen.</summary>
    internal bool IsLockedByLimit ( TValue value )
        => Multiple && MaxSelected is { } max && (Values?.Count ?? 0) >= max && !IsSelected(value);

    internal bool IsDisabled => Disabled;

    internal bool IsReadOnly => ReadOnly;

    private string TextOf ( TValue item ) => ItemText?.Invoke(item) ?? item?.ToString() ?? string.Empty;

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass()
            .AddClass(Modifier(Orientation.ToModifier()))
            .AddClass(Modifier(Color.ToModifier()));

    /// <inheritdoc />
    /// <remarks>
    /// The options read these as custom properties. A custom colour goes into
    /// <c>--veto-radio-border</c>, which beats the variant's; invalid has its own property, which
    /// beats both.
    /// </remarks>
    protected override StyleBuilder StartStyle ()
        => base.StartStyle()
            .AddStyle("--veto-radio-border-style", BorderStyle.ToString().ToLowerInvariant(), BorderStyle != VetoBorderStyle.Solid)
            .AddStyle("--veto-radio-border-width", VetoEffects.SafeColor(BorderWidth), BorderWidth is not null)
            .AddStyle("--veto-radio-border", Bordered ? VetoEffects.SafeColor(BorderColor) : "transparent", !Bordered || BorderColor is not null)
            .AddStyle("--veto-radio-border-hover", "transparent", !Bordered)
            .AddStyle("--veto-radio-fill", VetoEffects.SafeColor(Background), Background is not null);

    /// <inheritdoc />
    public override Task SetParametersAsync ( ParameterView parameters )
    {
        if (ValueExpression is null && parameters.TryGetValue<bool>(nameof(Multiple), out var multiple) && multiple)
        {
            ValueExpression = () => _unbound;
        }

        return base.SetParametersAsync(parameters);
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();

        // Validation messages and field-changed notifications belong to the bound list, not the stand-in.
        if (Multiple && ValuesExpression is not null)
        {
            FieldIdentifier = Microsoft.AspNetCore.Components.Forms.FieldIdentifier.Create(ValuesExpression);
        }
    }

    /// <summary>
    /// Selects <paramref name="value"/>, as if the user had chosen it. With <see cref="Multiple"/>
    /// it toggles the option instead.
    /// </summary>
    public async Task SelectAsync ( TValue value )
    {
        if (Disabled || ReadOnly)
        {
            return;
        }

        if (Multiple)
        {
            await ToggleAsync(value);
            return;
        }

        if (IsSelected(value))
        {
            return;
        }

        // CurrentValue runs InputBase's change pipeline: @bind-Value and the EditContext stay in step.
        CurrentValue = value;

        if (OnValueChanged.HasDelegate)
        {
            await OnValueChanged.InvokeAsync(CurrentValue);
        }
    }

    private async Task ToggleAsync ( TValue value )
    {
        if (IsLockedByLimit(value))
        {
            return;
        }

        var current = Values ?? [];
        // A plain List, so [MinLength] and friends can read its Count.
        IReadOnlyList<TValue> next = IsSelected(value)
            ? current.Where(v => !EqualityComparer<TValue>.Default.Equals(v, value)).ToList()
            : current.Append(value).ToList();

        // Shown at once, before the parent's re-render brings the bound list back.
        Values = next;
        await ValuesChanged.InvokeAsync(next);
        EditContext?.NotifyFieldChanged(FieldIdentifier);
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
