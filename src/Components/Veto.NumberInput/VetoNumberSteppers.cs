namespace Veto.Components.NumberInput;

/// <summary>Where a <see cref="VetoNumberInput{TValue}"/> puts its stepper buttons.</summary>
public enum VetoNumberSteppers
{
    /// <summary>Decrease before the field, increase after it. The default.</summary>
    Split,

    /// <summary>Up and down stacked at the end of the field.</summary>
    Stacked,

    /// <summary>No buttons; the keyboard still steps.</summary>
    None
}
