namespace Veto.Components.TextBox;

/// <summary>Which way the user may drag-resize a multiline field.</summary>
public enum VetoTextResize
{
    /// <summary>Taller or shorter only. The default.</summary>
    Vertical,

    /// <summary>No resize handle.</summary>
    None,

    /// <summary>Wider or narrower only.</summary>
    Horizontal,

    /// <summary>Either way.</summary>
    Both
}
