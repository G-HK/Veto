namespace Veto.Components.TextBox;

/// <summary>
/// A multiline text field bound to a string: <see cref="VetoTextBox{TValue}"/> with
/// <see cref="VetoTextBox{TValue}.Multiline"/> always on and <see cref="VetoTextBox{TValue}.AutoGrow"/>
/// on by default, so it grows with its content from <c>Rows</c> to <c>MaxRows</c> lines. Label,
/// helper text, counter, clear button, variants, sizes and validation are the text box's own.
/// </summary>
public class VetoTextArea : VetoTextBox<string?>
{
    /// <summary>Sets the textarea defaults; a parameter the caller passes still overrides them.</summary>
    public VetoTextArea ()
    {
        Multiline = true;
        AutoGrow = true;
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        // Multiline is what makes this a textarea, so a caller cannot switch it off.
        Multiline = true;
        base.OnParametersSet();
    }
}
