using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Veto.Core;

namespace Veto.Components.NumberInput;

/// <summary>
/// A number field with stepper buttons, <see cref="Min"/>/<see cref="Max"/>/<see cref="Step"/>,
/// clamping and keyboard stepping, bound to any numeric type - <c>int</c>, <c>decimal</c>,
/// <c>double</c> and the rest - or its nullable form, where an empty field is null.
/// </summary>
/// <remarks>
/// <para>
/// It is an ARIA <c>spinbutton</c> on a text input rather than a native number input, so it
/// behaves the same in every browser: no scroll-wheel changes, no browser-drawn spinners, and
/// the typed text is parsed in the current culture. Arrow Up/Down step by <see cref="Step"/>,
/// Page Up/Down and Shift+arrows by <see cref="LargeStep"/>. The stepper buttons are not tab
/// stops, as the spinbutton pattern asks.
/// </para>
/// <para>
/// Typed text is committed on Enter or blur. With <see cref="Clamp"/> on (the default) a value
/// outside the range is pulled back inside it; with it off, it fails validation instead.
/// </para>
/// </remarks>
/// <typeparam name="TValue">A numeric type, or its nullable form.</typeparam>
public partial class VetoNumberInput<TValue> : VetoInputBase<TValue>
{
    private static readonly Type Underlying = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);
    private static readonly bool IsNullable = Nullable.GetUnderlyingType(typeof(TValue)) is not null;

    private static readonly HashSet<Type> NumericTypes =
    [
        typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(int), typeof(uint),
        typeof(long), typeof(ulong), typeof(float), typeof(double), typeof(decimal)
    ];

    private static readonly bool IsInteger = Underlying != typeof(float) && Underlying != typeof(double) && Underlying != typeof(decimal);

    // What is in the box but not yet committed, so a keyboard step starts from what the user sees.
    private string? _typed;

    /// <inheritdoc />
    protected override string RootClass => "veto-number-input";

    /// <summary>The smallest value. Null for no lower bound.</summary>
    [Parameter]
    public double? Min { get; set; }

    /// <summary>The largest value. Null for no upper bound.</summary>
    [Parameter]
    public double? Max { get; set; }

    /// <summary>How far one step moves - a stepper click or Arrow Up/Down.</summary>
    [Parameter]
    public double Step { get; set; } = 1;

    /// <summary>How far Page Up/Down and Shift+arrows move. Defaults to ten steps.</summary>
    [Parameter]
    public double? LargeStep { get; set; }

    /// <summary>
    /// Pull a typed value outside <see cref="Min"/>..<see cref="Max"/> back inside it. Off, an
    /// out-of-range value is rejected with a validation message instead. Steppers always stay
    /// inside the range.
    /// </summary>
    [Parameter]
    public bool Clamp { get; set; } = true;

    /// <summary>Round every committed value to the nearest step, counted from <see cref="Min"/> (or zero).</summary>
    [Parameter]
    public bool SnapToStep { get; set; }

    /// <summary>A .NET numeric format for the shown value, e.g. <c>N2</c> or <c>0.0</c>. Typed text is read back in the same culture.</summary>
    [Parameter]
    public string? Format { get; set; }

    /// <summary>The culture to show and read numbers in. Defaults to the current culture.</summary>
    [Parameter]
    public CultureInfo? Culture { get; set; }

    /// <summary>Where the stepper buttons go: either side of the field, stacked at its end, or none.</summary>
    [Parameter]
    public VetoNumberSteppers Steppers { get; set; } = VetoNumberSteppers.Split;

    /// <summary>Text inside the field before the number, such as a currency sign.</summary>
    [Parameter]
    public string? Prefix { get; set; }

    /// <summary>Text inside the field after the number, such as a unit.</summary>
    [Parameter]
    public string? Suffix { get; set; }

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

    /// <summary>The increase button's accessible name.</summary>
    [Parameter]
    public string IncreaseLabel { get; set; } = "Increase";

    /// <summary>The decrease button's accessible name.</summary>
    [Parameter]
    public string DecreaseLabel { get; set; } = "Decrease";

    /// <summary>Raised after the bound value changes, with the new value.</summary>
    [Parameter]
    public EventCallback<TValue?> OnValueChanged { get; set; }

    private CultureInfo EffectiveCulture => Culture ?? CultureInfo.CurrentCulture;

    private decimal? Current => ToDecimal(CurrentValue);

    private bool Locked => Disabled || ReadOnly;

    private bool CanDecrease => !Locked && (Min is null || Current is null || Current > (decimal)Min.Value);

    private bool CanIncrease => !Locked && (Max is null || Current is null || Current < (decimal)Max.Value);

    private string? ValueNow => Current?.ToString(CultureInfo.InvariantCulture);

    private string? MinText => Min?.ToString(CultureInfo.InvariantCulture);

    private string? MaxText => Max?.ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();

        if (!NumericTypes.Contains(Underlying))
        {
            throw new InvalidOperationException($"VetoNumberInput binds to a numeric type, but TValue was {typeof(TValue)}.");
        }

        if (Step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Step), Step, "Step must be greater than zero.");
        }

        if (Min > Max)
        {
            throw new ArgumentException($"Min ({Min}) is greater than Max ({Max}).", nameof(Min));
        }
    }

    /// <inheritdoc />
    protected override CssBuilder StartCssClass ()
        => base.StartCssClass()
            .AddClass(Modifier($"steppers-{Steppers.ToString().ToLowerInvariant()}"))
            .AddClass(Modifier("borderless"), !Bordered)
            .AddClass(Modifier("border-color"), Bordered && BorderColor is not null)
            .AddClass(Modifier("background"), Background is not null);

    /// <inheritdoc />
    protected override StyleBuilder StartStyle ()
        => base.StartStyle()
            .AddStyle("--veto-number-input-border-style", BorderStyle.ToString().ToLowerInvariant(), BorderStyle != VetoBorderStyle.Solid)
            .AddStyle("--veto-number-input-border-width", VetoEffects.SafeColor(BorderWidth), BorderWidth is not null)
            .AddStyle("--veto-number-input-border-color", VetoEffects.SafeColor(BorderColor), BorderColor is not null)
            .AddStyle("--veto-number-input-background", VetoEffects.SafeColor(Background), Background is not null);

    /// <summary>Moves the value one step up (positive <paramref name="steps"/>) or down, staying inside the range.</summary>
    public async Task StepAsync ( int steps, bool large = false )
    {
        if (Locked)
        {
            return;
        }

        var size = (decimal)(large ? LargeStep ?? Step * 10 : Step);
        var next = Snap(ClampToRange((Current ?? 0) + steps * size));

        await SetAsync(next);
    }

    private Task IncreaseAsync () => StepAsync(1);

    private Task DecreaseAsync () => StepAsync(-1);

    private void OnInput ( ChangeEventArgs args ) => _typed = args.Value?.ToString();

    // The input's @bind:set. CurrentValueAsString runs TryParseValueFromString below, which is
    // where parsing, clamping and snapping happen, so validation sees exactly one path.
    private async Task CommitAsync ( string? text )
    {
        _typed = null;
        var before = CurrentValue;
        CurrentValueAsString = text;

        if (OnValueChanged.HasDelegate && !EqualityComparer<TValue>.Default.Equals(before, CurrentValue))
        {
            await OnValueChanged.InvokeAsync(CurrentValue);
        }
    }

    private async Task OnKeyDownAsync ( KeyboardEventArgs args )
    {
        var steps = args.Key switch
        {
            "ArrowUp" => 1,
            "ArrowDown" => -1,
            "PageUp" => 1,
            "PageDown" => -1,
            _ => 0
        };

        if (steps == 0 || Locked)
        {
            return;
        }

        // Step from what is in the box, not from the last committed value.
        if (_typed is not null)
        {
            await CommitAsync(_typed);
        }

        await StepAsync(steps, large: args.ShiftKey || args.Key is "PageUp" or "PageDown");
    }

    private async Task SetAsync ( decimal value )
    {
        var typed = FromDecimal(value);

        if (EqualityComparer<TValue>.Default.Equals(typed, CurrentValue))
        {
            return;
        }

        CurrentValue = typed;

        if (OnValueChanged.HasDelegate)
        {
            await OnValueChanged.InvokeAsync(CurrentValue);
        }
    }

    private decimal ClampToRange ( decimal value )
    {
        if (Min is { } min && value < (decimal)min)
        {
            return (decimal)min;
        }

        return Max is { } max && value > (decimal)max ? (decimal)max : value;
    }

    private decimal Snap ( decimal value )
    {
        if (!SnapToStep)
        {
            return value;
        }

        var origin = (decimal)(Min ?? 0);
        var step = (decimal)Step;
        return ClampToRange(origin + Math.Round((value - origin) / step, MidpointRounding.AwayFromZero) * step);
    }

    private static decimal? ToDecimal ( TValue? value )
        => value is null ? null : Convert.ToDecimal(value, CultureInfo.InvariantCulture);

    // ponytail: arithmetic runs in decimal, so a double beyond ±7.9e28 cannot be stepped; widen to
    // a double path if anyone binds numbers that large.
    private static TValue FromDecimal ( decimal value )
    {
        if (IsInteger)
        {
            value = Math.Round(value, MidpointRounding.AwayFromZero);
        }

        return (TValue)Convert.ChangeType(value, Underlying, CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    protected override string? FormatValueAsString ( TValue? value )
        => value is IFormattable formattable
            ? formattable.ToString(Format, EffectiveCulture)
            : null;

    /// <inheritdoc />
    protected override bool TryParseValueFromString (
        string? value,
        [MaybeNullWhen( false )] out TValue result,
        [NotNullWhen( false )] out string? validationErrorMessage )
    {
        var field = DisplayName ?? FieldIdentifier.FieldName;
        var text = value?.Trim();

        if (string.IsNullOrEmpty(text))
        {
            result = default!;
            validationErrorMessage = IsNullable ? null : $"The {field} field needs a number.";
            return IsNullable;
        }

        // Strip the affixes in case the user typed them, then read in the field's culture.
        if (Prefix is not null && text.StartsWith(Prefix, StringComparison.Ordinal))
        {
            text = text[Prefix.Length..].Trim();
        }

        if (Suffix is not null && text.EndsWith(Suffix, StringComparison.Ordinal))
        {
            text = text[..^Suffix.Length].Trim();
        }

        if (!decimal.TryParse(text, NumberStyles.Number, EffectiveCulture, out var number))
        {
            result = default!;
            validationErrorMessage = $"The {field} field must be a number.";
            return false;
        }

        if (!Clamp && ClampToRange(number) != number)
        {
            result = default!;
            validationErrorMessage = (Min, Max) switch
            {
                ({ } min, { } max) => $"The {field} field must be between {min.ToString(EffectiveCulture)} and {max.ToString(EffectiveCulture)}.",
                ({ } min, null) => $"The {field} field must be at least {min.ToString(EffectiveCulture)}.",
                _ => $"The {field} field must be at most {Max!.Value.ToString(EffectiveCulture)}."
            };
            return false;
        }

        try
        {
            result = FromDecimal(Snap(ClampToRange(number)));
            validationErrorMessage = null;
            return true;
        }
        catch (OverflowException)
        {
            result = default!;
            validationErrorMessage = $"The {field} field is out of range for a {Underlying.Name}.";
            return false;
        }
    }
}
