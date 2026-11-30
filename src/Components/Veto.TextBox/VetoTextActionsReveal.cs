namespace Veto.Components.TextBox;

/// <summary>When a multiline field's copy and collapse buttons are shown.</summary>
public enum VetoTextActionsReveal
{
    /// <summary>Always visible. The default.</summary>
    Always,

    /// <summary>
    /// Only while the pointer is over the field or focus is inside it - so they also appear for
    /// the keyboard. On a touch screen, which has no hover, they stay visible.
    /// </summary>
    Hover
}
