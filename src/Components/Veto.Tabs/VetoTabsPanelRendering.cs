namespace Veto.Components.Tabs;

/// <summary>Which panels of a <see cref="VetoTabs"/> are rendered.</summary>
public enum VetoTabsPanelRendering
{
    /// <summary>
    /// A panel is rendered the first time its tab is opened, then kept - hidden - while another
    /// tab is open, so a half-filled form or a scroll position survives switching away and back.
    /// </summary>
    Lazy,

    /// <summary>Only the open panel exists. Switching away discards it and its state.</summary>
    Active,

    /// <summary>Every panel is rendered up front and hidden until its tab is opened.</summary>
    Eager
}
