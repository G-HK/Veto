namespace Veto.Components.Icon;

/// <summary>
/// The built-in icon set. Each constant is the inner markup of a 24x24 SVG drawn with
/// <c>currentColor</c> strokes, so icons inherit their colour and size from context.
/// </summary>
/// <remarks>
/// Deliberately a small set of string constants rather than an icon font or a package
/// dependency: an app pays only for the icons it renders, and
/// <see cref="VetoIcon.Icon"/> accepts any SVG markup, so nothing here is a ceiling.
/// </remarks>
public static class VetoIcons
{
    /// <summary>Hamburger menu.</summary>
    public const string Menu = "<path d=\"M3 6h18M3 12h18M3 18h18\" />";

    /// <summary>Close / dismiss.</summary>
    public const string Close = "<path d=\"M18 6 6 18M6 6l12 12\" />";

    /// <summary>Chevron pointing down; rotate for the other directions.</summary>
    public const string ChevronDown = "<path d=\"m6 9 6 6 6-6\" />";

    /// <summary>Chevron pointing up.</summary>
    public const string ChevronUp = "<path d=\"m18 15-6-6-6 6\" />";

    /// <summary>Chevron pointing left.</summary>
    public const string ChevronLeft = "<path d=\"m15 18-6-6 6-6\" />";

    /// <summary>Chevron pointing right.</summary>
    public const string ChevronRight = "<path d=\"m9 18 6-6-6-6\" />";

    /// <summary>House.</summary>
    public const string Home =
        "<path d=\"M2.5 11 12 3l9.5 8\" /><path d=\"M16 5.5V3.5h2.5v4.2\" /><path d=\"M4.5 9.5V20a1 1 0 0 0 1 1h13" +
        "a1 1 0 0 0 1-1V9.5\" /><path d=\"M10 21v-5a1 1 0 0 1 1-1h2a1 1 0 0 1 1 1v5\" /><rect x=\"6.5\" y=\"11.5\" w" +
        "idth=\"2.5\" height=\"2.5\" rx=\".4\" stroke-width=\"1.4\" /><rect x=\"15\" y=\"11.5\" width=\"2.5\" height=\"2.5\" " +
        "rx=\".4\" stroke-width=\"1.4\" />";


    /// <summary>House 1.</summary>
    public const string Home1 = "<path d=\"M3 10.5 12 3l9 7.5\" /><path d=\"M5 9.5V21h14V9.5\" />";
    /// <summary>Magnifying glass.</summary>
    public const string Search =
        "<circle cx=\"10.5\" cy=\"10.5\" r=\"7.5\" /><path d=\"m16 16 5.5 5.5\" stroke-width=\"3\" /><path d=\"M7 8.5a4 " +
        "4 0 0 1 3-2.5\" stroke-width=\"1.4\" />";

    /// <summary>Gear.</summary>
    public const string Settings =
        "<path d=\"M19.42 10.37L21.91 10.63L21.91 13.37L19.42 13.63L18.40 16.10L19.97 18.04L18.04 19.97L16.10 " +
        "18.40L13.63 19.42L13.37 21.91L10.63 21.91L10.37 19.42L7.90 18.40L5.96 19.97L4.03 18.04L5.60 16.10L4." +
        "58 13.63L2.09 13.37L2.09 10.63L4.58 10.37L5.60 7.90L4.03 5.96L5.96 4.03L7.90 5.60L10.37 4.58L10.63 2" +
        ".09L13.37 2.09L13.63 4.58L16.10 5.60L18.04 4.03L19.97 5.96L18.40 7.90Z\" /><circle cx=\"12\" cy=\"12\" r=" +
        "\"3.2\" /><circle cx=\"12\" cy=\"12\" r=\"5.6\" stroke-width=\"1\" />";

    /// <summary>Person.</summary>
    public const string User =
        "<circle cx=\"12\" cy=\"7.5\" r=\"4.5\" /><path d=\"M3.5 21.5v-1a6 6 0 0 1 6-6h5a6 6 0 0 1 6 6v1\" /><path d=" +
        "\"m9.5 14.5 2.5 3.5 2.5-3.5\" />";

    /// <summary>Person 1.</summary>
    public const string User1 = "<circle cx=\"12\" cy=\"8\" r=\"4\" /><path d=\"M4 21a8 8 0 0 1 16 0\" />";
    /// <summary>Bell.</summary>
    public const string Bell =
        "<path d=\"M12 2.5v1.5\" /><path d=\"M6 10a6 6 0 0 1 12 0c0 4.5 1.3 6.3 2.5 7.5H3.5C4.7 16.3 6 14.5 6 10" +
        "Z\" /><path d=\"M2.5 17.5h19\" /><path d=\"M10 20.5a2.2 2.2 0 0 0 4 0\" /><path d=\"M9 7.5a3.5 3.5 0 0 0-1" +
        " 2.5\" stroke-width=\"1.4\" />";

    /// <summary>Sun.</summary>
    public const string Sun =
        "<circle cx=\"12\" cy=\"12\" r=\"4.5\" /><path d=\"M12 1.5v2.5M12 20v2.5M1.5 12H4M20 12h2.5M4.6 4.6l1.8 1.8M" +
        "17.6 17.6l1.8 1.8M4.6 19.4l1.8-1.8M17.6 6.4l1.8-1.8\" /><path d=\"M10 10.3a2.5 2.5 0 0 1 2-1\" stroke-w" +
        "idth=\"1.3\" />";

    /// <summary>Crescent moon.</summary>
    public const string Moon =
        "<path d=\"M20.5 14.5A8.5 8.5 0 1 1 9.5 3.5a6.8 6.8 0 0 0 11 11Z\" /><path d=\"M17 3v3M15.5 4.5h3M20.5 8" +
        ".5v2M19.5 9.5h2\" stroke-width=\"1.4\" /><path d=\"M7 14.5h.01M10 18h.01\" />";

    /// <summary>Monitor.</summary>
    public const string Monitor =
        "<rect x=\"2\" y=\"3\" width=\"20\" height=\"14\" rx=\"2\" /><path d=\"M2 13.5h20\" /><path d=\"M12 15.3h.01\" /><p" +
        "ath d=\"M9.5 17 9 20.5M14.5 17l.5 3.5M7 21h10\" />";

    /// <summary>Checkmark.</summary>
    public const string Check = "<path d=\"m4 12 5 5L20 6\" />";

    /// <summary>Plus.</summary>
    public const string Plus = "<path d=\"M12 5v14M5 12h14\" />";

    /// <summary>Minus.</summary>
    public const string Minus = "<path d=\"M5 12h14\" />";

    /// <summary>Pencil.</summary>
    public const string Edit =
        "<path d=\"M15.5 4.5 19.5 8.5 8.5 19.5 3 21l1.5-5.5Z\" /><path d=\"m13 7 4 4\" /><path d=\"M15.5 4.5 17 3a" +
        "2.1 2.1 0 0 1 3 0l1 1a2.1 2.1 0 0 1 0 3L19.5 8.5\" /><path d=\"m4.5 15.5 4 4\" stroke-width=\"1.3\" />";

    /// <summary>Waste basket.</summary>
    public const string Trash =
        "<path d=\"M3 6h18\" /><path d=\"M8.5 6V4a1.5 1.5 0 0 1 1.5-1.5h4A1.5 1.5 0 0 1 15.5 4v2\" /><path d=\"m5 " +
        "6 1 14.2a1.5 1.5 0 0 0 1.5 1.3h9a1.5 1.5 0 0 0 1.5-1.3L19 6\" /><path d=\"M10 10.5v7M14 10.5v7\" />";

    /// <summary>Two overlapping sheets.</summary>
    public const string Copy =
        "<rect x=\"8.5\" y=\"8.5\" width=\"13\" height=\"13\" rx=\"2\" /><path d=\"M5 15.5H4A1.5 1.5 0 0 1 2.5 14V4A1.5 " +
        "1.5 0 0 1 4 2.5h10A1.5 1.5 0 0 1 15.5 4v1\" /><path d=\"M11.5 12.5h7M11.5 15h7M11.5 17.5h4.5\" stroke-w" +
        "idth=\"1.3\" />";

    /// <summary>Information.</summary>
    public const string Info = "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M12 11v6M12 7.5v.5\" />";

    /// <summary>Exclamation in a triangle.</summary>
    public const string Warning = "<path d=\"M12 3 2.5 20h19L12 3Z\" /><path d=\"M12 10v4M12 17.5v.5\" />";

    /// <summary>Cross in a circle.</summary>
    public const string Error = "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"m15 9-6 6M9 9l6 6\" />";

    /// <summary>Checkmark in a circle.</summary>
    public const string Success = "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"m8 12 3 3 5-6\" />";

    /// <summary>Document.</summary>
    public const string Document =
        "<path d=\"M14 2.5H6.5A1.5 1.5 0 0 0 5 4v16a1.5 1.5 0 0 0 1.5 1.5h11A1.5 1.5 0 0 0 19 20V7.5Z\" /><path" +
        " d=\"M14 2.5v5h5\" /><path d=\"M8.5 11.5h7M8.5 14.5h7M8.5 17.5h4.5\" stroke-width=\"1.5\" /><path d=\"M8.5 " +
        "8h2.5\" stroke-width=\"1.5\" />";

    /// <summary>Folder.</summary>
    public const string Folder =
        "<path d=\"M2.5 6A1.5 1.5 0 0 1 4 4.5h5l2 2.5h9a1.5 1.5 0 0 1 1.5 1.5V18a1.5 1.5 0 0 1-1.5 1.5H4A1.5 1" +
        ".5 0 0 1 2.5 18Z\" /><path d=\"M2.5 10h19\" stroke-width=\"1.4\" /><path d=\"M10 13.5h4\" stroke-width=\"1.4" +
        "\" />";

    /// <summary>Grid of four squares.</summary>
    public const string Grid = "<rect x=\"3\" y=\"3\" width=\"7\" height=\"7\" rx=\"1\" />" +
        "<rect x=\"14\" y=\"3\" width=\"7\" height=\"7\" rx=\"1\" />" +
        "<rect x=\"3\" y=\"14\" width=\"7\" height=\"7\" rx=\"1\" />" +
        "<rect x=\"14\" y=\"14\" width=\"7\" height=\"7\" rx=\"1\" />";

    /// <summary>Sidebar panel.</summary>
    public const string Sidebar = "<rect x=\"3\" y=\"4\" width=\"18\" height=\"16\" rx=\"2\" /><path d=\"M9 4v16\" />";

    /// <summary>Six dots, the conventional drag handle.</summary>
    public const string DragHandle = "<circle cx=\"9\" cy=\"6\" r=\"1.5\" /><circle cx=\"15\" cy=\"6\" r=\"1.5\" />" +
        "<circle cx=\"9\" cy=\"12\" r=\"1.5\" /><circle cx=\"15\" cy=\"12\" r=\"1.5\" />" +
        "<circle cx=\"9\" cy=\"18\" r=\"1.5\" /><circle cx=\"15\" cy=\"18\" r=\"1.5\" />";

    /// <summary>Arrow leaving a box.</summary>
    public const string ExternalLink = "<path d=\"M14 4h6v6\" /><path d=\"m20 4-8 8\" />" +
        "<path d=\"M18 14v6H4V6h6\" />";

    /// <summary>Terminal prompt.</summary>
    public const string Terminal =
        "<rect x=\"2\" y=\"3.5\" width=\"20\" height=\"17\" rx=\"2\" /><path d=\"M2 7.5h20\" /><path d=\"M5 5.5h.01M7.5 5." +
        "5h.01\" /><path d=\"m6.5 11 3 2.5-3 2.5M12 16.5h5\" />";

    /// <summary>Paint palette.</summary>
    public const string Palette =
        "<path d=\"M12 2.5a9.5 9.5 0 0 0 0 19c1.4 0 2-.8 2-1.8 0-.6-.3-1-.6-1.4-.3-.4-.6-.8-.6-1.4 0-1 .8-1.9 " +
        "1.9-1.9h2.3a4.5 4.5 0 0 0 4.5-4.5C21.5 6.1 17.2 2.5 12 2.5Z\" /><circle cx=\"7.5\" cy=\"11\" r=\"1.4\" /><c" +
        "ircle cx=\"10\" cy=\"7\" r=\"1.4\" /><circle cx=\"15\" cy=\"7\" r=\"1.4\" /><circle cx=\"7.5\" cy=\"15.5\" r=\"1.4\" f" +
        "ill=\"currentColor\" stroke=\"none\" />";

    /// <summary>Five-pointed star - the default rating icon.</summary>
    public const string Star = "<path d=\"m12 3 2.7 5.6 6.1.9-4.4 4.3 1 6.1-5.4-2.9-5.4 2.9 1-6.1L3.2 9.5l6.1-.9Z\" />";

    /// <summary>Heart.</summary>
    public const string Heart =
        "<path d=\"M12 20.5S2.5 15 2.5 8.5A5 5 0 0 1 12 6a5 5 0 0 1 9.5 2.5C21.5 15 12 20.5 12 20.5Z\" /><path " +
        "d=\"M6 8.3a2.3 2.3 0 0 1 1.9-1.8\" stroke-width=\"1.4\" />";

    /// <summary>Circle, for a rating that counts plain pips.</summary>
    public const string Circle = "<circle cx=\"12\" cy=\"12\" r=\"8\" />";

    /// <summary>Lightning bolt.</summary>
    public const string Bolt =
        "<path d=\"M13.5 2 4 13.5h7l-1 8.5 9.5-11.5h-7Z\" /><path d=\"M12.5 7 9 11.5\" stroke-width=\"1.3\" />";

    /// <summary>Flame - hot, trending, streak.</summary>
    public const string Flame =
        "<path d=\"M12 22c4.1 0 7-2.8 7-6.8 0-3.6-2.4-6-3.9-8.8-.5 1.7-1.4 3-2.6 3.6C12.8 6.6 11 3.7 8.5 2c.3 " +
        "3.2-1.6 5.6-3 8-.8 1.4-1.5 3-1.5 5.2C4 19.2 7.9 22 12 22Z\" /><path d=\"M12 22c-1.9 0-3.2-1.3-3.2-3.1 " +
        "0-2 1.7-3 2.4-5.2 1.4 1 2 2.2 2.2 3.4.6-.4 1.1-1 1.3-1.8.8 1 1.5 2.1 1.5 3.6 0 1.8-1.4 3.1-3.2 3.1Z\"" +
        " />";

    /// <summary>Two sparkles - new, magic, AI.</summary>
    public const string Sparkles =
        "<path d=\"M10 3.5 11.6 8.4 16.5 10l-4.9 1.6L10 16.5l-1.6-4.9L3.5 10l4.9-1.6Z\" /><path d=\"M18.5 13.5l." +
        "9 2.6 2.6.9-2.6.9-.9 2.6-.9-2.6-2.6-.9 2.6-.9Z\" stroke-width=\"1.5\" /><path d=\"M18.5 2.5v3M17 4h3M4.5" +
        " 18v2.5M3.25 19.25h2.5\" stroke-width=\"1.5\" />";

    /// <summary>Bold "B" - a text-editor toolbar staple.</summary>
    public const string Bold = "<path d=\"M7 4h6a4 4 0 0 1 0 8H7Z\" /><path d=\"M7 12h7a4 4 0 0 1 0 8H7Z\" />";

    /// <summary>Italic.</summary>
    public const string Italic = "<path d=\"M14 4h-4M14 20h-4M15 4 9 20\" />";

    /// <summary>Underline.</summary>
    public const string Underline = "<path d=\"M7 4v7a5 5 0 0 0 10 0V4\" /><path d=\"M5 20h14\" />";

    /// <summary>Text aligned to the left.</summary>
    public const string AlignLeft = "<path d=\"M4 6h16M4 12h10M4 18h13\" />";

    /// <summary>Text centred.</summary>
    public const string AlignCenter = "<path d=\"M4 6h16M7 12h10M6 18h12\" />";

    /// <summary>Text aligned to the right.</summary>
    public const string AlignRight = "<path d=\"M4 6h16M10 12h10M7 18h13\" />";

    /// <summary>Text justified.</summary>
    public const string AlignJustify = "<path d=\"M4 6h16M4 12h16M4 18h16\" />";

    /// <summary>Chain link.</summary>
    public const string Link = "<path d=\"M10 13a5 5 0 0 0 7 0l2-2a5 5 0 0 0-7-7l-1 1\" />" +
        "<path d=\"M14 11a5 5 0 0 0-7 0l-2 2a5 5 0 0 0 7 7l1-1\" />";

    /// <summary>Undo arrow.</summary>
    public const string Undo = "<path d=\"M9 14 4 9l5-5\" /><path d=\"M4 9h10a6 6 0 0 1 0 12h-3\" />";

    /// <summary>Redo arrow.</summary>
    public const string Redo = "<path d=\"m15 14 5-5-5-5\" /><path d=\"M20 9H10a6 6 0 0 0 0 12h3\" />";

    /// <summary>Bulleted list.</summary>
    public const string ListBullet = "<path d=\"M9 6h11M9 12h11M9 18h11\" />" +
        "<circle cx=\"4.5\" cy=\"6\" r=\"1.2\" /><circle cx=\"4.5\" cy=\"12\" r=\"1.2\" /><circle cx=\"4.5\" cy=\"18\" r=\"1.2\" />";

    /// <summary>Upward trend arrow, for a statistic that has risen.</summary>
    public const string TrendUp = "<path d=\"m3 17 6-6 4 4 8-8\" /><path d=\"M15 7h6v6\" />";

    /// <summary>Downward trend arrow, for a statistic that has fallen.</summary>
    public const string TrendDown = "<path d=\"m3 7 6 6 4-4 8 8\" /><path d=\"M15 17h6v-6\" />";

    /// <summary>Tray with a downward arrow - download or export.</summary>
    public const string Download =
        "<path d=\"M12 3v12M7 10.5l5 5 5-5\" /><path d=\"M3 15.5V19a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-3.5\" /><path" +
        " d=\"M17.5 18h.01\" />";

    /// <summary>Three dots in a row - a horizontal overflow menu.</summary>
    public const string MoreHorizontal = "<circle cx=\"5\" cy=\"12\" r=\"1\" /><circle cx=\"12\" cy=\"12\" r=\"1\" />" +
        "<circle cx=\"19\" cy=\"12\" r=\"1\" />";

    /// <summary>Three stacked dots - a vertical overflow menu.</summary>
    public const string MoreVertical = "<circle cx=\"12\" cy=\"5\" r=\"1\" /><circle cx=\"12\" cy=\"12\" r=\"1\" />" +
        "<circle cx=\"12\" cy=\"19\" r=\"1\" />";

    // ---------------------------------------------------------------- File formats
    //
    // Drawn as the shape of the thing rather than its letters: three characters of text in a
    // 24px box is unreadable at every size the icons are actually used at, so CSV is a document
    // with a table in it and JSON is a document with braces.

    /// <summary>Document with a table in it - comma-separated values.</summary>
    public const string Csv =
        "<path d=\"M6 11V3h8l4 4v4M18 20v1H6v-1\" /><path d=\"M14 3v4h4\" /><path fill=\"currentColor\" stroke=\"non" +
        "e\" fill-rule=\"evenodd\" d=\"M3 11.62 3 19.4 18.2 19.4 18.2 11.6ZM7.95 13.73 8.07 13.92 8.1 14.05 8.06 " +
        "14.3 7.89 14.5 7.65 14.6 7.4 14.56 7.28 14.49 6.91 14.1 6.55 13.94 6.18 13.91 5.96 13.96 5.77 14.06 " +
        "5.53 14.3 5.34 14.66 5.22 15.13 5.2 15.5 5.25 16.04 5.39 16.48 5.6 16.8 5.86 17 6.18 17.09 6.36 17.1" +
        " 6.62 17.05 6.96 16.86 7.28 16.51 7.52 16.41 7.65 16.4 7.89 16.5 8.06 16.7 8.1 16.95 8 17.19 7.76 17" +
        ".48 7.39 17.78 7.06 17.95 6.7 18.06 6.27 18.1 5.86 18.05 5.58 17.97 5.23 17.78 4.88 17.49 4.59 17.09" +
        " 4.33 16.49 4.23 15.98 4.21 15.26 4.28 14.74 4.48 14.11 4.71 13.72 5.05 13.35 5.42 13.1 5.86 12.95 6" +
        ".32 12.9 6.82 12.97 7.26 13.14 7.67 13.43ZM11.9 13.49 12.05 13.68 12.1 13.93 12.02 14.18 11.82 14.35" +
        " 11.7 14.39 11.44 14.37 11.32 14.32 11.12 14.12 10.94 14.01 10.72 13.93 10.47 13.9 10.22 13.91 9.94 " +
        "14 9.77 14.12 9.7 14.29 9.75 14.49 9.88 14.63 10.18 14.78 11.32 15.19 11.63 15.38 11.87 15.6 12.06 1" +
        "5.88 12.14 16.07 12.2 16.44 12.15 16.87 11.97 17.27 11.77 17.53 11.49 17.77 11.09 17.97 10.77 18.07 " +
        "10.3 18.1 9.92 18.06 9.56 17.96 9.22 17.79 8.84 17.48 8.63 17.17 8.6 17.05 8.65 16.79 8.81 16.59 9.0" +
        "5 16.5 9.31 16.55 9.42 16.62 9.65 16.87 9.79 16.97 10.1 17.08 10.39 17.1 10.65 17.07 10.93 16.94 11." +
        "12 16.75 11.2 16.51 11.15 16.31 11.02 16.17 10.72 16.02 9.58 15.61 9.27 15.42 9.03 15.2 8.84 14.92 8" +
        ".76 14.73 8.7 14.36 8.75 13.96 8.91 13.61 9.14 13.34 9.47 13.12 9.79 12.99 10.25 12.9 10.72 12.92 11" +
        ".16 13.02 11.56 13.21ZM13.98 17.87 12.53 13.56 12.5 13.43 12.55 13.18 12.72 12.98 12.97 12.9 13.22 1" +
        "2.95 13.42 13.12 14.4 16.02 15.38 13.12 15.58 12.95 15.7 12.91 15.96 12.93 16.17 13.07 16.25 13.18 1" +
        "6.29 13.3 16.27 13.56 14.87 17.76 14.82 17.87 14.64 18.04 14.4 18.1 14.16 18.04Z\" />";

    /// <summary>Document with an up arrow in it - upload a file.</summary>
    public const string FileUp =
        "<path d=\"M14 2.5H6.5A1.5 1.5 0 0 0 5 4v16a1.5 1.5 0 0 0 1.5 1.5h11A1.5 1.5 0 0 0 19 20V7.5Z\" /><path" +
        " d=\"M14 2.5v5h5\" /><path d=\"M12 18.5v-7M9 14.5l3-3 3 3\" /><path d=\"M8 8h2.5\" stroke-width=\"1.4\" />";

    /// <summary>Document with braces in it - JSON.</summary>
    public const string Json =
        "<path d=\"M6 11V3h8l4 4v4M18 20v1H6v-1\" /><path d=\"M14 3v4h4\" /><path fill=\"currentColor\" stroke=\"non" +
        "e\" fill-rule=\"evenodd\" d=\"M3 11.62 3 19.4 18.2 19.4 18.2 11.6ZM7.55 15.5 7.7 15.76 7.77 16.02 7.8 16" +
        ".88 7.86 17.1 7.94 17.17 8.11 17.25 8.74 17.32 8.96 17.46 9.04 17.56 9.1 17.81 9.08 17.94 8.94 18.16" +
        " 8.84 18.24 8.59 18.3 8 18.25 7.55 18.1 7.22 17.88 7.01 17.63 6.86 17.26 6.81 16.96 6.8 16.25 6.77 1" +
        "6.12 6.64 16.03 6.26 15.98 6.14 15.93 5.96 15.75 5.9 15.5 5.96 15.25 6.14 15.07 6.26 15.02 6.64 14.9" +
        "7 6.77 14.88 6.8 14.75 6.81 14.04 6.86 13.74 7.01 13.37 7.22 13.12 7.55 12.9 8 12.75 8.59 12.7 8.84 " +
        "12.76 9.03 12.94 9.08 13.06 9.1 13.19 9.04 13.44 8.86 13.63 8.74 13.68 8.11 13.75 7.94 13.83 7.86 13" +
        ".9 7.8 14.12 7.77 14.98 7.7 15.24ZM10.86 15.93 10.6 16 10.35 15.93 10.17 15.75 10.12 15.63 10.12 15." +
        "37 10.17 15.25 10.35 15.07 10.47 15.02 10.61 15 10.86 15.07 11.04 15.25 11.09 15.37 11.09 15.63 11.0" +
        "4 15.75ZM12.88 13.72 12.46 13.68 12.34 13.63 12.16 13.44 12.1 13.19 12.12 13.06 12.17 12.94 12.36 12" +
        ".76 12.61 12.7 13.17 12.75 13.55 12.85 13.85 13.02 14.15 13.32 14.32 13.65 14.39 14.04 14.4 14.75 14" +
        ".43 14.88 14.56 14.97 14.94 15.02 15.06 15.07 15.24 15.25 15.3 15.5 15.24 15.75 15.06 15.93 14.94 15" +
        ".98 14.56 16.03 14.43 16.12 14.4 16.25 14.4 16.93 14.36 17.21 14.23 17.55 14.05 17.81 13.8 18.02 13." +
        "5 18.16 13.17 18.25 12.61 18.3 12.36 18.24 12.26 18.16 12.12 17.94 12.11 17.68 12.16 17.56 12.34 17." +
        "37 12.46 17.32 13.09 17.25 13.26 17.17 13.34 17.1 13.4 16.88 13.43 16.02 13.5 15.76 13.65 15.5 13.5 " +
        "15.24 13.43 14.98 13.4 14.12 13.35 13.93 13.22 13.8Z\" />";

    /// <summary>
    /// Document with a PDF label. The letters are cut out of a solid band rather than drawn as
    /// lines, which keeps them readable from 20px up.
    /// </summary>
    public const string Pdf =
        "<path d=\"M6 11V3h8l4 4v4M18 20v1H6v-1\" /><path d=\"M14 3v4h4\" /><path fill=\"currentColor\" stroke=\"non" +
        "e\" fill-rule=\"evenodd\" d=\"M3 11.62 3 19.4 18.2 19.4 18.2 11.6ZM4.9 17.6 4.9 13.4 4.97 13.15 5.05 13." +
        "05 5.27 12.92 6.8 12.9 7.17 12.94 7.39 13.01 7.67 13.15 7.93 13.35 8.14 13.59 8.3 13.87 8.41 14.18 8" +
        ".45 14.5 8.43 14.82 8.34 15.14 8.2 15.42 7.93 15.75 7.67 15.95 7.39 16.09 7.17 16.16 6.85 16.2 5.9 1" +
        "6.2 5.88 17.73 5.83 17.85 5.65 18.03 5.4 18.1 5.15 18.03 4.97 17.85ZM10.2 18.1 9.17 18.08 8.95 17.95" +
        " 8.82 17.73 8.8 13.4 8.87 13.15 9.05 12.97 9.17 12.92 10.2 12.9 10.66 12.94 11.15 13.08 11.6 13.31 1" +
        "2.07 13.7 12.39 14.1 12.62 14.55 12.76 15.04 12.8 15.55 12.74 16.05 12.62 16.45 12.39 16.9 12.07 17." +
        "3 11.68 17.63 11.24 17.88 10.75 18.04ZM15.53 15.98 13.9 16 13.9 17.6 13.83 17.85 13.65 18.03 13.4 18" +
        ".1 13.15 18.03 13.05 17.95 12.92 17.73 12.9 17.6 12.9 13.4 12.92 13.27 13.05 13.05 13.27 12.92 13.4 " +
        "12.9 15.9 12.9 16.03 12.92 16.25 13.05 16.38 13.27 16.38 13.53 16.25 13.75 16.03 13.88 13.9 13.9 13." +
        "9 15 15.4 15 15.53 15.02 15.75 15.15 15.88 15.37 15.88 15.63 15.75 15.85ZM5.9 13.9 5.9 15.2 6.93 15." +
        "19 7.16 15.09 7.34 14.91 7.44 14.68 7.44 14.42 7.34 14.19 7.16 14.01 6.93 13.91 6.78 13.9ZM9.8 13.9 " +
        "9.8 17.1 10.51 17.07 10.81 16.98 11.09 16.83 11.33 16.63 11.53 16.39 11.68 16.11 11.77 15.81 11.8 15" +
        ".5 11.77 15.19 11.68 14.89 11.53 14.61 11.33 14.37 11.09 14.17 10.81 14.02 10.51 13.93Z\" />";

    /// <summary>Ruled grid of cells - a spreadsheet.</summary>
    public const string Spreadsheet =
        "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"M3 8.5h18M3 14h18M9 3v18\" /><path d=\"M15 " +
        "3v18\" stroke-width=\"1.2\" /><path d=\"M5 5.8h2\" stroke-width=\"1.4\" />";

    /// <summary>Curly braces - source code.</summary>
    public const string Braces = "<path d=\"M8 4c-2 0-2 4-2 6s0 2-2 2 2 0 2 2 0 6 2 6\" />" +
        "<path d=\"M16 4c2 0 2 4 2 6s0 2 2 2-2 0-2 2 0 6-2 6\" />";

    /// <summary>Framed picture with a horizon - an image file.</summary>
    public const string Image =
        "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"17\" rx=\"2\" /><circle cx=\"8\" cy=\"9\" r=\"2\" /><path d=\"m2.5 17" +
        " 5-5 4 4\" /><path d=\"m10 14.5 4-4 7.5 7.5\" />";

    /// <summary>Lidded box with a clasp - a compressed archive.</summary>
    public const string Archive =
        "<rect x=\"2.5\" y=\"3.5\" width=\"19\" height=\"5\" rx=\"1\" /><path d=\"M4.5 8.5V19a1.5 1.5 0 0 0 1.5 1.5h12a1" +
        ".5 1.5 0 0 0 1.5-1.5V8.5\" /><path d=\"M9.5 12h5v2.5h-5Z\" stroke-width=\"1.5\" /><path d=\"M7 17.5h10\" st" +
        "roke-width=\"1.3\" />";

    // ---------------------------------------------------------------- Brands
    //
    // Simplified marks drawn in the same 24x24 stroke style as the rest of the set, so a social
    // row does not suddenly look like it came from somewhere else. The two marks that only read
    // as themselves when solid - GitHub and X - set their own fill.
    //
    // These are other companies' trademarks. Veto only draws them; whether a given app may use
    // a given mark is that app's question to answer, and each brand publishes its own terms.

    /// <summary>Google's G.</summary>
    public const string Google = "<path d=\"M21 12a9 9 0 1 1-2.64-6.36\" /><path d=\"M21 12h-8.5\" />";

    /// <summary>The GitHub mark.</summary>
    public const string GitHub = "<path fill=\"currentColor\" stroke=\"none\" d=\"M12 2a10 10 0 0 0-3.16 19.49c.5.09.68-.22.68-.48" +
        "v-1.7c-2.78.6-3.37-1.34-3.37-1.34-.45-1.16-1.11-1.47-1.11-1.47-.91-.62.07-.6.07-.6 1 .07 1.53 1.03 1.53 1.03" +
        ".89 1.52 2.34 1.08 2.91.83.09-.65.35-1.09.63-1.34-2.22-.25-4.56-1.11-4.56-4.95 0-1.09.39-1.98 1.03-2.68" +
        "-.1-.25-.45-1.27.1-2.65 0 0 .84-.27 2.75 1.02a9.5 9.5 0 0 1 5 0c1.91-1.29 2.75-1.02 2.75-1.02.55 1.38.2 2.4.1 2.65" +
        ".64.7 1.03 1.59 1.03 2.68 0 3.85-2.34 4.7-4.57 4.95.36.31.68.92.68 1.85v2.74c0 .27.18.58.69.48A10 10 0 0 0 12 2Z\" />";

    /// <summary>Instagram's rounded square with a lens.</summary>
    public const string Instagram = "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"5\" />" +
        "<circle cx=\"12\" cy=\"12\" r=\"4\" /><path d=\"M17.5 6.5h.01\" />";

    /// <summary>Facebook's f.</summary>
    public const string Facebook = "<path d=\"M18 2h-3a5 5 0 0 0-5 5v3H7v4h3v8h4v-8h3l1-4h-4V7a1 1 0 0 1 1-1h3Z\" />";

    /// <summary>TikTok's note.</summary>
    public const string TikTok = "<path d=\"M9.5 11.5a4.5 4.5 0 1 0 4.5 4.5V3c.7 2.8 2.9 4.8 5.5 5\" />";

    /// <summary>The X mark, formerly Twitter.</summary>
    public const string X = "<path fill=\"currentColor\" stroke=\"none\" d=\"M4 3h4.2l4.3 5.8L17.8 3H21l-6.8 7.7L21.4 21h-4.2" +
        "l-4.6-6.2L7 21H3.8l7.1-8.1L4 3Zm2.3 1.6 10.9 14.8h1.6L7.9 4.6H6.3Z\" />";

    /// <summary>LinkedIn's in.</summary>
    public const string LinkedIn = "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" />" +
        "<path d=\"M7 10v7M7 7v.01M11 17v-4a2 2 0 0 1 4 0v4\" />";

    /// <summary>YouTube's play badge.</summary>
    public const string YouTube = "<rect x=\"2\" y=\"5\" width=\"20\" height=\"14\" rx=\"4\" />" +
        "<path d=\"m10 9 5 3-5 3V9Z\" />";

    /// <summary>Discord's face.</summary>
    public const string Discord = "<path d=\"M16.5 18.5S19 17.5 20 15c0-4-1-7-3-9l-1.5 1a10 10 0 0 0-7 0L7 6c-2 2-3 5-3 9 1 2.5 3.5 3.5 3.5 3.5\" />" +
        "<path d=\"m8 17-1 2m9-2 1 2\" /><path d=\"M9.5 12.5h.01M14.5 12.5h.01\" />";

    /// <summary>WhatsApp's speech bubble.</summary>
    public const string WhatsApp = "<path d=\"M21 12a9 9 0 0 1-13.4 7.8L3 21l1.2-4.5A9 9 0 1 1 21 12Z\" />" +
        "<path d=\"M9 9.5c0 3 2.5 5.5 5.5 5.5l1-1.5-2-1-1 1a6 6 0 0 1-2-2l1-1-1-2-1.5 1Z\" />";

    /// <summary>Telegram's paper plane.</summary>
    public const string Telegram = "<path d=\"m21 4-9 16-2.2-6.3L3.5 11 21 4Z\" /><path d=\"m9.8 13.7 11.2-9.7\" />";

    /// <summary>Slack's pinwheel.</summary>
    public const string Slack = "<path d=\"M8.5 3.5h2V9h-2a2.75 2.75 0 0 1 0-5.5Z\" />" +
        "<path d=\"M15.5 20.5h-2V15h2a2.75 2.75 0 0 1 0 5.5Z\" />" +
        "<path d=\"M3.5 15.5v-2H9v2a2.75 2.75 0 0 1-5.5 0Z\" />" +
        "<path d=\"M20.5 8.5v2H15v-2a2.75 2.75 0 0 1 5.5 0Z\" />";

    /// <summary>Reddit's face.</summary>
    public const string Reddit = "<circle cx=\"12\" cy=\"13\" r=\"8\" /><path d=\"M12 5V3l4 1\" />" +
        "<path d=\"M9.5 12.5h.01M14.5 12.5h.01\" /><path d=\"M9.5 16a4 4 0 0 0 5 0\" />";

    /// <summary>Twitch's screen.</summary>
    public const string Twitch = "<path d=\"M4 3h16v11l-4 4h-3l-3 3H8v-3H4V3Z\" /><path d=\"M11 8v4M15 8v4\" />";

    /// <summary>Apple's fruit.</summary>
    public const string Apple = "<path d=\"M12 7.2c-1.4 0-2.1-.8-3.4-.8-2 0-4.1 1.8-4.1 5.2 0 3.4 2.5 8.4 4.6 8.4 1.1 0 1.7-.7 2.9-.7s1.8.7 2.9.7c2.1 0 4.6-5 4.6-8.4 0-2.4-1.6-4.2-3.6-4.2-1.3 0-2.5.8-3.9.8Z\" />" +
        "<path d=\"M13.2 4.6c.8-1 1.1-2.1.9-2.6-1 .1-2.1.7-2.7 1.5-.6.8-.9 1.8-.7 2.6 1 .1 1.9-.6 2.5-1.5Z\" />";

    /// <summary>Microsoft's four panes.</summary>
    public const string Microsoft = "<rect x=\"3\" y=\"3\" width=\"8\" height=\"8\" /><rect x=\"13\" y=\"3\" width=\"8\" height=\"8\" />" +
        "<rect x=\"3\" y=\"13\" width=\"8\" height=\"8\" /><rect x=\"13\" y=\"13\" width=\"8\" height=\"8\" />";

    /// <summary>The BlackPanda panda head. Solid, like GitHub; the face detail needs 32px or more.</summary>
    public const string BlackPanda = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
        "M10.7 22.3C10.5 22.2 7.1 20.6 7 20.6C7 20.6 7.1 20.8 7.1 21.0L7.3 21.4L6.6 21.1C4.6 20.3 3.6 19.2 3 17.3C2.7 1" +
        "6.4 2.8 13.9 3.1 12.7C3.1 12.6 3.1 12.5 2.6 12.4C1.9 12.2 1.3 11.9 1.6 11.8C1.8 11.8 1.8 11.7 1.3 11.3C-1.1 9." +
        "2 0.3 4.9 3.5 4.9C4.5 4.9 5.6 5.5 6 6.1C6.1 6.3 6.1 6.3 6.8 5.6C8.9 3.6 11.4 3.0 14.2 3.9L14.9 4.1L15.8 3.8C16" +
        ".5 3.5 16.7 3.4 16.9 3.1C17.8 1.7 20 1.1 21.6 1.9C24.8 3.5 24.5 8.2 21.1 9.4L20.6 9.5L21 10.3C22 12.6 21.9 14." +
        "9 20.7 16.3C20.4 16.7 20.2 16.8 20.2 16.6C20.3 16.3 20.4 15.5 20.3 15.5C20.3 15.5 20.1 15.8 19.9 16.1C19.7 16." +
        "4 18.7 17.3 17.7 18.2C16 19.7 15.2 20.6 15 21.1C15 21.4 14.9 21.4 14.4 21.0C13.7 20.7 12.7 20.6 12.2 20.9C11.8" +
        " 21.1 11.1 22.1 11.1 22.4C11.1 22.5 11 22.5 10.7 22.3ZM10.9 21.1C11.6 20.1 12.9 19.7 14.1 20.2C14.6 20.3 14.6 " +
        "20.3 14.7 20.1C14.9 19.8 15.6 19.1 17.2 17.7C19.5 15.7 19.9 15.0 20 13.5C20 13.1 20 12.6 19.9 12.4C19.8 11.8 2" +
        "0 12.0 20.4 12.8C20.5 13.2 20.7 13.8 20.8 14.0C20.9 14.9 21 14.4 21 13.2C20.9 11.7 20.6 10.8 19.7 9.4C19.1 8.5" +
        " 17.8 7.0 17 6.5L16.7 6.2L17.1 6.3C17.3 6.3 17.7 6.4 18 6.5C18.3 6.6 18.7 6.7 18.9 6.7L19.2 6.8L18.9 6.3C18.2 " +
        "4.6 19.3 2.7 21.1 2.8C21.7 2.9 21.7 2.8 21.1 2.5C20.1 2.0 18.6 2.3 17.6 3.3C17.4 3.6 17 3.9 16.8 4.0C16.7 4.1 " +
        "16.5 4.2 16.6 4.2C16.6 4.3 16.6 4.4 16.5 4.4C16.4 4.5 16.3 4.7 16.3 4.9L16.2 5.3L15.1 4.9C11 3.3 7.9 4.4 5.5 8" +
        ".3C3 12.7 2.8 17.6 5.2 19.5L5.5 19.7L5.2 19.1C5.1 18.8 4.9 18.4 4.9 18.2C4.8 18.0 4.8 18.0 5.2 18.4C5.8 19.1 6" +
        ".9 19.8 8.7 20.6C9.7 21.0 10.4 21.4 10.5 21.4C10.6 21.6 10.7 21.5 10.9 21.1ZM9 19.9C8.7 19.7 8.5 19.6 8.5 19.5" +
        "C8.5 18.8 13.4 17.1 14.7 17.3C14.8 17.4 15 17.4 15.2 17.4C15.3 17.4 15.6 17.5 15.8 17.6L16 17.8L14.8 17.9C13.4" +
        " 17.9 12.3 18.1 10.6 18.9C9.2 19.5 9.2 19.4 9.4 19.8C9.6 20.2 9.5 20.2 9 19.9ZM7.9 19.0C7.2 18.3 7 17.1 7.3 15" +
        ".8L7.5 14.9L7 15.4C6.8 15.6 6.6 15.9 6.6 15.9C6.6 16.0 6.5 16.0 6.3 16.0C6.1 16.0 6.1 16.0 6.2 15.9C6.3 15.8 6" +
        ".2 15.7 5.9 15.5C5 14.9 4.5 13.7 4.8 12.4C4.9 11.8 4.9 11.7 4.5 11.7C4.3 11.7 4.3 11.6 4.5 11.4C4.7 11.1 5 11." +
        "1 5.9 11.7C7.2 12.6 7.6 12.7 8.2 12.7C9 12.8 9.1 12.6 9.2 11.5C9.2 11.1 9.2 10.8 9.3 10.8C9.4 10.8 9.8 11.1 10" +
        ".2 11.5C10.5 11.9 10.6 11.9 11.1 11.9C11.8 11.9 12 11.6 13.2 9.9C14.5 8.1 15 7.6 15.8 7.6C16.3 7.6 16.3 7.7 16" +
        ".2 8.2C16.1 8.6 16.1 8.9 16.3 10.1C16.6 11.7 16.5 12.2 16.2 12.8C15.8 13.5 15 13.6 14.1 13.1C13.4 12.7 13.3 12" +
        ".8 14 13.3C15.8 14.7 16.4 15.7 16.4 17.0L16.4 17.6L16.1 16.9C15.5 15.4 14.1 14.0 12.9 13.7C12.8 13.6 12.7 13.5" +
        " 12.7 13.3C12.6 13.1 12.5 12.8 12.4 12.6L12.3 12.2L11.9 12.4C11.5 12.6 11.3 12.7 10.8 12.7C10.2 12.7 10.1 12.7" +
        " 9.5 13.0C9.2 13.2 8.9 13.4 8.8 13.4C8.5 13.4 8.5 13.5 8.4 14.4C8.4 14.8 8.3 15.3 8.2 15.5C8.2 15.7 8.1 15.8 8" +
        ".1 15.8C8.1 15.9 8.6 15.8 9.1 15.7C9.5 15.7 10 15.6 10.1 15.6C10.2 15.6 10.6 15.4 11.1 15.0C11.6 14.7 12.1 14." +
        "5 12.3 14.4C12.5 14.4 12.8 14.4 12.9 14.3C13.2 14.3 13.2 14.3 13.2 14.6C13.2 15.0 13 15.2 12.7 15.2C12.4 15.1 " +
        "12.3 15.3 12.1 15.8C11.9 16.4 11.3 17.5 11.1 17.7C10.9 17.8 10.3 17.6 9.4 17.0C8.9 16.7 8.9 16.7 8.5 16.8C8.3 " +
        "16.9 8.2 16.9 8 16.8C7.8 16.7 7.8 16.7 7.8 17.7C7.9 18.2 7.9 18.8 8 18.9C8.1 19.2 8.1 19.3 7.9 19.0ZM7.8 13.7C" +
        "8.1 13.5 8 13.4 7.4 13.2C7 13.1 6.6 12.9 6.5 12.8C6.2 12.6 6.2 13.1 6.6 13.5C7 13.8 7.4 13.9 7.8 13.7ZM13.8 11" +
        ".4C14.1 11.1 14.4 10.3 14.3 9.8C14.3 9.6 14.2 9.7 13.8 10.2C13.6 10.6 13.2 11.1 13 11.3L12.7 11.8L13 11.8C13.3" +
        " 11.7 13.6 11.6 13.8 11.4Z" +
        "\" />";

    /// <summary>The BlackPanda "BP" mark: the letters B and P drawn as a panda. Reads down to 16px.</summary>
    public const string BlackPandaBP = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
        "M5.8 21.7C3.1 21.2 0.7 19.2 0.2 16.8C-0.1 15.9 -0.1 15.9 0.8 11.7L1.6 7.9L1.3 7.6C0 6.1 0.4 3.8 2.1 2.7C3.4 1." +
        "9 4.9 2.1 6 3.2L6.4 3.7L8 3.7C10 3.8 10.8 4.0 11.5 4.7C12.1 5.2 12.2 5.5 12.2 6.6C12.2 7.4 12.2 7.4 11.9 8.0C1" +
        "1.6 8.5 11.1 9.2 10.6 9.4C10.2 9.6 10.2 9.6 10.6 9.7C11.5 10.2 11.9 11.4 11.7 12.7C11.5 13.8 10.8 14.6 9.7 15." +
        "1C8.7 15.6 8.3 15.7 5.9 15.7L3.7 15.8L4.1 16.0C6.4 17.7 9.5 17.5 11.5 15.6C12.3 14.9 12.6 14.4 13 13.3C13.4 12" +
        ".0 13.8 11.4 14.7 10.7C16 9.6 18.1 9.3 19.1 10.1C20.2 11.0 20.2 12.8 19 14.0C18.3 14.6 17.2 15.0 16.4 14.9C16." +
        "1 14.9 16.1 14.9 16 15.0C16 15.3 15.7 16.8 15.7 16.8C15.7 16.9 19.5 16.8 19.9 16.7C20.9 16.5 21.7 15.9 22.1 15" +
        ".2C22.4 14.7 22.4 14.7 22.1 14.6C21.7 14.5 21.3 14.2 21.2 13.8C21.1 13.5 21.3 13.3 21.9 13.3C22.2 13.2 22.4 13" +
        ".2 22.4 13.2C22.4 13.0 22.2 12.6 21.8 12.2C21.4 11.8 21.4 11.8 21.3 11.1C21.1 10.2 21.1 10.2 21.4 10.3C22.2 10" +
        ".5 23.2 11.3 23.6 12.1C24.4 13.6 23.9 15.6 22.6 16.8C21.4 17.9 20.1 18.3 17 18.3C15.8 18.3 15.4 18.3 15.3 18.4" +
        "C15.3 18.4 15.2 19.2 15 20.1L14.7 21.8L12.8 21.8C11.3 21.8 10.9 21.8 10.9 21.7C10.9 21.6 11.1 20.6 11.2 20.3C1" +
        "1.3 20.2 11.2 20.2 10.9 20.4C9.4 21.5 7.4 22.0 5.8 21.7ZM7.4 13.5C8.5 13.3 9.1 12.5 8.9 11.7C8.6 10.8 8.2 10.7" +
        " 5.7 10.7L3.8 10.7L3.8 10.9C3.7 11.3 3.3 13.4 3.3 13.4C3.3 13.6 6.7 13.6 7.4 13.5ZM18.7 12.2C19.2 11.7 18.6 11" +
        ".0 18.1 11.5C17.9 11.7 17.9 12.0 18.1 12.2C18.4 12.4 18.5 12.4 18.7 12.2ZM8.3 8.4C9.5 7.9 9.7 6.5 8.7 6.0C8.1 " +
        "5.8 4.8 5.8 4.8 6.0C4.7 6.4 4.3 8.4 4.3 8.5C4.3 8.7 7.9 8.6 8.3 8.4ZM20.2 7.8C19.5 6.4 18.1 5.0 16.5 4.2L15.9 " +
        "3.9L16 3.7C16.1 3.6 16.3 3.3 16.5 3.1C17.4 2.2 18.8 2.0 19.9 2.5C21.9 3.5 22.5 6.1 21 7.7C20.5 8.2 20.5 8.2 20" +
        ".2 7.8Z" +
        "\" />";

    // ---------------------------------------------------------------- Data and transfer

    /// <summary>Tray with an upward arrow - upload.</summary>
    public const string Upload =
        "<path d=\"M12 16V4M7 8.5l5-5 5 5\" /><path d=\"M3 15.5V19a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-3.5\" /><path " +
        "d=\"M17.5 18h.01\" />";

    /// <summary>Cloud.</summary>
    public const string Cloud =
        "<path d=\"M7 19.5a4.5 4.5 0 0 1-.6-9 6 6 0 0 1 11.5-1.4A5 5 0 0 1 17.5 19.5Z\" /><path d=\"M9.5 9.3a3.5" +
        " 3.5 0 0 1 3.5-1.8\" stroke-width=\"1.4\" />";

    /// <summary>Cloud with an upward arrow - sync up.</summary>
    public const string CloudUpload =
        "<path d=\"M8 19.5H7a4.5 4.5 0 0 1-.6-9 6 6 0 0 1 11.5-1.4A5 5 0 0 1 17.5 19.5H16\" /><path d=\"M12 21.5" +
        "v-8.5M9 15.5l3-3 3 3\" /><path d=\"M9.5 9.3a3.5 3.5 0 0 1 3.5-1.8\" stroke-width=\"1.4\" />";

    /// <summary>Stacked discs - a database.</summary>
    public const string Database =
        "<ellipse cx=\"12\" cy=\"5\" rx=\"8.5\" ry=\"3\" /><path d=\"M3.5 5v14c0 1.7 3.8 3 8.5 3s8.5-1.3 8.5-3V5\" /><p" +
        "ath d=\"M3.5 12c0 1.7 3.8 3 8.5 3s8.5-1.3 8.5-3\" /><path d=\"M17 10.3h.01M17 17.3h.01\" />";

    /// <summary>Racked boxes - a server.</summary>
    public const string Server =
        "<rect x=\"3\" y=\"2.5\" width=\"18\" height=\"8\" rx=\"2\" /><rect x=\"3\" y=\"13.5\" width=\"18\" height=\"8\" rx=\"2\"" +
        " /><path d=\"M6.5 6.5h.01M6.5 17.5h.01M9.5 6.5h.01M9.5 17.5h.01\" /><path d=\"M13 5.5v2M15.5 5.5v2M18 5" +
        ".5v2M13 16.5v2M15.5 16.5v2M18 16.5v2\" stroke-width=\"1.4\" />";

    /// <summary>Chip with legs - a processor.</summary>
    public const string Chip =
        "<rect x=\"5\" y=\"5\" width=\"14\" height=\"14\" rx=\"2\" /><rect x=\"8.5\" y=\"8.5\" width=\"7\" height=\"7\" rx=\"1\" " +
        "stroke-width=\"1.5\" /><path d=\"M9 2v3M12 2v3M15 2v3M9 19v3M12 19v3M15 19v3M2 9h3M2 12h3M2 15h3M19 9h3" +
        "M19 12h3M19 15h3\" /><circle cx=\"7.3\" cy=\"7.3\" r=\".7\" fill=\"currentColor\" stroke=\"none\" />";

    /// <summary>Radiating arcs - a wireless connection.</summary>
    public const string Wifi =
        "<path d=\"M2 8.8a15 15 0 0 1 20 0\" /><path d=\"M5 12.2a10.5 10.5 0 0 1 14 0\" /><path d=\"M8.5 15.6a5.5 " +
        "5.5 0 0 1 7 0\" /><circle cx=\"12\" cy=\"19.5\" r=\"1.5\" fill=\"currentColor\" stroke=\"none\" />";

    /// <summary>Battery with a charge level.</summary>
    public const string Battery =
        "<rect x=\"2\" y=\"7\" width=\"17\" height=\"10\" rx=\"2\" /><path d=\"M21.5 10.5v3\" /><path fill=\"currentColor\"" +
        " stroke=\"none\" d=\"M5 9.5h2.5a.5.5 0 0 1 .5.5v4a.5.5 0 0 1-.5.5H5a.5.5 0 0 1-.5-.5v-4a.5.5 0 0 1 .5-." +
        "5ZM9.5 9.5H12a.5.5 0 0 1 .5.5v4a.5.5 0 0 1-.5.5H9.5A.5.5 0 0 1 9 14v-4a.5.5 0 0 1 .5-.5Z\" />";

    /// <summary>Globe with meridians.</summary>
    public const string Globe =
        "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path d=\"M2 12h20\" /><path d=\"M12 2a15 15 0 0 1 0 20 15 15 0 0 1 0-" +
        "20Z\" /><path d=\"M4 6.5h16M4 17.5h16\" stroke-width=\"1.3\" />";

    /// <summary>Folded map.</summary>
    public const string Map =
        "<path d=\"M2.5 6 8.5 3.5l7 3 6-2.5v14.5l-6 2.5-7-3-6 2.5Z\" /><path d=\"M8.5 3.5V18M15.5 6.5V21\" />";

    /// <summary>Map pin.</summary>
    public const string Location =
        "<path d=\"M12 22s7.5-6.4 7.5-12.5a7.5 7.5 0 0 0-15 0C4.5 15.6 12 22 12 22Z\" /><circle cx=\"12\" cy=\"9.5" +
        "\" r=\"2.8\" /><path d=\"M8 21.5h8\" stroke-width=\"1.4\" />";

    // ---------------------------------------------------------------- Actions

    /// <summary>Funnel - filter.</summary>
    public const string Filter =
        "<path d=\"M2.5 4a1 1 0 0 1 1-1h17a1 1 0 0 1 .8 1.6L14.5 13v6.5l-5 2.5V13L2.7 4.6A1 1 0 0 1 2.5 4Z\" />" +
        "<path d=\"M6 6.5h12\" stroke-width=\"1.3\" />";

    /// <summary>Bars descending with an up arrow - sort ascending.</summary>
    public const string SortAscending = "<path d=\"M4 7h10M4 12h7M4 17h4\" /><path d=\"M18 18V7\" /><path d=\"m15 10 3-3 3 3\" />";

    /// <summary>Bars ascending with a down arrow - sort descending.</summary>
    public const string SortDescending = "<path d=\"M4 7h4M4 12h7M4 17h10\" /><path d=\"M18 7v11\" /><path d=\"m15 15 3 3 3-3\" />";

    /// <summary>Circling arrow - refresh or retry.</summary>
    public const string Refresh = "<path d=\"M21 12a9 9 0 1 1-3-6.7\" /><path d=\"M21 4v5h-5\" />";

    /// <summary>Floppy outline - save.</summary>
    public const string Save =
        "<path d=\"M4 2.5h12.5l5 5V20a1.5 1.5 0 0 1-1.5 1.5H4A1.5 1.5 0 0 1 2.5 20V4A1.5 1.5 0 0 1 4 2.5Z\" /><" +
        "path d=\"M7 2.5V8h9V2.5\" /><path d=\"M13 4.2v2\" stroke-width=\"1.5\" /><rect x=\"6\" y=\"12.5\" width=\"12\" h" +
        "eight=\"9\" rx=\"1\" /><path d=\"M8.5 15.5h7M8.5 18.5h7\" stroke-width=\"1.3\" />";

    /// <summary>Printer.</summary>
    public const string Print =
        "<path d=\"M6.5 8.5V3a1 1 0 0 1 1-1h7l2.5 2.5v4\" /><path d=\"M6.5 17H4a2 2 0 0 1-2-2v-4.5a2 2 0 0 1 2-2" +
        "h16a2 2 0 0 1 2 2V15a2 2 0 0 1-2 2h-2.5\" /><rect x=\"6.5\" y=\"14\" width=\"11\" height=\"8\" rx=\"1\" /><path" +
        " d=\"M9 17h6M9 19.3h4\" stroke-width=\"1.4\" /><path d=\"M18 11.5h.01\" />";

    /// <summary>Node branching out - share.</summary>
    public const string Share =
        "<circle cx=\"18\" cy=\"5\" r=\"3\" /><circle cx=\"6\" cy=\"12\" r=\"3\" /><circle cx=\"18\" cy=\"19\" r=\"3\" /><path " +
        "d=\"m8.6 10.5 6.8-4M8.6 13.5l6.8 4\" /><circle cx=\"18\" cy=\"5\" r=\".8\" fill=\"currentColor\" stroke=\"none\"" +
        " /><circle cx=\"6\" cy=\"12\" r=\".8\" fill=\"currentColor\" stroke=\"none\" /><circle cx=\"18\" cy=\"19\" r=\".8\" " +
        "fill=\"currentColor\" stroke=\"none\" />";

    /// <summary>Paper plane - send.</summary>
    public const string Send =
        "<path d=\"M21.5 2.5 2.5 10l7.5 3.5 3.5 8Z\" /><path d=\"M21.5 2.5 10 13.5\" /><path d=\"m10 13.5.5 5 3-5\"" +
        " stroke-width=\"1.3\" />";

    /// <summary>Arrow turning back - reply.</summary>
    public const string Reply = "<path d=\"m9 7-5 5 5 5\" /><path d=\"M4 12h9a7 7 0 0 1 7 7v1\" />";

    /// <summary>Tray - inbox.</summary>
    public const string Inbox =
        "<path d=\"M2.5 13.5 5.3 5.4A1.5 1.5 0 0 1 6.7 4.5h10.6a1.5 1.5 0 0 1 1.4.9l2.8 8.1V19a1.5 1.5 0 0 1-1" +
        ".5 1.5H4A1.5 1.5 0 0 1 2.5 19Z\" /><path d=\"M2.5 13.5h5l1.5 2.5h6l1.5-2.5h5\" /><path d=\"M8 8h8M7.3 10" +
        ".5h9.4\" stroke-width=\"1.4\" />";

    /// <summary>Push pin.</summary>
    public const string Pin =
        "<path d=\"M15 2.5 21.5 9\" /><path d=\"m16.5 4-5 4.3a4 4 0 0 0-4.6.6l7.2 7.2a4 4 0 0 0 .6-4.6L20 6.5\" /" +
        "><path d=\"m10.5 13.5-7 7\" /><path d=\"m14.5 6.5 2.5 2.5\" stroke-width=\"1.3\" />";

    /// <summary>Label with a hole - tag.</summary>
    public const string Tag =
        "<path d=\"M2.5 4v6.6a2 2 0 0 0 .6 1.4l8.9 8.9a2 2 0 0 0 2.8 0l6.1-6.1a2 2 0 0 0 0-2.8L12 3.1a2 2 0 0 " +
        "0-1.4-.6H4A1.5 1.5 0 0 0 2.5 4Z\" /><circle cx=\"7.3\" cy=\"7.3\" r=\"1.6\" /><path d=\"m11 13 3.5-3.5M13 15" +
        "l2.5-2.5\" stroke-width=\"1.4\" />";

    /// <summary>Flag on a pole.</summary>
    public const string Flag =
        "<path d=\"M4.5 22V3\" /><path d=\"M4.5 4c4-2.5 7.5 2 11.5 0l3.5-1v10l-3.5 1c-4 2-7.5-2.5-11.5 0\" /><pat" +
        "h d=\"M2.5 22h4\" />";

    /// <summary>Ribbon - bookmark.</summary>
    public const string Bookmark =
        "<path d=\"M6 2.5h12A1.5 1.5 0 0 1 19.5 4v17.5L12 16.5l-7.5 5V4A1.5 1.5 0 0 1 6 2.5Z\" /><path d=\"m12 6" +
        " 1 2.1 2.3.3-1.7 1.6.4 2.3-2-1.1-2 1.1.4-2.3-1.7-1.6 2.3-.3Z\" stroke-width=\"1.2\" />";

    /// <summary>Gift box.</summary>
    public const string Gift =
        "<rect x=\"2.5\" y=\"8\" width=\"19\" height=\"4.5\" rx=\"1\" /><path d=\"M4 12.5v7.5a1.5 1.5 0 0 0 1.5 1.5h13A1" +
        ".5 1.5 0 0 0 20 20v-7.5\" /><path d=\"M12 8v13.5\" /><path d=\"M12 8C10.5 4 6 2.5 6 5.3 6 7 8.2 8 12 8Zm" +
        "0 0c1.5-4 6-5.5 6-2.7C18 7 15.8 8 12 8Z\" />";

    /// <summary>Shopping cart.</summary>
    public const string Cart =
        "<path d=\"M1.5 2.5h2.8a1 1 0 0 1 1 .8L7.5 15a1.5 1.5 0 0 0 1.5 1.2h9.4a1.5 1.5 0 0 0 1.5-1.1L21.8 7H6" +
        "\" /><path d=\"M8.5 11h12M11.5 7l.6 9M16.5 7l-.6 9\" stroke-width=\"1.3\" /><circle cx=\"9.5\" cy=\"20.2\" r=" +
        "\"1.6\" /><circle cx=\"17.5\" cy=\"20.2\" r=\"1.6\" />";

    /// <summary>Payment card.</summary>
    public const string CreditCard =
        "<rect x=\"2\" y=\"4.5\" width=\"20\" height=\"15\" rx=\"2\" /><path d=\"M2 9.5h20\" /><rect x=\"5\" y=\"12.5\" width" +
        "=\"4\" height=\"3\" rx=\".7\" stroke-width=\"1.4\" /><path d=\"M12.5 16.5h6\" stroke-width=\"1.4\" />";

    // ---------------------------------------------------------------- Time, mail and security

    /// <summary>Month grid - calendar.</summary>
    public const string Calendar =
        "<rect x=\"3\" y=\"4.5\" width=\"18\" height=\"17\" rx=\"2\" /><path d=\"M3 9.5h18M8 2.5v4M16 2.5v4\" /><path d=\"" +
        "M7.5 13h.01M12 13h.01M16.5 13h.01M7.5 17h.01M12 17h.01\" /><rect x=\"15\" y=\"15.5\" width=\"3\" height=\"3\"" +
        " rx=\".5\" stroke-width=\"1.5\" />";

    /// <summary>Clock face.</summary>
    public const string Clock =
        "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path d=\"M12 6.5V12l3.5 2\" /><path d=\"M12 3.5v.5M12 20v.5M3.5 12H4M" +
        "20 12h.5\" stroke-width=\"1.5\" /><circle cx=\"12\" cy=\"12\" r=\".8\" fill=\"currentColor\" stroke=\"none\" />";

    /// <summary>Hourglass - a timer.</summary>
    public const string Timer =
        "<path d=\"M5 2.5h14M5 21.5h14\" /><path d=\"M6.5 2.5v2a5.5 5.5 0 0 0 3 4.9L12 12l2.5-2.6a5.5 5.5 0 0 0 " +
        "3-4.9v-2M6.5 21.5v-2a5.5 5.5 0 0 1 3-4.9L12 12l2.5 2.6a5.5 5.5 0 0 1 3 4.9v2\" /><path fill=\"currentC" +
        "olor\" stroke=\"none\" d=\"M8.6 6.5h6.8a4 4 0 0 1-1.7 2.3L12 10.5l-1.7-1.7A4 4 0 0 1 8.6 6.5ZM12 15.8l3." +
        "2 2.7c.5.5.8 1.2.8 2H8c0-.8.3-1.5.8-2Z\" /><path d=\"M12 12v3.5\" stroke-width=\"1\" />";

    /// <summary>Envelope - mail.</summary>
    public const string Mail =
        "<rect x=\"2\" y=\"4.5\" width=\"20\" height=\"15\" rx=\"2\" /><path d=\"m2.5 6 8.2 6.4a2 2 0 0 0 2.6 0L21.5 6\" " +
        "/><path d=\"m2.8 18.8 6.7-6.3M21.2 18.8l-6.7-6.3\" />";

    /// <summary>Handset - phone.</summary>
    public const string Phone =
        "<path d=\"M7.6 2.6 5 3.4a2 2 0 0 0-1.4 2.2c.8 7 7.8 14 14.8 14.8a2 2 0 0 0 2.2-1.4l.8-2.6a1.5 1.5 0 0" +
        " 0-.8-1.8l-3-1.4a1.5 1.5 0 0 0-1.8.4l-1.1 1.4a11 11 0 0 1-5.3-5.3l1.4-1.1a1.5 1.5 0 0 0 .4-1.8L9.4 3" +
        ".4a1.5 1.5 0 0 0-1.8-.8Z\" /><path d=\"M14.5 2.5a7 7 0 0 1 7 7M14.5 6a3.5 3.5 0 0 1 3.5 3.5\" />";

    /// <summary>Closed padlock.</summary>
    public const string Lock =
        "<rect x=\"3.5\" y=\"10.5\" width=\"17\" height=\"11\" rx=\"2\" /><path d=\"M7 10.5V7a5 5 0 0 1 10 0v3.5\" /><cir" +
        "cle cx=\"12\" cy=\"15\" r=\"1.5\" /><path d=\"M12 16.5v2\" />";

    /// <summary>Open padlock.</summary>
    public const string Unlock =
        "<rect x=\"3.5\" y=\"10.5\" width=\"17\" height=\"11\" rx=\"2\" /><path d=\"M7 10.5V7a5 5 0 0 1 9.6-2\" /><circle" +
        " cx=\"12\" cy=\"15\" r=\"1.5\" /><path d=\"M12 16.5v2\" /><path d=\"M18.5 3.5l1.5-1M19.5 6.5h1.5\" stroke-widt" +
        "h=\"1.4\" />";

    /// <summary>Key.</summary>
    public const string Key =
        "<circle cx=\"7.5\" cy=\"15.5\" r=\"5\" /><circle cx=\"6\" cy=\"17\" r=\"1.3\" stroke-width=\"1.5\" /><path d=\"m11 " +
        "12 9.5-9.5M17.5 5.5l2.5 2.5M14.5 8.5l2 2\" />";

    /// <summary>Shield.</summary>
    public const string Shield =
        "<path d=\"M12 2 4 5v6.5c0 5 3.4 8.7 8 10.5 4.6-1.8 8-5.5 8-10.5V5Z\" /><path d=\"M12 5.2 7 7.1v4.4c0 3." +
        "4 2.1 6 5 7.4\" stroke-width=\"1.3\" />";

    /// <summary>Shield with a tick - protected, verified, insured.</summary>
    public const string ShieldCheck = "<path d=\"M12 3l8 3v6c0 5-3.4 8.3-8 9-4.6-.7-8-4-8-9V6l8-3Z\" /><path d=\"m9 12 2 2 4-4\" />";

    /// <summary>Open eye - visible.</summary>
    public const string Eye =
        "<path d=\"M1.5 12S5.3 4.5 12 4.5 22.5 12 22.5 12 18.7 19.5 12 19.5 1.5 12 1.5 12Z\" /><circle cx=\"12\" " +
        "cy=\"12\" r=\"3.8\" /><circle cx=\"12\" cy=\"12\" r=\"1.3\" fill=\"currentColor\" stroke=\"none\" /><path d=\"M13.5" +
        " 9.5h.01\" />";

    /// <summary>Struck-through eye - hidden.</summary>
    public const string EyeOff =
        "<path d=\"M10 4.8A10 10 0 0 1 12 4.5c6.7 0 10.5 7.5 10.5 7.5a17 17 0 0 1-2.6 3.6M6.4 6.4C3.4 8.3 1.5 " +
        "12 1.5 12S5.3 19.5 12 19.5a9.8 9.8 0 0 0 5.6-1.9\" /><path d=\"M14.7 14.7a3.8 3.8 0 0 1-5.4-5.4\" /><pa" +
        "th d=\"m2.5 2.5 19 19\" />";

    // ---------------------------------------------------------------- Media

    /// <summary>Play triangle.</summary>
    public const string Play = "<path d=\"m7 4 13 8-13 8V4Z\" />";

    /// <summary>Pause bars.</summary>
    public const string Pause = "<path d=\"M8 4v16M16 4v16\" />";

    /// <summary>Stop square.</summary>
    public const string Stop = "<rect x=\"5\" y=\"5\" width=\"14\" height=\"14\" rx=\"1\" />";

    /// <summary>Skip to the previous track.</summary>
    public const string SkipBack = "<path d=\"M19 5v14L8 12l11-7Z\" /><path d=\"M5 5v14\" />";

    /// <summary>Skip to the next track.</summary>
    public const string SkipForward = "<path d=\"M5 5v14l11-7L5 5Z\" /><path d=\"M19 5v14\" />";

    /// <summary>Speaker with waves.</summary>
    public const string Volume =
        "<path d=\"M3 9.5a1 1 0 0 1 1-1h3.5L12 4v16l-4.5-4.5H4a1 1 0 0 1-1-1Z\" /><path d=\"M7.5 8.5v7\" stroke-w" +
        "idth=\"1.3\" /><path d=\"M15.5 9a4.2 4.2 0 0 1 0 6M18.5 6a8.5 8.5 0 0 1 0 12\" />";

    /// <summary>Muted speaker.</summary>
    public const string VolumeOff = "<path d=\"M4 9h3l5-4v14l-5-4H4V9Z\" /><path d=\"m16 10 5 4M21 10l-5 4\" />";

    /// <summary>Microphone.</summary>
    public const string Microphone =
        "<rect x=\"8.5\" y=\"2\" width=\"7\" height=\"12\" rx=\"3.5\" /><path d=\"M8.5 6.5h2.5M8.5 9.5h2.5\" stroke-width" +
        "=\"1.4\" /><path d=\"M5 11a7 7 0 0 0 14 0\" /><path d=\"M12 18v4M8.5 22h7\" />";

    /// <summary>Still camera.</summary>
    public const string Camera =
        "<path d=\"M2 9a2 2 0 0 1 2-2h2.5l1.6-2.4A1.5 1.5 0 0 1 9.3 4h5.4a1.5 1.5 0 0 1 1.2.6L17.5 7H20a2 2 0 " +
        "0 1 2 2v9a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2Z\" /><circle cx=\"12\" cy=\"13\" r=\"4.2\" /><circle cx=\"12\" cy=\"13" +
        "\" r=\"1.8\" stroke-width=\"1.5\" /><path d=\"M18.5 10h.01M5 7V5.5\" />";

    /// <summary>Video camera.</summary>
    public const string Video =
        "<rect x=\"2\" y=\"6\" width=\"14\" height=\"12\" rx=\"2\" /><path d=\"m16 10.5 5.2-3.2a.5.5 0 0 1 .8.4v8.6a.5.5" +
        " 0 0 1-.8.4L16 13.5\" /><circle cx=\"6\" cy=\"10\" r=\"1.5\" /><path d=\"M10 10h3\" stroke-width=\"1.4\" />";

    // ---------------------------------------------------------------- Size and zoom

    /// <summary>Arrows to the corners - maximise.</summary>
    public const string Maximize = "<path d=\"M9 3H3v6M21 9V3h-6M15 21h6v-6M3 15v6h6\" />";

    /// <summary>Arrows to the centre - minimise.</summary>
    public const string Minimize = "<path d=\"M3 9h6V3M15 3v6h6M21 15h-6v6M9 21v-6H3\" />";

    /// <summary>Magnifier with a plus - zoom in.</summary>
    public const string ZoomIn = "<circle cx=\"11\" cy=\"11\" r=\"7\" /><path d=\"m16 16 5 5\" /><path d=\"M11 8v6M8 11h6\" />";

    /// <summary>Magnifier with a minus - zoom out.</summary>
    public const string ZoomOut = "<circle cx=\"11\" cy=\"11\" r=\"7\" /><path d=\"m16 16 5 5\" /><path d=\"M8 11h6\" />";

    // ---------------------------------------------------------------- Industry, energy and work
    // From Lucide (lucide-static 1.78.0, ISC licence, https://lucide.dev).

    /// <summary>Arrow pointing right - next, continue.</summary>
    public const string ArrowRight = "<path d=\"M5 12h14\" /><path d=\"m12 5 7 7-7 7\" />";

    /// <summary>Arrow pointing left - back.</summary>
    public const string ArrowLeft = "<path d=\"m12 19-7-7 7-7\" /><path d=\"M19 12H5\" />";

    /// <summary>Factory with chimneys - manufacturing, industry.</summary>
    public const string Factory =
        "<path d=\"M2 21.5V11l5 3v-3l5 3v-3l5 3V3.5h3.5v18Z\" /><path d=\"M1 21.5h22\" /><path d=\"M5.5 17h2M10.5 " +
        "17h2\" /><path d=\"M17 7h3.5\" stroke-width=\"1.4\" /><path d=\"M14 4.5c0-1.2 1-1.2 1-2.2\" stroke-width=\"1" +
        ".4\" />";

    /// <summary>Electric-vehicle charging station.</summary>
    public const string EvCharger =
        "<path d=\"M3.5 21.5V5a2 2 0 0 1 2-2h7a2 2 0 0 1 2 2v16.5\" /><path d=\"M2 21.5h14\" /><rect x=\"5.5\" y=\"5" +
        "\" width=\"7\" height=\"4\" rx=\".8\" stroke-width=\"1.4\" /><path d=\"m10 11.5-2 3h2.5l-2 3\" stroke-width=\"1." +
        "5\" /><path d=\"M14.5 8h2a2 2 0 0 1 2 2v6.5a1.5 1.5 0 0 0 3 0V9l-2-2.5\" /><path d=\"M19 4.5v2M21 4.5v2\"" +
        " stroke-width=\"1.4\" />";

    /// <summary>Plug with a spark - electrical services, power on.</summary>
    public const string PlugZap =
        "<path d=\"M9 2.5v4M15 2.5v4\" /><path d=\"M5.5 6.5h13V10a6.5 6.5 0 0 1-13 0Z\" /><path d=\"M12 16.5v5\" />" +
        "<path d=\"m12.5 8.5-2 3h3l-2 3\" stroke-width=\"1.5\" />";

    /// <summary>Electrical plug.</summary>
    public const string Plug =
        "<path d=\"M9 2.5v4.5M15 2.5v4.5\" /><path d=\"M5.5 7h13v3.5a6.5 6.5 0 0 1-13 0Z\" /><path d=\"M12 17v4.5\"" +
        " /><path d=\"M9.5 11.5h5\" stroke-width=\"1.4\" />";

    /// <summary>Pulled plug - power off, disconnected.</summary>
    public const string Unplug =
        "<path d=\"m19 5 3-3\" />" +
        "<path d=\"m2 22 3-3\" />" +
        "<path d=\"M6.3 20.3a2.4 2.4 0 0 0 3.4 0L12 18l-6-6-2.3 2.3a2.4 2.4 0 0 0 0 3.4Z\" />" +
        "<path d=\"M7.5 13.5 10 11\" />" +
        "<path d=\"M10.5 16.5 13 14\" />" +
        "<path d=\"m12 6 6 6 2.3-2.3a2.4 2.4 0 0 0 0-3.4l-2.6-2.6a2.4 2.4 0 0 0-3.4 0Z\" />";

    /// <summary>Wrench - build, maintenance, tools.</summary>
    public const string Wrench =
        "<path d=\"M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.8-3.8a6 6 0 0 1-7.9 7.9l-6.9 6.9a2.1 2." +
        "1 0 0 1-3-3l6.9-6.9a6 6 0 0 1 7.9-7.9Z\" /><circle cx=\"5.2\" cy=\"18.8\" r=\".8\" fill=\"currentColor\" stro" +
        "ke=\"none\" />";

    /// <summary>Hard hat - engineering, site safety.</summary>
    public const string HardHat =
        "<path d=\"M2.5 18.5h19v-1.5a1.5 1.5 0 0 0-1.5-1.5H4A1.5 1.5 0 0 0 2.5 17Z\" /><path d=\"M4.5 15.5V14a7." +
        "5 7.5 0 0 1 15 0v1.5\" /><path d=\"M10 6.7V5a1 1 0 0 1 1-1h2a1 1 0 0 1 1 1v1.7\" /><path d=\"M10 6.7V11M" +
        "14 6.7V11\" stroke-width=\"1.4\" />";

    /// <summary>Roadworks barrier - under construction.</summary>
    public const string Construction =
        "<rect x=\"2\" y=\"5\" width=\"20\" height=\"8\" rx=\"1\" /><path d=\"m6 5-4 4.5M11.5 5 5 13M17 5l-6.5 8M22 6.5 " +
        "16 13\" stroke-width=\"1.5\" /><path d=\"M5 13v8M19 13v8M3 21h4M17 21h4\" /><path d=\"M5 5V3M19 5V3\" />";

    /// <summary>Connected nodes - a network or hub.</summary>
    public const string Network =
        "<rect x=\"9\" y=\"2\" width=\"6\" height=\"5\" rx=\"1\" /><rect x=\"2\" y=\"17\" width=\"6\" height=\"5\" rx=\"1\" /><re" +
        "ct x=\"16\" y=\"17\" width=\"6\" height=\"5\" rx=\"1\" /><rect x=\"9\" y=\"17\" width=\"6\" height=\"5\" rx=\"1\" /><pat" +
        "h d=\"M12 7v10M5 17v-3.5h14V17\" /><path d=\"M11 4.5h.01M13 4.5h.01\" stroke-width=\"1.5\" />";

    /// <summary>Solar panel.</summary>
    public const string SolarPanel =
        "<path d=\"M4.5 3.5h15l2.5 10H2Z\" /><path d=\"M2.9 8.5h18.2M9.2 3.5l-1 10M14.8 3.5l1 10\" stroke-width=\"" +
        "1.4\" /><path d=\"M12 13.5v5M8 21.5h8M9 18.5h6\" />";

    /// <summary>Battery with a charging bolt.</summary>
    public const string BatteryCharging =
        "<path d=\"M7.5 17H4a2 2 0 0 1-2-2V9a2 2 0 0 1 2-2h3M14.5 7H17a2 2 0 0 1 2 2v6a2 2 0 0 1-2 2h-3\" /><pa" +
        "th d=\"M21.5 10.5v3\" /><path d=\"m11.5 5.5-3 6.5h5l-3 6.5\" />";

    /// <summary>Headset - support agent, help desk.</summary>
    public const string Headset =
        "<path d=\"M3.5 14v-2a8.5 8.5 0 0 1 17 0v2\" /><rect x=\"2.5\" y=\"13\" width=\"4.5\" height=\"6.5\" rx=\"2\" /><" +
        "rect x=\"17\" y=\"13\" width=\"4.5\" height=\"6.5\" rx=\"2\" /><path d=\"M19.5 19.5v.5a2.5 2.5 0 0 1-2.5 2.5h-3" +
        "\" /><rect x=\"10.5\" y=\"21\" width=\"3.5\" height=\"2\" rx=\"1\" fill=\"currentColor\" stroke=\"none\" />";

    /// <summary>Briefcase - work, jobs, business.</summary>
    public const string Briefcase =
        "<rect x=\"2\" y=\"7\" width=\"20\" height=\"13.5\" rx=\"2\" /><path d=\"M8.5 7V5a1.5 1.5 0 0 1 1.5-1.5h4A1.5 1." +
        "5 0 0 1 15.5 5v2\" /><path d=\"M2 12.5h8M14 12.5h8\" /><rect x=\"10\" y=\"11\" width=\"4\" height=\"3.5\" rx=\"." +
        "8\" />";

    /// <summary>Office building - company, business.</summary>
    public const string Building =
        "<path d=\"M4 21.5V4a1.5 1.5 0 0 1 1.5-1.5h9A1.5 1.5 0 0 1 16 4v17.5\" /><path d=\"M16 9.5h2.5A1.5 1.5 0" +
        " 0 1 20 11v10.5M2.5 21.5h19\" /><path d=\"M7.5 6h.01M10 6h.01M12.5 6h.01M7.5 9.5h.01M10 9.5h.01M12.5 9" +
        ".5h.01M7.5 13h.01M10 13h.01M12.5 13h.01M18 13h.01M18 16.5h.01\" /><path d=\"M8.5 21.5v-4h3v4\" />";

    /// <summary>Rocket - launch, getting started.</summary>
    public const string Rocket =
        "<path d=\"M12 2c3 2.3 4.5 5.6 4.5 9.5V17h-9v-5.5C7.5 7.6 9 4.3 12 2Z\" /><circle cx=\"12\" cy=\"9.5\" r=\"1" +
        ".8\" /><path d=\"M7.5 13 4.5 16v3l3-2M16.5 13l3 3v3l-3-2\" /><path d=\"M10 20c0 1 1 1.6 2 2.3 1-.7 2-1.3" +
        " 2-2.3\" /><path d=\"M12 17v1.5\" />";

    /// <summary>Receipt - invoice, billing.</summary>
    public const string Receipt =
        "<path d=\"M4.5 2.5h15v19l-2.5-1.5-2.5 1.5-2.5-1.5-2.5 1.5L7 20l-2.5 1.5Z\" /><path d=\"M14.5 6.8c-.4-.6" +
        "-1.3-1-2.5-1-1.5 0-2.5.7-2.5 1.7 0 2.2 5 1 5 3.3 0 1-1 1.7-2.5 1.7-1.2 0-2.1-.4-2.5-1M12 4.8v1M12 12" +
        ".5v1\" stroke-width=\"1.4\" /><path d=\"M8 16h8\" stroke-width=\"1.3\" />";

    /// <summary>Light bulb - tips, ideas.</summary>
    public const string Lightbulb =
        "<path d=\"M9 18v-1.6c0-1-.5-1.8-1.2-2.5a6.5 6.5 0 1 1 8.4 0c-.7.7-1.2 1.5-1.2 2.5V18Z\" /><path d=\"M9." +
        "5 20.5h5M10.5 22.5h3\" /><path d=\"M10 13l1-3h2l1 3\" stroke-width=\"1.3\" /><path d=\"M8 8.5a4 4 0 0 1 2." +
        "5-3\" stroke-width=\"1.3\" />";

    /// <summary>Badge with a checkmark - verified.</summary>
    public const string BadgeCheck =
        "<path d=\"M12 2.2 14.5 4l3.1-.1.9 2.9 2.5 1.9-1 3 1 3-2.5 1.9-.9 2.9-3.1-.1L12 21.8 9.5 20l-3.1.1-.9-" +
        "2.9L3 15.3l1-3-1-3 2.5-1.9.9-2.9 3.1.1Z\" /><path d=\"m8.5 12 2.5 2.5 4.5-5\" />";

    /// <summary>Clipboard with a checkmark - fact check, done list.</summary>
    public const string ClipboardCheck =
        "<path d=\"M8.5 4.5H6A1.5 1.5 0 0 0 4.5 6v14A1.5 1.5 0 0 0 6 21.5h12a1.5 1.5 0 0 0 1.5-1.5V6A1.5 1.5 0" +
        " 0 0 18 4.5h-2.5\" /><rect x=\"8.5\" y=\"2.5\" width=\"7\" height=\"4\" rx=\"1\" /><path d=\"m8.5 14 2.5 2.5 4.5" +
        "-5\" /><path d=\"M12 4.5h.01\" />";

    /// <summary>Ruler - measurement, architecture.</summary>
    public const string Ruler =
        "<path d=\"M21.3 15.3a2.4 2.4 0 0 1 0 3.4l-2.6 2.6a2.4 2.4 0 0 1-3.4 0L2.7 8.7a2.41 2.41 0 0 1 0-3.4l2.6-2.6a2.41 2.41 0 0 1 3.4 0Z\" />" +
        "<path d=\"m14.5 12.5 2-2\" />" +
        "<path d=\"m11.5 9.5 2-2\" />" +
        "<path d=\"m8.5 6.5 2-2\" />" +
        "<path d=\"m17.5 15.5 2-2\" />";

    /// <summary>Magnifier with a cross - no results, not found.</summary>
    public const string SearchX =
        "<path d=\"m13.5 8.5-5 5\" />" +
        "<path d=\"m8.5 8.5 5 5\" />" +
        "<circle cx=\"11\" cy=\"11\" r=\"8\" />" +
        "<path d=\"m21 21-4.3-4.3\" />";

    /// <summary>Clock with a turning arrow - history, recent activity.</summary>
    public const string History =
        "<path d=\"M3 12a9 9 0 1 0 2.6-6.4L3 8\" /><path d=\"M3 3v5h5\" /><path d=\"M12 7v5l3.5 2\" /><path d=\"M12 " +
        "3.5v.5M20.5 12h-.5M12 20.5V20\" stroke-width=\"1.4\" />";

    // ---------------------------------------------------------------- Navigation and status

    /// <summary>Double chevron left - first page.</summary>
    public const string ChevronsLeft = "<path d=\"m11 17-5-5 5-5\" /><path d=\"m18 17-5-5 5-5\" />";

    /// <summary>Double chevron right - last page.</summary>
    public const string ChevronsRight = "<path d=\"m13 17 5-5-5-5\" /><path d=\"m6 17 5-5-5-5\" />";

    /// <summary>Arrow pointing up.</summary>
    public const string ArrowUp = "<path d=\"M12 19V5\" /><path d=\"m5 12 7-7 7 7\" />";

    /// <summary>Arrow pointing down.</summary>
    public const string ArrowDown = "<path d=\"M12 5v14\" /><path d=\"m19 12-7 7-7-7\" />";

    /// <summary>Arrow pointing up and right - open, go to.</summary>
    public const string ArrowUpRight = "<path d=\"M7 17 17 7\" /><path d=\"M8 7h9v9\" />";

    /// <summary>Spinner rays - loading. Spin it with CSS.</summary>
    public const string Loader = "<path d=\"M12 3v3M12 18v3M3 12h3M18 12h3M5.6 5.6l2.1 2.1M16.3 16.3l2.1 2.1" +
        "M5.6 18.4l2.1-2.1M16.3 7.7l2.1-2.1\" />";

    /// <summary>Question mark in a circle - help.</summary>
    public const string Help = "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .9-1 1.6v.6\" />" +
        "<path d=\"M12 17v.5\" />";

    // ---------------------------------------------------------------- Accounts

    /// <summary>Arrow into a door - sign in.</summary>
    public const string LogIn = "<path d=\"M14 3h5a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-5\" /><path d=\"M3 12h12\" />" +
        "<path d=\"m11 8 4 4-4 4\" />";

    /// <summary>Arrow out of a door - sign out.</summary>
    public const string LogOut = "<path d=\"M10 3H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h5\" /><path d=\"M9 12h12\" />" +
        "<path d=\"m17 8 4 4-4 4\" />";

    /// <summary>Two people - team, group, members.</summary>
    public const string Users =
        "<circle cx=\"9\" cy=\"8\" r=\"4\" /><path d=\"M2 21v-1a5.5 5.5 0 0 1 5.5-5.5h3A5.5 5.5 0 0 1 16 20v1\" /><pa" +
        "th d=\"m7.5 14.5 1.5 2 1.5-2\" stroke-width=\"1.4\" /><path d=\"M15.5 4.3a4 4 0 0 1 0 7.4\" /><path d=\"M18" +
        ".5 14.8A5.5 5.5 0 0 1 22 20v1\" />";

    /// <summary>Person with a plus - invite, add user.</summary>
    public const string UserPlus =
        "<circle cx=\"9\" cy=\"8\" r=\"4\" /><path d=\"M2 21v-1a5.5 5.5 0 0 1 5.5-5.5h3A5.5 5.5 0 0 1 16 20v1\" /><pa" +
        "th d=\"m7.5 14.5 1.5 2 1.5-2\" stroke-width=\"1.4\" /><circle cx=\"19\" cy=\"8\" r=\"3.5\" stroke-width=\"1.5\" " +
        "/><path d=\"M19 6.3v3.4M17.3 8h3.4\" stroke-width=\"1.5\" />";

    // ---------------------------------------------------------------- Dashboards

    /// <summary>Bar chart.</summary>
    public const string BarChart = "<path d=\"M3 3v18h18\" /><path d=\"M8 17v-5M13 17V7M18 17v-8\" />";

    /// <summary>Line chart.</summary>
    public const string LineChart = "<path d=\"M3 3v18h18\" /><path d=\"m7 15 4-5 3 3 5-6\" />";

    /// <summary>Pie chart.</summary>
    public const string PieChart = "<path d=\"M21 12A9 9 0 1 1 12 3v9Z\" /><path d=\"M15 3.5A9 9 0 0 1 20.5 9H15Z\" />";

    /// <summary>Dashboard - one tall and three short panels.</summary>
    public const string LayoutDashboard = "<rect x=\"3\" y=\"3\" width=\"7\" height=\"10\" rx=\"1\" />" +
        "<rect x=\"14\" y=\"3\" width=\"7\" height=\"6\" rx=\"1\" />" +
        "<rect x=\"14\" y=\"13\" width=\"7\" height=\"8\" rx=\"1\" />" +
        "<rect x=\"3\" y=\"17\" width=\"7\" height=\"4\" rx=\"1\" />";

    /// <summary>Stacked sheets - layers.</summary>
    public const string Layers = "<path d=\"m12 3 9 5-9 5-9-5Z\" /><path d=\"m3 13 9 5 9-5\" />";

    // ---------------------------------------------------------------- Messages and files

    /// <summary>Speech bubble - chat, comments.</summary>
    public const string MessageSquare =
        "<path d=\"M3 5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H8l-5 4.5Z\" /><path d=\"M7.5 8h9M7.5 12h" +
        "6\" stroke-width=\"1.5\" />";

    /// <summary>Paperclip - attachment.</summary>
    public const string Paperclip =
        "<path d=\"m20.5 11.5-8.3 8.3a5.5 5.5 0 0 1-7.8-7.8l8.6-8.6a3.7 3.7 0 0 1 5.2 5.2l-8.6 8.6a1.8 1.8 0 0" +
        " 1-2.6-2.6l7.9-7.9\" />";

    /// <summary>Open folder.</summary>
    public const string FolderOpen =
        "<path d=\"M2.5 18V6A1.5 1.5 0 0 1 4 4.5h5l2 2.5h7.5A1.5 1.5 0 0 1 20 8.5V10\" /><path d=\"M2.5 18 5.6 1" +
        "1.1a1.5 1.5 0 0 1 1.4-1H21a1 1 0 0 1 .9 1.4l-2.8 6.7a2 2 0 0 1-1.8 1.3H4A1.5 1.5 0 0 1 2.5 18Z\" /><p" +
        "ath d=\"M6.5 7.5h3\" stroke-width=\"1.4\" />";

    // ---------------------------------------------------------------- Text editor

    /// <summary>Numbered list.</summary>
    public const string ListOrdered = "<path d=\"M10 6h10M10 12h10M10 18h10\" /><path d=\"M4 5l1-1v4\" />" +
        "<path d=\"M3.5 14h2.5l-2.5 3h2.5\" />";

    /// <summary>Strikethrough "S".</summary>
    public const string Strikethrough = "<path d=\"M4 12h16\" /><path d=\"M16 6.5A4 3 0 0 0 12 4c-2.5 0-4 1.3-4 3 0 1.5 1 2.4 3 3\" />" +
        "<path d=\"M8 17.5A4 3 0 0 0 12 20c2.5 0 4-1.3 4-3 0-.9-.3-1.6-1-2.2\" />";

    /// <summary>Heading "H".</summary>
    public const string Heading = "<path d=\"M6 4v16M18 4v16M6 12h12\" />";

    /// <summary>Quotation marks - block quote.</summary>
    public const string Quote = "<path d=\"M4 11h5v6H4v-6c0-3 1-5 4-6\" /><path d=\"M14 11h5v6h-5v-6c0-3 1-5 4-6\" />";

    /// <summary>Angle brackets - code.</summary>
    public const string Code = "<path d=\"m8 7-5 5 5 5\" /><path d=\"m16 7 5 5-5 5\" />";

    // ---------------------------------------------------------------- Shop and delivery

    /// <summary>Box - package, product, order.</summary>
    public const string Package =
        "<path d=\"M3 7.5 12 3l9 4.5v9L12 21l-9-4.5Z\" /><path d=\"M3 7.5 12 12l9-4.5M12 12v9\" /><path d=\"m7.5 5" +
        ".2 9 4.6V13\" /><path d=\"m14.5 15.5 3-1.5\" stroke-width=\"1.4\" />";

    /// <summary>Lorry - delivery, shipping.</summary>
    public const string Truck =
        "<path d=\"M2 6a1 1 0 0 1 1-1h11a1 1 0 0 1 1 1v10.5H2Z\" /><path d=\"M15 8.5h3.5l3 3.8v4.2H15\" /><path d" +
        "=\"M17 8.5v4h4.3\" stroke-width=\"1.4\" /><circle cx=\"6.5\" cy=\"17.5\" r=\"2.2\" /><circle cx=\"17.5\" cy=\"17." +
        "5\" r=\"2.2\" /><path d=\"M2 16.5h2.3M8.7 16.5h6.6M19.7 16.5h1.8\" />";

    /// <summary>Wallet.</summary>
    public const string Wallet =
        "<path d=\"M19 7V5a1.5 1.5 0 0 0-1.5-1.5H5A2.5 2.5 0 0 0 2.5 6v12A2.5 2.5 0 0 0 5 20.5h14a1.5 1.5 0 0 " +
        "0 1.5-1.5v-3\" /><path d=\"M2.5 6A2.5 2.5 0 0 0 5 8.5h14A1.5 1.5 0 0 1 20.5 10v1\" /><path d=\"M16 11h5." +
        "5v5H16a2.5 2.5 0 0 1 0-5Z\" /><circle cx=\"16.3\" cy=\"13.5\" r=\".9\" fill=\"currentColor\" stroke=\"none\" />";

    // ---------------------------------------------------------------- Feedback and devices

    /// <summary>Thumbs up - like.</summary>
    public const string ThumbsUp =
        "<path d=\"M7 10v11.5\" /><path d=\"M7 10h-2.5A1.5 1.5 0 0 0 3 11.5v8.5A1.5 1.5 0 0 0 4.5 21.5H17.4a2 2 " +
        "0 0 0 2-1.6l1.5-7.5A2 2 0 0 0 19 10h-5.5l.9-4.2A2.3 2.3 0 0 0 12.2 3h-.4L7 10Z\" /><path d=\"M15 14h3." +
        "5M14.5 17.5h3.3\" stroke-width=\"1.3\" />";

    /// <summary>Thumbs down - dislike.</summary>
    public const string ThumbsDown =
        "<path d=\"M17 14V2.5\" /><path d=\"M17 14h2.5a1.5 1.5 0 0 0 1.5-1.5V4a1.5 1.5 0 0 0-1.5-1.5H6.6a2 2 0 0" +
        " 0-2 1.6l-1.5 7.5A2 2 0 0 0 5 14h5.5l-.9 4.2a2.3 2.3 0 0 0 2.2 2.8h.4L17 14Z\" /><path d=\"M9 10h-3.5M" +
        "9.5 6.5H6.2\" stroke-width=\"1.3\" />";

    /// <summary>Two scripts - language, translate.</summary>
    public const string Languages =
        "<path d=\"M2.5 5.5h10M7.5 3v2.5\" /><path d=\"M10.5 5.5c-.6 3.6-3.5 6.8-7.5 8.5M4.5 5.5c.9 2.6 3 5 6 6." +
        "2\" /><path d=\"m11.5 21.5 4.5-11 4.5 11M13.2 17.5h5.6\" />";

    /// <summary>Phone handset seen from the front - mobile.</summary>
    public const string Smartphone =
        "<rect x=\"5.5\" y=\"2\" width=\"13\" height=\"20\" rx=\"2.5\" /><path d=\"M10.5 4.5h3\" /><path d=\"M5.5 6.5h13M5" +
        ".5 17.5h13\" stroke-width=\"1.4\" /><circle cx=\"12\" cy=\"19.8\" r=\".9\" fill=\"currentColor\" stroke=\"none\" " +
        "/>";

    /// <summary>Laptop.</summary>
    public const string Laptop =
        "<path d=\"M4.5 5.5a1.5 1.5 0 0 1 1.5-1.5h12a1.5 1.5 0 0 1 1.5 1.5V15h-15Z\" /><path d=\"M7 6.5h10v6H7Z\"" +
        " stroke-width=\"1.2\" /><path d=\"M2 17.5 4.5 15h15l2.5 2.5V19a1 1 0 0 1-1 1H3a1 1 0 0 1-1-1Z\" /><path " +
        "d=\"M10 17.5h4\" />";

    /// <summary>Keyboard - shortcuts.</summary>
    public const string Keyboard =
        "<rect x=\"2\" y=\"5.5\" width=\"20\" height=\"13\" rx=\"2\" /><path d=\"M5.5 9h.01M8.5 9h.01M11.5 9h.01M14.5 9h" +
        ".01M18.5 9h.01M6.5 12h.01M9.5 12h.01M12.5 12h.01M15.5 12h.01M18 12h.01\" /><path d=\"M7.5 15.3h9\" />";

    // ---------------------------------------------------------------- Fun

    /// <summary>Smiling face.</summary>
    public const string Smile =
        "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path d=\"M7.5 14a5 5 0 0 0 9 0\" /><path d=\"M9 9h.01M15 9h.01\" />";

    /// <summary>Frowning face.</summary>
    public const string Frown = "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M8 16.5a5 5 0 0 1 8 0M9 9.5v.5M15 9.5v.5\" />";

    /// <summary>Laughing face - eyes shut, mouth open.</summary>
    public const string Laugh =
        "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path d=\"M6.5 12.5h11a5.5 5.5 0 0 1-11 0Z\" /><path d=\"M9.5 16.8a3.5" +
        " 3.5 0 0 1 5 0\" stroke-width=\"1.3\" /><path d=\"m7.5 8 1.8 1.2L7.5 10.4M16.5 8l-1.8 1.2 1.8 1.2\" strok" +
        "e-width=\"1.5\" />";

    /// <summary>Party popper - celebrate, done.</summary>
    public const string PartyPopper =
        "<path d=\"M3.5 20.5 8.5 7l8.5 8.5Z\" /><path d=\"m6.5 12.5 5 5M5.2 16.3l2.5 2.5\" stroke-width=\"1.4\" /><" +
        "path d=\"M13 3.5c.5 1.5 0 3-1.5 3.5M20.5 11c-1.5-.5-3 0-3.5 1.5M15 8.5l4.5-4.5\" /><path d=\"M16.5 2.5h" +
        ".01M21.5 7h.01M21 15h.01M10 2.5h.01\" />";

    /// <summary>Ghost - empty, gone, spooky.</summary>
    public const string Ghost =
        "<path d=\"M5 21.5V10a7 7 0 0 1 14 0v11.5l-2.3-1.8-2.4 1.8-2.3-1.8-2.3 1.8-2.4-1.8Z\" /><path d=\"M9.5 9" +
        ".5v1.5M14.5 9.5v1.5\" /><path d=\"M10.5 14.5a2 2 0 0 0 3 0\" stroke-width=\"1.4\" />";

    /// <summary>Crown - top, winner, premium.</summary>
    public const string Crown =
        "<path d=\"M3 7.5 7.5 12 12 5l4.5 7L21 7.5 19 18H5Z\" /><path d=\"M5 21h14\" /><circle cx=\"12\" cy=\"3.5\" r" +
        "=\"1\" /><circle cx=\"2.5\" cy=\"6.5\" r=\"1\" /><circle cx=\"21.5\" cy=\"6.5\" r=\"1\" /><path d=\"M9 15h.01M12 15" +
        "h.01M15 15h.01\" />";

    /// <summary>Coffee cup - break, buy me a coffee.</summary>
    public const string Coffee =
        "<path d=\"M4.5 9h12v6a5 5 0 0 1-5 5h-2a5 5 0 0 1-5-5Z\" /><path d=\"M16.5 10.5h1.5a2.5 2.5 0 0 1 0 5h-2" +
        "\" /><path d=\"M2.5 21.5h16\" /><path d=\"M8 2.5c-1 1.2 1 2 0 3.5M11.5 2.5c-1 1.2 1 2 0 3.5M15 2.5c-1 1." +
        "2 1 2 0 3.5\" stroke-width=\"1.5\" />";

    // ---------------------------------------------------------------- Themed groups

    /// <summary>Roads and traffic.</summary>
    public static class Road
    {
        /// <summary>A road running into the distance.</summary>
        public const string Highway =
            "<path d=\"M7.5 2.5 3 21.5M16.5 2.5l4.5 19\" /><path d=\"M12 3v2.5M12 9v3M12 15.5V19\" /><path d=\"M1.5 21" +
            ".5h21\" stroke-width=\"1.3\" />";

        /// <summary>Traffic light.</summary>
        public const string TrafficLight =
            "<rect x=\"7\" y=\"2\" width=\"10\" height=\"17\" rx=\"2.5\" /><circle cx=\"12\" cy=\"6\" r=\"1.8\" /><circle cx=\"12\"" +
            " cy=\"10.5\" r=\"1.8\" /><circle cx=\"12\" cy=\"15\" r=\"1.8\" fill=\"currentColor\" stroke=\"none\" /><path d=\"M7" +
            " 5H4.5L7 7.5M7 9.5H4.5L7 12M17 5h2.5L17 7.5M17 9.5h2.5L17 12\" stroke-width=\"1.3\" /><path d=\"M12 19v3" +
            "\" />";

        /// <summary>Octagonal stop sign.</summary>
        public const string StopSign =
            "<path d=\"M8.2 2h7.6L22 8.2v7.6L15.8 22H8.2L2 15.8V8.2Z\" /><path d=\"M8.2 4.5h7.6l3.7 3.7v7.6l-3.7 3.7" +
            "H8.2l-3.7-3.7V8.2Z\" stroke-width=\"1\" /><path stroke-width=\"1.1\" d=\"M5.6 13.6c.1.5.6.8 1.1.8.6 0 1.1-" +
            ".3 1.1-.9s-.5-.8-1.1-.9-1.1-.3-1.1-.9.5-.9 1-.9.9.2 1 .7M8.7 10.4h2.2M9.8 10.4v4\" /><ellipse cx=\"12." +
            "9\" cy=\"12.4\" rx=\"1.05\" ry=\"2\" stroke-width=\"1.1\" /><path stroke-width=\"1.1\" d=\"M15.2 14.4v-4h1.1a1 1" +
            " 0 0 1 0 2.1h-1.1\" />";

        /// <summary>Traffic cone - roadworks.</summary>
        public const string RoadCone =
            "<path d=\"M9.8 3a1 1 0 0 1 1-.8h2.4a1 1 0 0 1 1 .8l3.8 16H6Z\" /><path d=\"M8.7 9h6.6M7.6 14h8.8\" strok" +
            "e-width=\"2.6\" /><path d=\"M3.5 19h17v2.5h-17Z\" />";

        /// <summary>Car, side on.</summary>
        public const string Car =
            "<path d=\"M5 16H3.5A1.5 1.5 0 0 1 2 14.5v-2.2a1.5 1.5 0 0 1 1.1-1.5L6.5 10l2.6-3.3A2 2 0 0 1 10.7 6h4" +
            ".1a2 2 0 0 1 1.5.7L19 10l1.8.6a1.5 1.5 0 0 1 1.2 1.5v2.4a1.5 1.5 0 0 1-1.5 1.5H19\" /><circle cx=\"7\" " +
            "cy=\"16\" r=\"2\" /><circle cx=\"17\" cy=\"16\" r=\"2\" /><path d=\"M9 16h6\" />";

        /// <summary>Car lifting off the ground - a flying car.</summary>
        public const string FlyingCar =
            "<g transform=\"translate(3 1) scale(.82) rotate(-10 12 12)\"><path d=\"M5 16H3.5A1.5 1.5 0 0 1 2 14.5v-" +
            "2.2a1.5 1.5 0 0 1 1.1-1.5L6.5 10l2.6-3.3A2 2 0 0 1 10.7 6h4.1a2 2 0 0 1 1.5.7L19 10l1.8.6a1.5 1.5 0 " +
            "0 1 1.2 1.5v2.4a1.5 1.5 0 0 1-1.5 1.5H19\" /><circle cx=\"7\" cy=\"16\" r=\"2\" /><circle cx=\"17\" cy=\"16\" r" +
            "=\"2\" /><path d=\"M9 16h6\" /></g><path d=\"M1.5 20a2 2 0 0 1 3.2-1.6 2 2 0 0 1 3.3 1.1\" /><path d=\"M1.5" +
            " 13h3M2 9.5h3\" />";

        /// <summary>Bus, front on.</summary>
        public const string Bus =
            "<rect x=\"3.5\" y=\"2.5\" width=\"17\" height=\"16\" rx=\"3\" /><path d=\"M3.5 11.5h17M3.5 6h17\" /><path d=\"M12" +
            " 6v5.5\" stroke-width=\"1.4\" /><path d=\"M7 15h.01M17 15h.01\" /><path d=\"M6 18.5v2.5h2.5v-2.5M15.5 18.5" +
            "v2.5H18v-2.5\" /><path d=\"M2 8v3M22 8v3\" />";

        /// <summary>Fuel pump.</summary>
        public const string Fuel =
            "<path d=\"M3.5 21.5V4.5a2 2 0 0 1 2-2h6a2 2 0 0 1 2 2v17\" /><path d=\"M2 21.5h13\" /><rect x=\"5.5\" y=\"5" +
            "\" width=\"6\" height=\"4.5\" rx=\".8\" stroke-width=\"1.4\" /><path d=\"M13.5 10.5h2a2 2 0 0 1 2 2v4a1.5 1.5 " +
            "0 0 0 3 0v-8L18 6\" /><path d=\"M20.5 9.5h-1.5\" /><path d=\"M8.5 13v3\" stroke-width=\"1.4\" />";

        /// <summary>Parking sign.</summary>
        public const string Parking =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"3\" /><path d=\"M9 17V7h4a3 3 0 0 1 0 6H9\" />";

        /// <summary>Yield / give-way sign.</summary>
        public const string Yield =
            "<path d=\"M3.6 3h16.8a2 2 0 0 1 1.7 3L13.7 20.6a2 2 0 0 1-3.4 0L1.9 6a2 2 0 0 1 1.7-3Z\" /><path d=\"M7" +
            ".5 7h9L12 15Z\" />";

        /// <summary>No-entry sign.</summary>
        public const string NoEntry =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path fill=\"currentColor\" stroke=\"none\" d=\"M5.5 10h13a1 1 0 0 1 1 1" +
            "v2a1 1 0 0 1-1 1h-13a1 1 0 0 1-1-1v-2a1 1 0 0 1 1-1Z\" />";

        /// <summary>Speed-limit sign (50). The other limits are SpeedLimit70 to SpeedLimit150.</summary>
        public const string SpeedLimit =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M11.20 9.00L8.77 9.00L8.53 11.70C8.95 11.34 9.40 11.16 9.85 11.16C10.75 11.16 11.35 12" +
            ".12 11.35 13.14C11.35 14.40 10.69 15.00 9.85 15.00C9.25 15.00 8.71 14.70 8.35 14.16M14.15 9.00C13.10" +
            " 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.0" +
            "0C15.65 10.50 15.20 9.00 14.15 9.00Z\" />";

        /// <summary>Speed-limit sign, 30.</summary>
        public const string SpeedLimit30 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.50 9.72C8.89 9.18 9.34 9.00 9.85 9.00C10.75 9.00 11.20 9.84 11.20 10.62C11.20 11.46" +
            " 10.69 11.94 9.61 11.94C10.81 11.94 11.35 12.72 11.35 13.56C11.35 14.52 10.69 15.00 9.85 15.00C9.25 " +
            "15.00 8.71 14.70 8.35 14.16M14.15 9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14" +
            ".15 15.00C15.20 15.00 15.65 13.50 15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\" />";

        /// <summary>Speed-limit sign, 50.</summary>
        public const string SpeedLimit50 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M11.20 9.00L8.77 9.00L8.53 11.70C8.95 11.34 9.40 11.16 9.85 11.16C10.75 11.16 11.35 12" +
            ".12 11.35 13.14C11.35 14.40 10.69 15.00 9.85 15.00C9.25 15.00 8.71 14.70 8.35 14.16M14.15 9.00C13.10" +
            " 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.0" +
            "0C15.65 10.50 15.20 9.00 14.15 9.00Z\" />";

        /// <summary>Speed-limit sign, 70.</summary>
        public const string SpeedLimit70 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.35 9.00L11.35 9.00L9.31 15.00M14.15 9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 1" +
            "3.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\"" +
            " />";

        /// <summary>Speed-limit sign, 80.</summary>
        public const string SpeedLimit80 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M9.85 11.82C8.95 11.82 8.53 11.16 8.53 10.38C8.53 9.54 9.10 9.00 9.85 9.00C10.60 9.00 " +
            "11.17 9.54 11.17 10.38C11.17 11.16 10.75 11.82 9.85 11.82C8.83 11.82 8.35 12.66 8.35 13.56C8.35 14.4" +
            "0 8.95 15.00 9.85 15.00C10.75 15.00 11.35 14.40 11.35 13.56C11.35 12.66 10.87 11.82 9.85 11.82ZM14.1" +
            "5 9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.5" +
            "0 15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\" />";

        /// <summary>Speed-limit sign, 90.</summary>
        public const string SpeedLimit90 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M11.35 11.16C11.35 12.42 10.75 13.20 9.85 13.20C8.95 13.20 8.35 12.36 8.35 11.10C8.35 " +
            "9.84 8.95 9.00 9.85 9.00C10.75 9.00 11.35 9.84 11.35 11.16L11.35 12.72C11.35 14.16 10.75 15.00 9.85 " +
            "15.00C9.25 15.00 8.71 14.64 8.50 13.98M14.15 9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13." +
            "10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\" />";

        /// <summary>Speed-limit sign, 100.</summary>
        public const string SpeedLimit100 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M12.00 9.40C11.20 9.40 10.85 10.70 10.85 12.00C10.85 1" +
            "3.30 11.20 14.60 12.00 14.60C12.80 14.60 13.15 13.30 13.15 12.00C13.15 10.70 12.80 9.40 12.00 9.40ZM" +
            "15.15 9.40C14.35 9.40 14.00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14.60C15.96 14.60 16.30 " +
            "13.30 16.30 12.00C16.30 10.70 15.96 9.40 15.15 9.40Z\" />";

        /// <summary>Speed-limit sign, 110.</summary>
        public const string SpeedLimit110 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M11.20 10.54L12.28 9.40L12.28 14.60M15.15 9.40C14.35 9" +
            ".40 14.00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14.60C15.96 14.60 16.30 13.30 16.30 12.00C" +
            "16.30 10.70 15.96 9.40 15.15 9.40Z\" />";

        /// <summary>Speed-limit sign, 120.</summary>
        public const string SpeedLimit120 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M10.90 10.54C11.03 9.71 11.47 9.40 12.00 9.40C12.69 9." +
            "40 13.15 10.28 13.15 11.38C13.15 12.52 12.51 13.25 10.85 14.60L13.15 14.60M15.15 9.40C14.35 9.40 14." +
            "00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14.60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 1" +
            "0.70 15.96 9.40 15.15 9.40Z\" />";

        /// <summary>Speed-limit sign, 130.</summary>
        public const string SpeedLimit130 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M10.96 10.02C11.26 9.56 11.61 9.40 12.00 9.40C12.69 9." +
            "40 13.04 10.13 13.04 10.80C13.04 11.53 12.64 11.95 11.82 11.95C12.74 11.95 13.15 12.62 13.15 13.35C1" +
            "3.15 14.18 12.64 14.60 12.00 14.60C11.54 14.60 11.13 14.34 10.85 13.87M15.15 9.40C14.35 9.40 14.00 1" +
            "0.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14.60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.70" +
            " 15.96 9.40 15.15 9.40Z\" />";

        /// <summary>Speed-limit sign, 150.</summary>
        public const string SpeedLimit150 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.3\" stroke-width=\"1.2\" /><path stroke-w" +
            "idth=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M13.04 9.40L11.17 9.40L10.99 11.74C11.31 11.43 11.65 1" +
            "1.27 12.00 11.27C12.69 11.27 13.15 12.10 13.15 12.99C13.15 14.08 12.64 14.60 12.00 14.60C11.54 14.60" +
            " 11.13 14.34 10.85 13.87M15.15 9.40C14.35 9.40 14.00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15" +
            " 14.60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.70 15.96 9.40 15.15 9.40Z\" />";

        /// <summary>End of all speed limits.</summary>
        public const string SpeedLimitEnd =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.1\" d=\"M3.65 16.10L16.10 3.65M4.45 17.43L17.43" +
            " 4.45M5.42 18.58L18.58 5.42M6.57 19.55L19.55 6.57M7.90 20.35L20.35 7.90\" />";

        /// <summary>End of the 30 speed limit.</summary>
        public const string SpeedLimitEnd30 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.50 9.72C8.89 9.18 9.34 9.00 9.85 9.0" +
            "0C10.75 9.00 11.20 9.84 11.20 10.62C11.20 11.46 10.69 11.94 9.61 11.94C10.81 11.94 11.35 12.72 11.35" +
            " 13.56C11.35 14.52 10.69 15.00 9.85 15.00C9.25 15.00 8.71 14.70 8.35 14.16M14.15 9.00C13.10 9.00 12." +
            "65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.00C15.65 1" +
            "0.50 15.20 9.00 14.15 9.00Z\" /><path stroke-width=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5" +
            ".05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.65\" />";

        /// <summary>End of the 50 speed limit.</summary>
        public const string SpeedLimitEnd50 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M11.20 9.00L8.77 9.00L8.53 11.70C8.95 1" +
            "1.34 9.40 11.16 9.85 11.16C10.75 11.16 11.35 12.12 11.35 13.14C11.35 14.40 10.69 15.00 9.85 15.00C9." +
            "25 15.00 8.71 14.70 8.35 14.16M14.15 9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00" +
            " 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\" /><path stroke-" +
            "width=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6" +
            ".65\" />";

        /// <summary>End of the 70 speed limit.</summary>
        public const string SpeedLimitEnd70 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.35 9.00L11.35 9.00L9.31 15.00M14.15 " +
            "9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 " +
            "15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\" /><path stroke-width=\".55\" d=\"M4.39 17.35L17.35 4.39" +
            "M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.65\" />";

        /// <summary>End of the 80 speed limit.</summary>
        public const string SpeedLimitEnd80 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M9.85 11.82C8.95 11.82 8.53 11.16 8.53 " +
            "10.38C8.53 9.54 9.10 9.00 9.85 9.00C10.60 9.00 11.17 9.54 11.17 10.38C11.17 11.16 10.75 11.82 9.85 1" +
            "1.82C8.83 11.82 8.35 12.66 8.35 13.56C8.35 14.40 8.95 15.00 9.85 15.00C10.75 15.00 11.35 14.40 11.35" +
            " 13.56C11.35 12.66 10.87 11.82 9.85 11.82ZM14.15 9.00C13.10 9.00 12.65 10.50 12.65 12.00C12.65 13.50" +
            " 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12.00C15.65 10.50 15.20 9.00 14.15 9.00Z\" /><" +
            "path stroke-width=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 1" +
            "9.61L19.61 6.65\" />";

        /// <summary>End of the 90 speed limit.</summary>
        public const string SpeedLimitEnd90 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M11.35 11.16C11.35 12.42 10.75 13.20 9." +
            "85 13.20C8.95 13.20 8.35 12.36 8.35 11.10C8.35 9.84 8.95 9.00 9.85 9.00C10.75 9.00 11.35 9.84 11.35 " +
            "11.16L11.35 12.72C11.35 14.16 10.75 15.00 9.85 15.00C9.25 15.00 8.71 14.64 8.50 13.98M14.15 9.00C13." +
            "10 9.00 12.65 10.50 12.65 12.00C12.65 13.50 13.10 15.00 14.15 15.00C15.20 15.00 15.65 13.50 15.65 12" +
            ".00C15.65 10.50 15.20 9.00 14.15 9.00Z\" /><path stroke-width=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18" +
            ".18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.65\" />";

        /// <summary>End of the 100 speed limit.</summary>
        public const string SpeedLimitEnd100 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M12.00 " +
            "9.40C11.20 9.40 10.85 10.70 10.85 12.00C10.85 13.30 11.20 14.60 12.00 14.60C12.80 14.60 13.15 13.30 " +
            "13.15 12.00C13.15 10.70 12.80 9.40 12.00 9.40ZM15.15 9.40C14.35 9.40 14.00 10.70 14.00 12.00C14.00 1" +
            "3.30 14.35 14.60 15.15 14.60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.70 15.96 9.40 15.15 9.40Z\"" +
            " /><path stroke-width=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6." +
            "65 19.61L19.61 6.65\" />";

        /// <summary>End of the 110 speed limit.</summary>
        public const string SpeedLimitEnd110 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M11.20 " +
            "10.54L12.28 9.40L12.28 14.60M15.15 9.40C14.35 9.40 14.00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 1" +
            "5.15 14.60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.70 15.96 9.40 15.15 9.40Z\" /><path stroke-wi" +
            "dth=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.6" +
            "5\" />";

        /// <summary>End of the 120 speed limit.</summary>
        public const string SpeedLimitEnd120 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M10.90 " +
            "10.54C11.03 9.71 11.47 9.40 12.00 9.40C12.69 9.40 13.15 10.28 13.15 11.38C13.15 12.52 12.51 13.25 10" +
            ".85 14.60L13.15 14.60M15.15 9.40C14.35 9.40 14.00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14" +
            ".60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.70 15.96 9.40 15.15 9.40Z\" /><path stroke-width=\".5" +
            "5\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.65\" />";

        /// <summary>End of the 130 speed limit.</summary>
        public const string SpeedLimitEnd130 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M10.96 " +
            "10.02C11.26 9.56 11.61 9.40 12.00 9.40C12.69 9.40 13.04 10.13 13.04 10.80C13.04 11.53 12.64 11.95 11" +
            ".82 11.95C12.74 11.95 13.15 12.62 13.15 13.35C13.15 14.18 12.64 14.60 12.00 14.60C11.54 14.60 11.13 " +
            "14.34 10.85 13.87M15.15 9.40C14.35 9.40 14.00 10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14.60C" +
            "15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.70 15.96 9.40 15.15 9.40Z\" /><path stroke-width=\".55\" d" +
            "=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.65\" />";

        /// <summary>End of the 150 speed limit.</summary>
        public const string SpeedLimitEnd150 =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path stroke-width=\"1.4\" d=\"M8.04 10.54L9.13 9.40L9.13 14.60M13.04 " +
            "9.40L11.17 9.40L10.99 11.74C11.31 11.43 11.65 11.27 12.00 11.27C12.69 11.27 13.15 12.10 13.15 12.99C" +
            "13.15 14.08 12.64 14.60 12.00 14.60C11.54 14.60 11.13 14.34 10.85 13.87M15.15 9.40C14.35 9.40 14.00 " +
            "10.70 14.00 12.00C14.00 13.30 14.35 14.60 15.15 14.60C15.96 14.60 16.30 13.30 16.30 12.00C16.30 10.7" +
            "0 15.96 9.40 15.15 9.40Z\" /><path stroke-width=\".55\" d=\"M4.39 17.35L17.35 4.39M5.05 18.18L18.18 5.05" +
            "M5.82 18.95L18.95 5.82M6.65 19.61L19.61 6.65\" />";

        /// <summary>No-parking sign.</summary>
        public const string NoParking =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><path d=\"M10 17V7h3a3 3 0 0 1 0 6h-3\" /><path d=\"m4.9 4.9 14.2 14.2" +
            "\" />";

        /// <summary>One-way sign.</summary>
        public const string OneWay =
            "<rect x=\"2\" y=\"6\" width=\"20\" height=\"12\" rx=\"2\" /><path d=\"M5.5 12h11M13.5 9l3 3-3 3\" />";

        /// <summary>Warning triangle with an exclamation mark.</summary>
        public const string WarningSign =
            "<path d=\"M10.3 3.4 1.9 18a2 2 0 0 0 1.7 3h16.8a2 2 0 0 0 1.7-3L13.7 3.4a2 2 0 0 0-3.4 0Z\" /><path d=" +
            "\"M12 9v5\" /><path d=\"M12 17.5h.01\" />";

        /// <summary>Pedestrian-crossing warning sign.</summary>
        public const string Crossing =
            "<path d=\"M10.3 3.4 1.9 18a2 2 0 0 0 1.7 3h16.8a2 2 0 0 0 1.7-3L13.7 3.4a2 2 0 0 0-3.4 0Z\" /><circle " +
            "cx=\"12.5\" cy=\"8.6\" r=\"1\" fill=\"currentColor\" stroke=\"none\" /><path stroke-width=\"1.5\" d=\"m11 17 1.2-" +
            "3.2-1.7-1.3.8-1.9 1.8 1.4 1.6.4M12.2 13.8l1.6 3.2M10.5 12.5l-1.3 1\" />";

        /// <summary>Railroad crossing (crossbuck on a post).</summary>
        public const string RailroadCrossing =
            "<rect x=\"1.5\" y=\"7\" width=\"21\" height=\"4\" rx=\"1\" transform=\"rotate(32 12 9)\" /><rect x=\"1.5\" y=\"7\" w" +
            "idth=\"21\" height=\"4\" rx=\"1\" transform=\"rotate(-32 12 9)\" /><path d=\"M12 12v10M9.5 22h5\" />";

        /// <summary>Sharp-curve warning sign.</summary>
        public const string SharpCurve =
            "<path d=\"M10.3 3.4 1.9 18a2 2 0 0 0 1.7 3h16.8a2 2 0 0 0 1.7-3L13.7 3.4a2 2 0 0 0-3.4 0Z\" /><path d=" +
            "\"M10 18v-3.5c0-1.5 3-2.5 3-4.5V8.5\" /><path d=\"m11 10 2-2 2 2\" />";

        /// <summary>Signpost with two direction boards.</summary>
        public const string Signpost =
            "<path d=\"M12 2v20M9 22h6\" /><path d=\"M12 4h7l2.5 2.5L19 9h-7\" /><path d=\"M12 11H5l-2.5 2.5L5 16h7\" /" +
            ">";

        /// <summary>Roundabout, from above.</summary>
        public const string Roundabout =
            "<circle cx=\"12\" cy=\"12\" r=\"4\" /><path d=\"M12 2v6M12 16v6M2 12h6M16 12h6\" />";

        /// <summary>Other drawings of the icons above, such as a solid Filled twin.</summary>
        public static class Alt
        {
            /// <summary>StopSign, filled. The solid twin of <see cref="Road.StopSign"/>.</summary>
            public const string StopSignFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M1 8.2 1 15.8 1.08 16.18 1.29 16.51 7" +
                ".49 22.71 7.82 22.92 8.2 23 15.8 23 16.18 22.92 16.51 22.71 22.71 16.51 22.92 16.18 23 15.8 23 8.2 2" +
                "2.92 7.82 22.71 7.49 16.51 1.29 16.18 1.08 15.8 1 8.2 1 7.82 1.08 7.49 1.29 1.29 7.49 1.08 7.82ZM8.2" +
                " 3.5 15.8 3.5 16.18 3.58 16.51 3.79 20.21 7.49 20.42 7.82 20.5 8.2 20.5 15.8 20.42 16.18 20.21 16.51" +
                " 16.51 20.21 16.18 20.42 15.8 20.5 8.2 20.5 7.82 20.42 7.49 20.21 3.79 16.51 3.58 16.18 3.5 15.8 3.5" +
                " 8.2 3.58 7.82 3.79 7.49 7.49 3.79 7.82 3.58ZM5.5 10.1 6.13 9.85 6.68 9.8 7.27 9.89 7.75 10.1 7.87 9" +
                ".84 8.14 9.57 8.5 9.42 8.7 9.4 11.1 9.42 11.46 9.57 11.75 9.88 12.29 9.52 12.65 9.42 12.96 9.4 13.34" +
                " 9.46 13.67 9.6 13.96 9.8 14.25 10.1 14.49 9.69 14.82 9.48 15.2 9.4 16.37 9.4 16.89 9.49 17.49 9.79 " +
                "17.96 10.26 18.22 10.73 18.32 11.12 18.34 11.65 18.26 12.04 18.04 12.53 17.7 12.94 17.27 13.26 16.77" +
                " 13.45 16.2 13.5 16.2 14.4 16.12 14.78 15.91 15.11 15.76 15.23 15.4 15.38 15.2 15.4 15 15.38 14.64 1" +
                "5.23 14.37 14.96 14.25 14.7 13.96 15 13.67 15.2 13.34 15.34 13.03 15.39 12.65 15.38 12.29 15.28 11.9" +
                "8 15.11 11.72 14.89 11.45 14.58 11.26 14.26 10.96 13.4 10.85 12.38 10.96 11.39 10.8 11.4 10.8 14.4 1" +
                "0.72 14.78 10.51 15.11 10.18 15.32 10 15.38 9.6 15.38 9.24 15.23 8.97 14.96 8.82 14.6 8.8 11.4 8.59 " +
                "11.39 8.54 11.85 8.28 12.23 8.49 12.48 8.67 12.82 8.77 13.17 8.8 13.61 8.68 14.17 8.43 14.62 8 15.03" +
                " 7.37 15.31 6.91 15.39 6.39 15.38 5.91 15.26 5.5 15.06 5.5 15.39 8.61 18.5 15.39 18.5 18.5 15.39 18." +
                "5 8.61 15.39 5.5 8.61 5.5 5.5 8.61ZM12.9 11.88 12.85 12.5 12.9 12.92 12.95 12.4ZM16.2 11.5 16.32 11." +
                "49 16.34 11.43 16.2 11.4Z\" />";

            /// <summary>TrafficLight, filled. The solid twin of <see cref="Road.TrafficLight"/>.</summary>
            public const string TrafficLightFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M8.79 1.07 8.34 1.2 7.78 1.45 7.34 1." +
                "74 7 2.05 6.61 2.53 6.38 2.92 6.18 3.41 6.04 4 4.3 4.02 3.94 4.17 3.67 4.44 3.58 4.62 3.5 5 3.52 5.2" +
                " 3.67 5.56 6 7.91 6 8.5 4.5 8.5 4.12 8.58 3.79 8.79 3.58 9.12 3.5 9.5 3.52 9.7 3.67 10.06 3.79 10.21" +
                " 6 12.41 6.01 16.76 6.18 17.59 6.57 18.42 6.89 18.83 7.34 19.26 7.78 19.55 8.34 19.8 9.24 19.99 11 2" +
                "0 11 22 11.08 22.38 11.29 22.71 11.44 22.83 11.8 22.98 12.2 22.98 12.56 22.83 12.71 22.71 12.92 22.3" +
                "8 12.98 22.2 13 20 14.76 19.99 15.37 19.89 15.87 19.72 16.47 19.39 16.95 19 17.39 18.47 17.65 18.02 " +
                "17.89 17.37 17.99 16.7 18 12.41 20.21 10.21 20.42 9.88 20.5 9.5 20.48 9.3 20.33 8.94 20.21 8.79 19.8" +
                "8 8.58 19.5 8.5 18 8.5 18 7.91 20.33 5.56 20.48 5.2 20.48 4.8 20.33 4.44 20.21 4.29 19.88 4.08 19.5 " +
                "4 17.96 4 17.82 3.41 17.65 2.98 17.15 2.22 16.78 1.85 16.42 1.57 15.59 1.18 14.99 1.03 14.5 1 9.5 1Z" +
                "M14.79 6.22 14.66 6.87 14.44 7.37 14.08 7.87 13.67 8.25 14.08 8.63 14.41 9.07 14.66 9.63 14.78 10.17" +
                " 14.77 10.9 14.57 11.6 14.2 12.23 13.67 12.75 14.24 13.32 14.5 13.73 14.66 14.13 14.77 14.6 14.8 14." +
                "97 14.77 15.4 14.66 15.87 14.44 16.37 14.13 16.82 13.73 17.2 13.27 17.5 12.76 17.7 12.22 17.79 11.67" +
                " 17.78 11.13 17.66 10.47 17.35 9.87 16.82 9.59 16.43 9.43 16.1 9.23 15.4 9.22 14.67 9.43 13.9 9.8 13" +
                ".27 10.33 12.75 9.92 12.37 9.59 11.93 9.36 11.43 9.22 10.83 9.23 10.1 9.43 9.4 9.8 8.77 10.33 8.25 9" +
                ".76 7.68 9.5 7.27 9.34 6.87 9.23 6.4 9.2 5.97 9.23 5.6 9.34 5.13 9.5 4.73 9.8 4.27 10.18 3.87 10.57 " +
                "3.59 11.07 3.36 11.49 3.25 11.97 3.2 12.51 3.25 12.93 3.36 13.43 3.59 13.87 3.92 14.2 4.27 14.5 4.73" +
                " 14.7 5.24 14.78 5.67ZM12.78 5.84 12.66 5.56 12.44 5.34 12.16 5.22 11.84 5.22 11.56 5.34 11.34 5.56 " +
                "11.22 5.84 11.22 6.16 11.34 6.44 11.56 6.66 11.84 6.78 12.16 6.78 12.44 6.66 12.66 6.44 12.78 6.16ZM" +
                "12.79 10.4 12.69 10.1 12.49 9.87 12.21 9.73 11.9 9.71 11.6 9.81 11.37 10.01 11.23 10.29 11.21 10.6 1" +
                "1.31 10.9 11.51 11.13 11.79 11.27 12.1 11.29 12.4 11.19 12.63 10.99 12.77 10.71ZM12.8 14.95 12.72 14" +
                ".65 12.53 14.4 12.26 14.24 11.95 14.2 11.65 14.28 11.4 14.47 11.24 14.74 11.2 15.05 11.28 15.35 11.4" +
                "7 15.6 11.74 15.76 12.05 15.8 12.35 15.72 12.6 15.53 12.76 15.26Z\" />";
        }
    }

    /// <summary>Military.</summary>
    public static class Army
    {
        /// <summary>Tank: tracks with road wheels, turret with a hatch, long barrel.</summary>
        public const string Tank =
            "<path d=\"M4.5 15h15a2.5 2.5 0 0 1 0 5h-15a2.5 2.5 0 0 1 0-5Z\" /><path d=\"M7 17.5h.01M10.3 17.5h.01M1" +
            "3.7 17.5h.01M17 17.5h.01\" /><path d=\"M4 15l1.8-2.5h12.4L20 15\" /><path d=\"M8 12.5v-2L9.8 9h5.4l1.3 1" +
            ".5v2\" /><path d=\"M16.5 10.5H22\" /><path d=\"M11 9V7.5h2.5\" />";

        /// <summary>Combat helmet, side view: netting and chin strap.</summary>
        public const string Helmet =
            "<path d=\"M2.5 15.5C2.5 9 6.8 4.5 12.5 4.5S21.5 8.5 21.5 14v1.5H6\" /><path d=\"M2.5 15.5 1.5 17h20v-1." +
            "5\" /><path d=\"M5 11c4-1.8 10-2.2 15.5-.6\" stroke-width=\"1.4\" /><path d=\"M8 6.8 10 15.5M13 4.6l1.5 10" +
            ".9M17.5 5.8l1 9.7\" stroke-width=\"1.2\" /><path d=\"M7 17c0 2.5 1.8 4 4 4h1.5\" /><circle cx=\"14\" cy=\"21" +
            "\" r=\".9\" fill=\"currentColor\" stroke=\"none\" />";

        /// <summary>Medal on a ribbon.</summary>
        public const string Medal =
            "<path d=\"M7.5 2h9l-2.8 7.5h-3.4Z\" /><path d=\"M10.5 2 12 9.5 13.5 2\" /><circle cx=\"12\" cy=\"15.5\" r=\"5" +
            ".5\" /><circle cx=\"12\" cy=\"15.5\" r=\"3.4\" /><path fill=\"currentColor\" stroke=\"none\" d=\"M12.00 13.40L12" +
            ".57 14.92L14.19 14.99L12.92 16.00L13.35 17.56L12.00 16.67L10.65 17.56L11.08 16.00L9.81 14.99L11.43 1" +
            "4.92Z\" />";

        /// <summary>Rank chevrons.</summary>
        public const string Rank =
            "<path d=\"m5 13 7-4.5 7 4.5M5 17.5 12 13l7 4.5M5 22l7-4.5L19 22\" /><path fill=\"currentColor\" stroke=\"" +
            "none\" d=\"M12.00 1.20L12.74 3.18L14.85 3.27L13.20 4.59L13.76 6.63L12.00 5.46L10.24 6.63L10.80 4.59L9." +
            "15 3.27L11.26 3.18Z\" />";

        /// <summary>Target.</summary>
        public const string Target =
            "<circle cx=\"12\" cy=\"12\" r=\"8.5\" /><circle cx=\"12\" cy=\"12\" r=\"5\" /><circle cx=\"12\" cy=\"12\" r=\"1.6\" fi" +
            "ll=\"currentColor\" stroke=\"none\" /><path d=\"M12 1.5v4M12 18.5v4M1.5 12h4M18.5 12h4\" />";

        /// <summary>Binoculars.</summary>
        public const string Binoculars =
            "<path d=\"M3.2 14 5.2 5.5h4L10 13\" /><path d=\"M20.8 14l-2-8.5h-4L14 13\" /><circle cx=\"6.5\" cy=\"16\" r=" +
            "\"4\" /><circle cx=\"17.5\" cy=\"16\" r=\"4\" /><circle cx=\"6.5\" cy=\"16\" r=\"1.5\" /><circle cx=\"17.5\" cy=\"16\"" +
            " r=\"1.5\" /><path d=\"M10 11h4\" /><path d=\"M6 5.5V3.5h2.5v2M15.5 5.5v-2H18v2\" />";

        /// <summary>Compass: bezel with degree ticks, north needle filled.</summary>
        public const string Compass =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"7.5\" stroke-width=\"1\" /><path stroke-wid" +
            "th=\"1.2\" d=\"M17.30 17.30L16.45 16.45M6.70 17.30L7.55 16.45M6.70 6.70L7.55 7.55M17.30 6.70L16.45 7.55" +
            "\" /><path fill=\"currentColor\" stroke=\"none\" d=\"M12 4.6 14.2 12H9.8Z\" /><path stroke-width=\"1.5\" d=\"M" +
            "9.8 12 12 19.4 14.2 12\" /><circle cx=\"12\" cy=\"12\" r=\"1.2\" fill=\"currentColor\" stroke=\"none\" /><path " +
            "d=\"M10.5 1.5h3\" />";

        /// <summary>Tent - camp.</summary>
        public const string Tent =
            "<path d=\"M12 3.5 2 20h20Z\" /><path d=\"M12 3.5V2\" /><path d=\"M12 10 8.5 20M12 10l3.5 10\" /><path d=\"M" +
            "12 10v10\" /><path d=\"M1 20h3M20 20h3\" />";

        /// <summary>Dog tag.</summary>
        public const string DogTag =
            "<path d=\"m14.5 6.4 3.6-.6a2 2 0 0 1 2.3 1.6l1.7 10.5a2 2 0 0 1-1.6 2.3l-2.6.4\" /><rect x=\"4\" y=\"5\" w" +
            "idth=\"10\" height=\"16\" rx=\"3\" /><circle cx=\"9\" cy=\"8\" r=\"1\" /><path d=\"M6.5 12h5M6.5 15h5M6.5 18h3\" /" +
            "><path d=\"M9 7V3.5c0-1 .7-1.5 1.5-1.5H13\" />";

        /// <summary>Parachute.</summary>
        public const string Parachute =
            "<path d=\"M2.5 10.5a9.5 8 0 0 1 19 0 2.4 1.6 0 0 0-4.75 0 2.4 1.6 0 0 0-4.75 0 2.4 1.6 0 0 0-4.75 0 2" +
            ".4 1.6 0 0 0-4.75 0Z\" /><path d=\"M7.25 10.5c.2-3.8 2.1-6.7 4.75-8M16.75 10.5c-.2-3.8-2.1-6.7-4.75-8\"" +
            " /><path d=\"m2.5 10.5 8 7M21.5 10.5l-8 7M12 10.5v7\" /><rect x=\"10\" y=\"17.5\" width=\"4\" height=\"4\" rx=" +
            "\"1\" />";

        /// <summary>Other drawings of the icons above, such as a solid Filled twin.</summary>
        public static class Alt
        {
            /// <summary>Tent, filled. The solid twin of <see cref="Army.Tent"/>.</summary>
            public const string TentFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M22 21 23.2 20.98 23.56 20.83 23.83 2" +
                "0.56 23.98 20.2 23.98 19.8 23.92 19.62 23.71 19.29 23.38 19.08 23 19 22.56 19 13 3.22 13 2 12.98 1.8" +
                " 12.83 1.44 12.56 1.17 12.38 1.08 12 1 11.62 1.08 11.29 1.29 11.17 1.44 11.02 1.8 11 3.22 1.44 19 1 " +
                "19 0.62 19.08 0.44 19.17 0.17 19.44 0.08 19.62 0 20 0.08 20.38 0.29 20.71 0.44 20.83 0.8 20.98 1 21 " +
                "2 21 4 21 12 21ZM11.8 20.98 11.44 20.83 11.29 20.71 11.08 20.38 11.02 20.2 11 15.88 9.44 20.33 9.25 " +
                "20.67 8.93 20.9 8.75 20.97 8.56 21 8.17 20.94 7.83 20.75 7.7 20.6 7.53 20.25 7.5 20.06 7.56 19.67 11" +
                ".08 9.62 11.2 9.4 11.44 9.17 11.67 9.06 12 9 12.33 9.06 12.56 9.17 12.8 9.4 12.92 9.62 16.44 19.67 1" +
                "6.5 20.06 16.4 20.43 16.3 20.6 16.17 20.75 15.83 20.94 15.44 21 15.25 20.97 15.07 20.9 14.75 20.67 1" +
                "4.56 20.33 13 15.88 12.98 20.2 12.83 20.56 12.56 20.83 12.2 20.98Z\" />";

            /// <summary>Helmet, filled. The solid twin of <see cref="Army.Helmet"/>.</summary>
            public const string HelmetFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M22.43 12.58 22.21 11.2 22.03 10.48 2" +
                "1.61 9.28 21.04 8.1 20.31 7.03 19.85 6.49 18.97 5.65 18.19 5.08 18.38 5.32 18.49 5.7 18.83 8.96 20.0" +
                "5 9.24 20.95 9.51 21.26 9.75 21.37 9.91 21.49 10.28 21.46 10.67 21.29 11.01 21.15 11.16 20.82 11.35 " +
                "20.43 11.4 19.05 11.05 19.49 15.4 19.46 15.79 19.28 16.13 19.14 16.27 18.79 16.46 18.41 16.5 18.03 1" +
                "6.38 17.87 16.28 17.73 16.14 17.54 15.79 17 10.66 14.81 10.44 15.5 15.56 15.4 15.94 15.16 16.25 15.0" +
                "1 16.36 14.64 16.49 14.44 16.5 14.06 16.4 13.9 16.3 13.64 16.01 13.51 15.64 12.79 10.41 11.59 10.46 " +
                "9.91 10.65 10.97 15.28 10.99 15.67 10.85 16.03 10.58 16.31 10.41 16.41 10.03 16.5 9.83 16.49 9.47 16" +
                ".35 9.19 16.08 9.03 15.72 7.95 11.04 6.38 11.52 5.39 11.92 5.01 12 4.63 11.93 4.3 11.71 4.08 11.39 4" +
                ".02 11.21 4 11.01 4.07 10.63 4.16 10.45 4.44 10.17 5.72 9.63 7.5 9.09 7 6.83 7.07 6.44 7.15 6.27 7.4" +
                "2 5.99 7.59 5.89 7.97 5.8 8.36 5.87 8.69 6.07 8.91 6.39 8.97 6.58 9.46 8.69 10.77 8.53 12.52 8.41 12" +
                " 4.54 12.1 4.16 12.34 3.85 12.49 3.74 12.86 3.61 13.25 3.63 13.6 3.8 13.86 4.09 13.95 4.27 14.54 8.4" +
                "3 16.79 8.62 16.51 5.9 16.54 5.51 16.72 5.17 17.02 4.92 17.4 4.81 17.86 4.87 16.73 4.3 16.03 4.04 14" +
                ".74 3.71 14.03 3.59 13.23 3.52 11.76 3.52 10.2 3.73 9.48 3.91 8.17 4.37 6.82 5.07 5.71 5.87 5.11 6.3" +
                "9 4.17 7.41 3.73 8 2.92 9.33 2.31 10.72 1.88 12.17 1.72 12.96 1.59 13.83 1.51 15.18 0.58 16.62 0.52 " +
                "16.81 0.52 17.2 0.58 17.38 0.79 17.71 1.12 17.92 1.31 17.98 6.09 18 6.38 19.03 6.84 19.9 7.46 20.64 " +
                "8.27 21.26 9.07 21.65 9.99 21.91 10.7 21.99 12.39 22 12.77 22.45 13.24 22.74 13.84 22.89 14.4 22.86 " +
                "14.87 22.69 15.32 22.37 15.66 21.92 15.84 21.46 15.9 20.91 15.79 20.36 15.53 19.87 15.18 19.51 14.87" +
                " 19.31 14.58 19.19 14.22 19.11 13.84 19.11 13.42 19.19 13.02 19.37 12.68 19.63 12.39 20 10.78 19.99 " +
                "10.17 19.9 9.45 19.64 8.86 19.21 8.41 18.64 8.14 18 21.5 18 21.88 17.92 22.06 17.83 22.33 17.56 22.4" +
                "8 17.2 22.5 14Z\" />";
        }
    }

    /// <summary>Aeroplanes and air travel.</summary>
    public static class Aviation
    {
        /// <summary>Aeroplane, from above.</summary>
        public const string Plane =
            "<path d=\"M12 2c1 0 1.6 1 1.6 2.5V9l7.9 4.6v2.1l-7.9-2.3v4.4l2.4 1.8v1.8L12 20.4l-4 1.1v-1.8l2.4-1.8v" +
            "-4.4l-7.9 2.3v-2.1L10.4 9V4.5C10.4 3 11 2 12 2Z\" /><path d=\"M17 11.3v1.6M7 11.3v1.6\" stroke-width=\"1" +
            ".3\" />";

        /// <summary>Aeroplane taking off - departures.</summary>
        public const string PlaneTakeoff =
            "<path d=\"M2 21.5h20\" /><path d=\"m3.3 14.8 2.2 1.9a2 2 0 0 0 2 .4L20 13a2 2 0 0 0-1.2-3.8l-4 1.3-6-5." +
            "5-2.3.7 3.6 6-3.9 1.2-2.2-1.6-1.8.6Z\" /><path d=\"M12.8 12.3h.01M15.3 11.5h.01\" />";

        /// <summary>Aeroplane landing - arrivals.</summary>
        public const string PlaneLanding =
            "<path d=\"M2 21.5h20\" /><path d=\"m4 9.4 1.2 2.8a2 2 0 0 0 1.6 1.2l12.7 2a2 2 0 0 0 .6-4l-4.1-.7-4.2-7" +
            "-2.4-.4 1.8 6.7-4-.6-1.4-2.4-1.9-.3Z\" /><path d=\"M12.5 12.4h.01M15.2 12.8h.01\" />";

        /// <summary>Helicopter.</summary>
        public const string Helicopter =
            "<path d=\"M3 3.5h15M10.5 3.5v3\" /><path d=\"M6 10a3.5 3.5 0 0 1 3.5-3.5h3A5.5 5.5 0 0 1 18 12v.5a3 3 0" +
            " 0 1-3 3H9a3 3 0 0 1-3-3Z\" /><path d=\"M12.5 6.5v4.5H18\" stroke-width=\"1.4\" /><path d=\"M6 11H2.5M2.5 " +
            "9v4\" /><path d=\"M9 15.5 8 19M15 15.5l1 3.5M5.5 19h13\" />";

        /// <summary>Ticket stub with a perforation and printed lines.</summary>
        public const string Ticket =
            "<path d=\"M1.5 8a2 2 0 0 1 2-2h17a2 2 0 0 1 2 2v2.2a1.8 1.8 0 0 0 0 3.6V16a2 2 0 0 1-2 2h-17a2 2 0 0 " +
            "1-2-2v-2.2a1.8 1.8 0 0 0 0-3.6Z\" /><path d=\"M15.5 6v1.5M15.5 11.25v1.5M15.5 16.5V18\" /><path d=\"M5 1" +
            "0h6M5 14h4\" />";

        /// <summary>Suitcase.</summary>
        public const string Luggage =
            "<rect x=\"5\" y=\"6\" width=\"14\" height=\"14\" rx=\"2\" /><path d=\"M9 6V3.5a1 1 0 0 1 1-1h4a1 1 0 0 1 1 1V6\"" +
            " /><path d=\"M9 9.5v7M15 9.5v7\" /><path d=\"M7.5 20v1.5M16.5 20v1.5\" /><path d=\"M12 9.5v1M12 15.5v1\" s" +
            "troke-width=\"1.3\" />";

        /// <summary>Airport control tower.</summary>
        public const string ControlTower =
            "<path d=\"M5 5.5h14l-2 5.5H7Z\" /><path d=\"M8.5 5.5 9 11M15.5 5.5 15 11M12 5.5V11\" stroke-width=\"1.3\" " +
            "/><path d=\"M12 5.5V2.5M10.5 2.5h3\" /><path d=\"M8.5 11 7.5 21.5h9l-1-10.5\" /><path d=\"M10.5 21.5v-3h3" +
            "v3M10 14.5h4\" stroke-width=\"1.4\" /><path d=\"M4.5 21.5h15\" />";

        /// <summary>Flying saucer with its beam.</summary>
        public const string Ufo =
            "<path d=\"M7.5 10.5a4.5 4.5 0 0 1 9 0\" /><ellipse cx=\"12\" cy=\"12.5\" rx=\"10\" ry=\"3.2\" /><path d=\"M7 12" +
            ".5h.01M12 13.5h.01M17 12.5h.01\" /><path d=\"M10.5 6V4.5M9 4.5h3\" /><path d=\"m9 16-1.8 5M15 16l1.8 5M1" +
            "2 16.5v4.5\" />";

        /// <summary>Other drawings of the icons above, such as a solid Filled twin.</summary>
        public static class Alt
        {
            /// <summary>Plane, filled. The solid twin of <see cref="Aviation.Plane"/>.</summary>
            public const string PlaneFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M11.75 1.01 11.04 1.21 10.46 1.58 10 " +
                "2.13 9.64 2.89 9.49 3.47 9.4 4.26 9.4 8.43 1.99 12.84 1.69 13.12 1.52 13.49 1.52 16 1.58 16.2 1.82 1" +
                "6.53 2.17 16.74 2.37 16.79 2.78 16.76 9.4 14.83 9.4 17.4 7.4 18.9 7.15 19.17 7.02 19.52 7.02 21.7 7." +
                "08 21.9 7.32 22.23 7.48 22.35 7.86 22.49 8.27 22.46 12.01 21.43 15.76 22.37 16.16 22.39 16.53 22.25 " +
                "16.69 22.12 16.92 21.79 16.98 21.6 16.98 19.42 16.85 19.07 16.6 18.8 14.6 17.3 14.6 14.73 21.42 16.7" +
                " 21.63 16.69 22.01 16.56 22.32 16.28 22.48 15.9 22.5 13.6 22.41 13.19 22.17 12.86 14.6 8.43 14.59 4." +
                "08 14.5 3.42 14.3 2.7 13.89 1.96 13.63 1.66 13.32 1.41 12.96 1.21 12.57 1.07 12.16 1.01ZM6 12.9 6 11" +
                ".3 6.08 10.92 6.17 10.74 6.44 10.47 6.8 10.32 7.2 10.32 7.56 10.47 7.71 10.59 7.92 10.92 8 11.3 8 12" +
                ".9 7.92 13.28 7.83 13.46 7.71 13.61 7.38 13.82 7.2 13.88 6.8 13.88 6.44 13.73 6.29 13.61 6.08 13.28Z" +
                "M16.02 13.1 16 11.3 16.02 11.1 16.17 10.74 16.44 10.47 16.8 10.32 17.2 10.32 17.56 10.47 17.83 10.74" +
                " 17.98 11.1 18 11.3 18 12.9 17.98 13.1 17.83 13.46 17.71 13.61 17.38 13.82 17.2 13.88 16.8 13.88 16." +
                "44 13.73 16.17 13.46Z\" />";

            /// <summary>Ticket, filled. The solid twin of <see cref="Aviation.Ticket"/>.</summary>
            public const string TicketFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M0.57 10.57 0.77 10.88 1.07 11.1 1.71" +
                " 11.23 1.99 11.37 2.24 11.69 2.3 12 2.19 12.4 1.99 12.63 1.71 12.77 1.07 12.9 0.77 13.12 0.57 13.43 " +
                "0.5 13.8 0.5 16 0.59 16.74 0.89 17.47 1.36 18.1 1.97 18.58 2.69 18.89 3.5 19 15.5 19 20.5 19 20.86 1" +
                "8.98 21.68 18.76 22.03 18.58 22.45 18.28 23.01 17.64 23.2 17.3 23.39 16.81 23.5 16 23.5 13.8 23.43 1" +
                "3.43 23.23 13.12 22.93 12.9 22.29 12.77 22.01 12.63 21.76 12.31 21.7 12 21.81 11.6 22.01 11.37 22.29" +
                " 11.23 22.93 11.1 23.23 10.88 23.43 10.57 23.5 10.2 23.5 7.97 23.45 7.45 23.18 6.64 22.73 6 22.14 5." +
                "49 21.68 5.24 21.31 5.11 20.5 5 15.5 5 3.5 5 2.76 5.09 2.14 5.32 1.55 5.72 1.02 6.31 0.72 6.88 0.56 " +
                "7.38 0.5 7.84 0.5 10.2ZM15.3 18.98 14.94 18.83 14.79 18.71 14.58 18.38 14.5 18 14.5 16.5 14.58 16.12" +
                " 14.79 15.79 15.12 15.58 15.5 15.5 15.7 15.52 16.06 15.67 16.21 15.79 16.42 16.12 16.5 16.5 16.5 18 " +
                "16.42 18.38 16.33 18.56 16.06 18.83 15.7 18.98ZM15.5 5 15.88 5.08 16.21 5.29 16.42 5.62 16.5 6 16.5 " +
                "7.5 16.42 7.88 16.21 8.21 15.88 8.42 15.5 8.5 15.3 8.48 14.94 8.33 14.79 8.21 14.58 7.88 14.5 7.5 14" +
                ".5 6 14.58 5.62 14.79 5.29 15.12 5.08ZM14.5 12.75 14.5 11.25 14.52 11.05 14.67 10.69 14.94 10.42 15." +
                "3 10.27 15.7 10.27 16.06 10.42 16.33 10.69 16.48 11.05 16.5 11.25 16.5 12.75 16.48 12.95 16.33 13.31" +
                " 16.21 13.46 15.88 13.67 15.7 13.73 15.3 13.73 15.12 13.67 14.79 13.46 14.58 13.13ZM11 11 4.8 10.98 " +
                "4.44 10.83 4.17 10.56 4.02 10.2 4.02 9.8 4.08 9.62 4.29 9.29 4.62 9.08 4.8 9.02 11.2 9.02 11.38 9.08" +
                " 11.71 9.29 11.92 9.62 12 10 11.92 10.38 11.71 10.71 11.38 10.92ZM9 15 4.8 14.98 4.44 14.83 4.17 14." +
                "56 4.02 14.2 4.02 13.8 4.08 13.62 4.29 13.29 4.62 13.08 4.8 13.02 9.2 13.02 9.38 13.08 9.71 13.29 9." +
                "92 13.62 10 14 9.92 14.38 9.71 14.71 9.38 14.92Z\" />";
        }
    }

    /// <summary>Air navigation.</summary>
    public static class AirNavigation
    {
        /// <summary>Radar screen.</summary>
        public const string Radar =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"6.5\" stroke-width=\"1.3\" /><circle cx=\"12" +
            "\" cy=\"12\" r=\"3\" stroke-width=\"1.3\" /><path d=\"M12 12 19 5\" /><path d=\"M12 2v20M2 12h20\" stroke-width" +
            "=\".9\" /><circle cx=\"16\" cy=\"15.5\" r=\"1\" fill=\"currentColor\" stroke=\"none\" /><circle cx=\"7.5\" cy=\"8.5" +
            "\" r=\"1\" fill=\"currentColor\" stroke=\"none\" />";

        /// <summary>Compass rose - heading.</summary>
        public const string CompassRose =
            "<circle cx=\"12\" cy=\"12\" r=\"7\" stroke-width=\"1.2\" /><path d=\"M12 1.5 13.8 10.2 22.5 12 13.8 13.8 12 2" +
            "2.5 10.2 13.8 1.5 12 10.2 10.2Z\" /><path fill=\"currentColor\" stroke=\"none\" d=\"M12 1.5 13.8 10.2 12 1" +
            "2Z M22.5 12 13.8 13.8 12 12ZM12 22.5 10.2 13.8 12 12ZM1.5 12 10.2 10.2 12 12Z\" /><path d=\"m7.5 7.5 3" +
            " 2M16.5 7.5l-2 3M16.5 16.5l-3-2M7.5 16.5l2-3\" stroke-width=\"1.2\" />";

        /// <summary>Waypoint marker.</summary>
        public const string Waypoint =
            "<path d=\"M12 2.5 21.5 12 12 21.5 2.5 12Z\" /><circle cx=\"12\" cy=\"12\" r=\"3\" /><circle cx=\"12\" cy=\"12\" " +
            "r=\".8\" fill=\"currentColor\" stroke=\"none\" /><path d=\"M12 2.5V6M12 18v3.5M2.5 12H6M18 12h3.5\" stroke-w" +
            "idth=\"1.3\" />";

        /// <summary>Route between two points.</summary>
        public const string Route =
            "<circle cx=\"5.5\" cy=\"18.5\" r=\"2.5\" /><path d=\"M8 18.5h8.5a3.5 3.5 0 0 0 0-7h-9a3.5 3.5 0 0 1 0-7H16\"" +
            " stroke-dasharray=\"2 2.2\" /><path d=\"M18.5 1.5c-1.9 0-3.3 1.4-3.3 3.2 0 2.3 3.3 5 3.3 5s3.3-2.7 3.3-" +
            "5c0-1.8-1.4-3.2-3.3-3.2Z\" /><circle cx=\"18.5\" cy=\"4.7\" r=\".9\" fill=\"currentColor\" stroke=\"none\" />";

        /// <summary>Windsock - wind direction.</summary>
        public const string Windsock =
            "<path d=\"M3.5 22V2.5\" /><path d=\"M2 22h3\" /><path d=\"M3.5 4 20.5 6.5v6L3.5 15Z\" /><path d=\"M8 4.7v9." +
            "6M12.5 5.3v8.4M16.5 5.9v7.2\" /><path d=\"M20.5 7.5c.8.4 1.5 1 1.5 2s-.7 1.6-1.5 2\" stroke-width=\"1.3\"" +
            " />";

        /// <summary>Altimeter dial.</summary>
        public const string Altimeter =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"m12 12 4-4\" /><path d=\"M12 5v1M19 12h-1M5 12h1M7 7l.7.7M17 " +
            "7l-.7.7\" />";
    }

    /// <summary>Farming and tractors.</summary>
    public static class Farm
    {
        /// <summary>Tractor.</summary>
        public const string Tractor =
            "<path d=\"M3 15.5V10a1 1 0 0 1 1-1h7.5V4.5H15l1.5 5.5H20a1.5 1.5 0 0 1 1.5 1.5v3\" /><path d=\"M5 4.5v4" +
            ".5\" /><path d=\"M12.5 5.5v4.5\" stroke-width=\"1.3\" /><circle cx=\"7.5\" cy=\"16\" r=\"4.5\" /><circle cx=\"7." +
            "5\" cy=\"16\" r=\"1.5\" /><circle cx=\"18.5\" cy=\"18\" r=\"2.5\" /><path d=\"M12 17.5h4\" />";

        /// <summary>Barn.</summary>
        public const string Barn =
            "<path d=\"M2.5 11 7 4.5h10l4.5 6.5\" /><path d=\"M4 9v12.5h16V9\" /><path d=\"M9 21.5v-7h6v7M9 14.5l6 7M1" +
            "5 14.5l-6 7\" stroke-width=\"1.4\" /><path d=\"M10.5 8.5h3v3h-3Z\" stroke-width=\"1.4\" />";

        /// <summary>Ear of wheat - crops.</summary>
        public const string Wheat =
            "<path d=\"M12 22V7\" /><path d=\"M12 7c-1.8-.6-2.5-2.4-2-4.5 1.8.6 2.5 2.4 2 4.5Zm0 0c1.8-.6 2.5-2.4 2-" +
            "4.5-1.8.6-2.5 2.4-2 4.5Z\" stroke-width=\"1.5\" /><path d=\"M12 12c-2-.4-3.2-2-3.2-4.2 2 .4 3.2 2 3.2 4." +
            "2Zm0 0c2-.4 3.2-2 3.2-4.2-2 .4-3.2 2-3.2 4.2ZM12 17c-2-.4-3.2-2-3.2-4.2 2 .4 3.2 2 3.2 4.2Zm0 0c2-.4" +
            " 3.2-2 3.2-4.2-2 .4-3.2 2-3.2 4.2Z\" stroke-width=\"1.5\" />";

        /// <summary>Grain silo.</summary>
        public const string Silo =
            "<path d=\"M5 21.5V8a5 5 0 0 1 10 0v13.5\" /><path d=\"M5 11h10M5 15h10\" stroke-width=\"1.4\" /><path d=\"M" +
            "15 21.5V12h4.5v9.5\" /><path d=\"M10 2.5V1.5\" /><path d=\"M3 21.5h18\" /><path d=\"M16.5 14h1.5M16.5 17h1" +
            ".5\" stroke-width=\"1.3\" />";

        /// <summary>Fence.</summary>
        public const string Fence =
            "<path d=\"M5 21V6l2-2 2 2v15M15 21V6l2-2 2 2v15\" /><path d=\"M3 10h18M3 16h18\" />";

        /// <summary>Sprout - growing.</summary>
        public const string Sprout =
            "<path d=\"M12 21.5v-8\" /><path d=\"M12 13.5C12 9.5 9.5 7 5 7c0 4 2.5 6.5 7 6.5Z\" /><path d=\"M12 11c0-4" +
            " 2.5-6.5 7-6.5 0 4-2.5 6.5-7 6.5Z\" /><path d=\"M7.5 9.5l2.5 2.5M16.5 7 14 9.5\" stroke-width=\"1.3\" /><" +
            "path d=\"M6 21.5h12\" /><path d=\"M9 19.5h.01M15 19.5h.01\" />";

        /// <summary>Other drawings of the icons above, such as a solid Filled twin.</summary>
        public static class Alt
        {
            /// <summary>Barn, filled. The solid twin of <see cref="Farm.Barn"/>.</summary>
            public const string BarnFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M21.52 12 21.9 11.92 22.07 11.82 22.3" +
                "4 11.54 22.48 11.18 22.48 10.79 22.42 10.6 17.82 3.93 17.55 3.66 17.38 3.57 17 3.5 7 3.5 6.62 3.57 6" +
                ".45 3.66 6.18 3.93 1.68 10.43 1.52 10.79 1.5 10.98 1.57 11.37 1.78 11.7 1.93 11.82 2.1 11.92 2.48 12" +
                " 2.68 11.98 3 11.86 3 21.5 3.08 21.88 3.17 22.06 3.44 22.33 3.8 22.48 4 22.5 9 22.5 8.62 22.42 8.35 " +
                "22.26 8.11 21.95 8 21.58 8 14.5 8.04 14.23 8.17 13.94 8.51 13.63 8.88 13.51 15 13.5 15.38 13.58 15.7" +
                "1 13.79 15.92 14.12 16 14.5 16 21.58 15.89 21.95 15.65 22.26 15.38 22.42 15 22.5 20 22.5 20.2 22.48 " +
                "20.56 22.33 20.83 22.06 20.92 21.88 21 21.5 21 11.86 21.32 11.98ZM14.5 9 14.48 11.7 14.42 11.88 14.2" +
                "1 12.21 13.88 12.42 13.5 12.5 10.5 12.5 10.12 12.42 9.79 12.21 9.58 11.88 9.5 11.5 9.5 9 5.1 9 7.52 " +
                "5.5 16.48 5.5 18.9 9ZM15 22.5 14.62 22.42 14.29 22.21 12 19.54 9.71 22.21 9.38 22.42 9 22.5ZM12 16.4" +
                "6 12.83 15.5 11.17 15.5ZM13.32 18 14 18.8 14 17.2ZM10.68 18 10 17.2 10 18.8ZM11.5 10.5 12.5 10.5 12." +
                "5 9.5 11.5 9.5Z\" />";
        }
    }

    /// <summary>Car drifting and motorsport.</summary>
    public static class Drift
    {
        /// <summary>Car drifting - tyre smoke round the rear wheel, a skid mark behind.</summary>
        public const string DriftCar =
            "<g transform=\"translate(4 3.5) scale(.83)\"><path d=\"M5 16H3.5A1.5 1.5 0 0 1 2 14.5v-2.2a1.5 1.5 0 0 " +
            "1 1.1-1.5L6.5 10l2.6-3.3A2 2 0 0 1 10.7 6h4.1a2 2 0 0 1 1.5.7L19 10l1.8.6a1.5 1.5 0 0 1 1.2 1.5v2.4a" +
            "1.5 1.5 0 0 1-1.5 1.5H19\" /><circle cx=\"7\" cy=\"16\" r=\"2\" /><circle cx=\"17\" cy=\"16\" r=\"2\" /><path d=\"" +
            "M9 16h6\" /></g><path d=\"M2.5 19.5a2 2 0 0 1 1-3.6 2.6 2.6 0 0 1 4.6-.9\" /><path d=\"M3 12.5a1.7 1.7 0" +
            " 0 1 2.6-1.2\" /><path d=\"M1.5 22h8\" />";

        /// <summary>Wheel: tyre with tread, rim, five spokes and the hub.</summary>
        public const string Tyre =
            "<circle cx=\"12\" cy=\"12\" r=\"10\" /><circle cx=\"12\" cy=\"12\" r=\"5.6\" /><circle cx=\"12\" cy=\"12\" r=\"1.6\" /" +
            "><path d=\"M12.00 10.40L12.00 6.40M13.52 11.51L17.33 10.27M12.94 13.29L15.29 16.53M11.06 13.29L8.71 1" +
            "6.53M10.48 11.51L6.67 10.27\" /><path d=\"M19.34 13.97L21.66 14.59M17.37 17.37L19.07 19.07M13.97 19.34" +
            "L14.59 21.66M10.03 19.34L9.41 21.66M6.63 17.37L4.93 19.07M4.66 13.97L2.34 14.59M4.66 10.03L2.34 9.41" +
            "M6.63 6.63L4.93 4.93M10.03 4.66L9.41 2.34M13.97 4.66L14.59 2.34M17.37 6.63L19.07 4.93M19.34 10.03L21" +
            ".66 9.41\" />";

        /// <summary>Steering wheel: rim, horn pad and three spokes.</summary>
        public const string SteeringWheel =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" /><path d=\"M8 11.3c1.6-1.1 6.4-1.1 8 0l-.9 3.7c-1.1 1-5.1 1-6.2 0Z\" " +
            "/><path d=\"M8 12H2.6M16 12h5.4M10.4 15.6l-1 5.8M13.6 15.6l1 5.8\" /><path d=\"M12 2.5v2\" />";

        /// <summary>Speedometer.</summary>
        public const string Speedometer =
            "<path d=\"M4.2 18.5A9.5 9.5 0 1 1 19.8 18.5\" /><path stroke-width=\"1.3\" d=\"M5.07 17.00L6.46 16.20M4.0" +
            "0 13.00L5.60 13.00M5.07 9.00L6.46 9.80M8.00 6.07L8.80 7.46M12.00 5.00L12.00 6.60M16.00 6.07L15.20 7." +
            "46M18.93 9.00L17.54 9.80M20.00 13.00L18.40 13.00M18.93 17.00L17.54 16.20\" /><path d=\"m12 13 4.5-4.5\"" +
            " /><circle cx=\"12\" cy=\"13\" r=\"1.6\" fill=\"currentColor\" stroke=\"none\" /><path d=\"M9.5 18.5h5\" />";

        /// <summary>Handbrake lever with its grip and release button.</summary>
        public const string Handbrake =
            "<path d=\"M2.5 20.5h12\" /><path d=\"M4.5 20.5v-2a1.5 1.5 0 0 1 1.5-1.5h4a1.5 1.5 0 0 1 1.5 1.5v2\" /><c" +
            "ircle cx=\"8\" cy=\"17\" r=\"1\" /><g transform=\"rotate(-45 8 17)\"><path d=\"M9 17h5\" /><rect x=\"14\" y=\"15." +
            "2\" width=\"8\" height=\"3.6\" rx=\"1.8\" /><path d=\"M22 17h1.2\" /></g>";

        /// <summary>The parking-brake warning light from the dashboard.</summary>
        public const string ParkingBrake =
            "<circle cx=\"12\" cy=\"12\" r=\"6.5\" /><path d=\"M10.5 15.5v-7h2a2 2 0 0 1 0 4h-2\" /><path d=\"M4 6.5a9 9 0" +
            " 0 0 0 11M20 6.5a9 9 0 0 1 0 11\" />";

        /// <summary>Gearshift pattern.</summary>
        public const string Gearshift =
            "<circle cx=\"6\" cy=\"5\" r=\"2\" /><circle cx=\"12\" cy=\"5\" r=\"2\" /><circle cx=\"18\" cy=\"5\" r=\"2\" /><circle " +
            "cx=\"6\" cy=\"19\" r=\"2\" /><circle cx=\"12\" cy=\"19\" r=\"2\" /><path d=\"M6 7v10M12 7v10M18 7v5H6\" />";

        /// <summary>H-pattern gearbox: the gate plate with the lever in neutral.</summary>
        public const string HPattern =
            "<rect x=\"2.5\" y=\"2.5\" width=\"19\" height=\"19\" rx=\"3\" /><path d=\"M7 6.5v11M12 6.5v11M17 6.5v11M7 12h10" +
            "\" /><circle cx=\"12\" cy=\"12\" r=\"2.6\" fill=\"currentColor\" stroke=\"none\" />";
    }

    /// <summary>Microphones, speakers and sound.</summary>
    public static class Audio
    {
        /// <summary>Microphone muted.</summary>
        public const string MicOff =
            "<path d=\"M15.5 10V5.5a3.5 3.5 0 0 0-6.9-.8\" /><path d=\"M8.5 8.5V11a3.5 3.5 0 0 0 5.5 2.9\" /><path d=" +
            "\"M19 11a7 7 0 0 1-1.2 3.9M5 11a7 7 0 0 0 10.6 6\" /><path d=\"M12 18v4M8.5 22h7\" /><path d=\"m2.5 2.5 1" +
            "9 19\" />";

        /// <summary>Microphone on a stand.</summary>
        public const string MicStand =
            "<rect x=\"9\" y=\"2\" width=\"6\" height=\"8.5\" rx=\"3\" /><path d=\"M9 5.5h2M9 7.5h2\" stroke-width=\"1.2\" /><p" +
            "ath d=\"M7 7.5v.5a5 5 0 0 0 10 0v-.5\" /><path d=\"M12 13v6M7.5 22l4.5-3 4.5 3\" /><path d=\"M12 19v3\" />";

        /// <summary>Podcast - broadcasting.</summary>
        public const string Podcast =
            "<circle cx=\"12\" cy=\"9.5\" r=\"2.5\" /><path d=\"M10.6 14.5h2.8l-.6 7h-1.6Z\" /><path d=\"M7.8 13.3a5.5 5.5" +
            " 0 1 1 8.4 0\" /><path d=\"M5.3 16.3a9 9 0 1 1 13.4 0\" />";

        /// <summary>Headphones.</summary>
        public const string Headphones =
            "<path d=\"M3 14.5V12a9 9 0 0 1 18 0v2.5\" /><path d=\"M5.5 5.5A9 9 0 0 1 12 3\" stroke-width=\"1\" /><rect" +
            " x=\"2.5\" y=\"13\" width=\"5\" height=\"8\" rx=\"2\" /><rect x=\"16.5\" y=\"13\" width=\"5\" height=\"8\" rx=\"2\" /><p" +
            "ath d=\"M5 15.5v3M19 15.5v3\" stroke-width=\"1.3\" />";

        /// <summary>Loudspeaker.</summary>
        public const string Speaker =
            "<rect x=\"4.5\" y=\"2\" width=\"15\" height=\"20\" rx=\"2.5\" /><circle cx=\"12\" cy=\"14.5\" r=\"4\" /><circle cx=\"" +
            "12\" cy=\"14.5\" r=\"1.2\" fill=\"currentColor\" stroke=\"none\" /><circle cx=\"12\" cy=\"6.5\" r=\"1.8\" /><path d" +
            "=\"M7 4.5h.01\" />";

        /// <summary>Sound wave.</summary>
        public const string Waveform =
            "<path d=\"M2 12h1.5M5 9.5v5M8 6v12M11 3v18M14 7.5v9M17 5v14M20 9.5v5M22 12h0\" />";
    }

    /// <summary>Ships and the sea.</summary>
    public static class Navy
    {
        /// <summary>Anchor.</summary>
        public const string Anchor =
            "<circle cx=\"12\" cy=\"4.5\" r=\"2\" /><path d=\"M12 6.5v15\" /><path d=\"M8 9.5h8\" /><path d=\"M3.5 13.5a8.5 " +
            "8.5 0 0 0 17 0\" /><path d=\"m2 15 1.5-1.5L5 15M19 15l1.5-1.5L22 15\" />";

        /// <summary>Ship on the waves.</summary>
        public const string Ship =
            "<path d=\"M3 13.5v3A2 2 0 0 0 5 18.5h12.5a1.5 1.5 0 0 0 1.2-.6l3-4.4Z\" /><path d=\"M5.5 13.5V10h9.5l2." +
            "5 3.5\" /><path d=\"M8 10V7.5h4.5V10\" /><path d=\"m13 10 .6-5h2.3l-.4 5\" /><path d=\"M7 16h.01M10.5 16h." +
            "01M14 16h.01\" /><path d=\"M2 21.5c1.7 0 1.7-1 3.3-1s1.7 1 3.4 1 1.6-1 3.3-1 1.7 1 3.3 1 1.7-1 3.4-1 1" +
            ".6 1 3.3 1\" />";

        /// <summary>Sailing boat.</summary>
        public const string Sailboat =
            "<path d=\"M2.5 15h19l-3 5h-13Z\" /><path d=\"M12 15V2.5\" /><path d=\"M12 3.5 19 13h-7\" /><path d=\"M10.5 " +
            "5 5 13h5.5\" />";

        /// <summary>Submarine: conning tower, periscope, propeller.</summary>
        public const string Submarine =
            "<path d=\"M2.5 15.5C2.5 13.5 4.5 12 7 12h10.5l2.5 2v3l-2.5 2H7c-2.5 0-4.5-1.5-4.5-3.5Z\" /><path d=\"M2" +
            "0 15.5h1.5M21.5 13.5v4\" /><path d=\"M8.5 12V8.5H13l1.5 3.5\" /><path d=\"M10.5 8.5V4.5h2\" /><path d=\"M8" +
            ".5 10H6.5\" /><path d=\"M6 15.5h.01M9.5 15.5h.01M13 15.5h.01\" />";

        /// <summary>Lifebuoy - help, rescue.</summary>
        public const string Lifebuoy =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><circle cx=\"12\" cy=\"12\" r=\"4\" /><path d=\"m5.6 5.6 3.6 3.6M14.8 14.8l" +
            "3.6 3.6M18.4 5.6l-3.6 3.6M9.2 14.8l-3.6 3.6\" />";

        /// <summary>Ship's wheel.</summary>
        public const string HelmWheel =
            "<circle cx=\"12\" cy=\"12\" r=\"7\" /><circle cx=\"12\" cy=\"12\" r=\"2.3\" /><path d=\"M12 9.7V2M12 14.3V22M9.7 " +
            "12H2M14.3 12H22M10.4 10.4 5 5M13.6 13.6 19 19M13.6 10.4 19 5M10.4 13.6 5 19\" /><circle cx=\"12\" cy=\"1" +
            "2\" r=\"5\" stroke-width=\"1\" />";

        /// <summary>Lighthouse.</summary>
        public const string Lighthouse =
            "<path d=\"M9.5 7.5h5l1.5 14h-8Z\" /><path d=\"M8.8 13h6.4M8.3 17.5h7.4\" stroke-width=\"1.5\" /><path d=\"M" +
            "9.5 7.5V5.5h5v2M10.5 5.5V4.3a1.5 1.5 0 0 1 3 0v1.2\" /><path d=\"M5.5 4.5 2.5 3.5M5.5 7.5l-3 1M18.5 4." +
            "5l3-1M18.5 7.5l3 1\" stroke-width=\"1.4\" /><path d=\"M5 21.5h14\" />";

        /// <summary>Other drawings of the icons above, such as a solid Filled twin.</summary>
        public static class Alt
        {
            /// <summary>Ship, filled. The solid twin of <see cref="Navy.Ship"/>.</summary>
            public const string ShipFilled =
                "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M2.17 12.94 2.08 13.12 2 13.5 2 16.5 " +
                "2.06 17.12 2.24 17.68 2.42 18.03 2.72 18.45 3.36 19.01 4.07 19.35 4.58 19.47 4.97 19.5 17.5 19.5 17." +
                "9 19.47 18.28 19.38 18.96 19.03 19.49 18.52 22.53 14.06 22.62 13.89 22.7 13.51 22.68 13.31 22.53 12." +
                "95 22.26 12.67 21.9 12.52 18.01 12.5 16.45 10.31 16.89 4.87 16.85 4.67 16.63 4.32 16.3 4.08 15.9 4 1" +
                "3.6 4 13.39 4.02 13.02 4.19 12.74 4.49 12.65 4.68 12.41 6.5 8 6.5 7.8 6.52 7.44 6.67 7.17 6.94 7.02 " +
                "7.3 7 9 5.3 9.02 5.12 9.08 4.79 9.29 4.58 9.62 4.5 10 4.5 12.5 2.8 12.52 2.44 12.67ZM7.01 17 6.62 16" +
                ".92 6.29 16.71 6.08 16.38 6 16 6.08 15.62 6.29 15.29 6.62 15.08 7 15 7.39 15.08 7.72 15.29 7.93 15.6" +
                "2 8.01 16 7.93 16.38 7.72 16.71 7.39 16.92ZM10.71 16.98 10.3 16.98 9.94 16.83 9.67 16.56 9.52 16.2 9" +
                ".52 15.8 9.67 15.44 9.94 15.17 10.3 15.02 10.71 15.02 11.07 15.17 11.34 15.44 11.49 15.8 11.49 16.2 " +
                "11.34 16.56 11.07 16.83ZM14.21 16.98 13.8 16.98 13.44 16.83 13.17 16.56 13.02 16.2 13.02 15.8 13.17 " +
                "15.44 13.44 15.17 13.8 15.02 14.21 15.02 14.57 15.17 14.84 15.44 14.99 15.8 14.99 16.2 14.84 16.56 1" +
                "4.57 16.83ZM1.83 22.49 2.76 22.44 3.31 22.3 3.82 22.08 4.63 21.62 5.16 21.5 5.56 21.51 5.93 21.6 6.9" +
                "9 22.14 7.52 22.34 8 22.45 8.68 22.5 9.4 22.45 10.01 22.29 11.42 21.57 11.85 21.5 12.29 21.51 12.75 " +
                "21.63 13.65 22.13 14.16 22.33 14.79 22.47 15.33 22.5 15.81 22.47 16.39 22.35 16.92 22.15 18 21.6 18." +
                "7 21.5 19.35 21.6 20.3 22.13 20.82 22.34 21.3 22.45 21.98 22.5 22.36 22.43 22.69 22.22 22.91 21.91 2" +
                "3 21.52 22.99 21.33 22.85 20.97 22.72 20.81 22.41 20.59 21.35 20.4 20.19 19.78 19.67 19.61 19.22 19." +
                "53 18.47 19.51 17.72 19.6 17.03 19.84 15.93 20.4 15.3 20.5 14.7 20.41 13.7 19.87 13.12 19.64 12.28 1" +
                "9.51 11.53 19.52 11.03 19.61 10.51 19.78 9.35 20.4 8.7 20.5 8 20.4 6.92 19.85 6.39 19.65 5.75 19.52 " +
                "5.08 19.51 4.57 19.56 4.03 19.71 2.75 20.37 2.4 20.47 1.78 20.52 1.42 20.68 1.28 20.81 1.07 21.14 1." +
                "01 21.33 1.02 21.72 1.18 22.08 1.31 22.22 1.64 22.43Z\" />";
        }
    }

    /// <summary>The twelve star signs.</summary>
    public static class Zodiac
    {
        /// <summary>Aries, the ram.</summary>
        public const string Aries =
            "<path d=\"M12 21V9.5\" /><path d=\"M12 9.5C12 5.5 10 3 7 3a3.5 3.5 0 0 0-3.5 3.5C3.5 8.5 5 10 6.5 10\" /" +
            "><path d=\"M12 9.5c0-4 2-6.5 5-6.5a3.5 3.5 0 0 1 3.5 3.5c0 2-1.5 3.5-3 3.5\" />";

        /// <summary>Taurus, the bull.</summary>
        public const string Taurus =
            "<circle cx=\"12\" cy=\"15\" r=\"5.5\" /><path d=\"M3.5 3c0 3.6 3.8 6.5 8.5 6.5S20.5 6.6 20.5 3\" />";

        /// <summary>Gemini, the twins.</summary>
        public const string Gemini =
            "<path d=\"M4 3.5c5 1.6 11 1.6 16 0M4 20.5c5-1.6 11-1.6 16 0\" /><path d=\"M8.5 4.9v14.2M15.5 4.9v14.2\" " +
            "/>";

        /// <summary>Cancer, the crab.</summary>
        public const string Cancer =
            "<circle cx=\"7\" cy=\"9\" r=\"3\" /><circle cx=\"17\" cy=\"15\" r=\"3\" /><path d=\"M4 9c0-3.3 3.6-5.5 8-5.5 3.3 " +
            "0 6 1 7.5 3M20 15c0 3.3-3.6 5.5-8 5.5-3.3 0-6-1-7.5-3\" />";

        /// <summary>Leo, the lion.</summary>
        public const string Leo =
            "<circle cx=\"7\" cy=\"15.5\" r=\"3.5\" /><path d=\"M10.5 15.5c0-4-3-6-3-9a4.5 4.5 0 0 1 9 0c0 4-3.5 7-3.5 1" +
            "1a2.5 2.5 0 0 0 5 .3\" />";

        /// <summary>Virgo, the maiden.</summary>
        public const string Virgo =
            "<path d=\"M3 6.5c.8-.8 2.5-.8 2.5 1V18M5.5 8c0-2 3.5-2 3.5 0v10M9 8c0-2 3.5-2 3.5 0v8.5c0 2.5 2 3.5 4" +
            " 2.5\" /><path d=\"M12.5 11c2-2.5 6.5-2.3 6.5.8 0 2.7-3 5.6-7.5 8.7\" />";

        /// <summary>Libra, the scales.</summary>
        public const string Libra =
            "<path d=\"M3 20.5h18\" /><path d=\"M3 16h5.5a4 4 0 1 1 7 0H21\" />";

        /// <summary>Scorpio, the scorpion.</summary>
        public const string Scorpio =
            "<path d=\"M3 6.5c.8-.8 2.5-.8 2.5 1V18M5.5 8c0-2 3.5-2 3.5 0v10M9 8c0-2 3.5-2 3.5 0v10.5a2 2 0 0 0 2 " +
            "2H19\" /><path d=\"m17 18 2.5 2.5L17 23\" />";

        /// <summary>Sagittarius, the archer.</summary>
        public const string Sagittarius =
            "<path d=\"M4 20 20 4\" /><path d=\"M12 4h8v8\" /><path d=\"m6.5 11.5 6 6\" />";

        /// <summary>Capricorn, the sea-goat.</summary>
        public const string Capricorn =
            "<path d=\"M2.5 5.5c1.5-1 3-.3 3.5 1.5L8.5 18 12 5.5l2.5 9.5c.6 2.4 2.2 3.5 3.8 3.5a2.9 2.9 0 0 0 0-5." +
            "8c-2 0-3.3 1.8-3.8 4.6-.5 2.6-2 4.2-4 4.7\" />";

        /// <summary>Aquarius, the water-bearer.</summary>
        public const string Aquarius =
            "<path d=\"m2.5 10 3-3 3 3 3-3 3 3 3-3 3 3 1-1\" /><path d=\"m2.5 17 3-3 3 3 3-3 3 3 3-3 3 3 1-1\" />";

        /// <summary>Pisces, the fish.</summary>
        public const string Pisces =
            "<path d=\"M5 3c3.2 2.4 4.8 5.4 4.8 9S8.2 18.6 5 21M19 3c-3.2 2.4-4.8 5.4-4.8 9s1.6 6.6 4.8 9\" /><path" +
            " d=\"M4 12h16\" />";
    }

    /// <summary>Shining orbs with one to seven stars. Plain, they take the text colour; set --veto-orb-fill, --veto-orb-fill-opacity, --veto-orb-star and --veto-orb-shine to colour them, for example orange with red stars.</summary>
    public static class StarOrbs
    {
        /// <summary>A shining orb with 1 star inside.</summary>
        public const string One =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M12.00 8.90L12.89 11.28L15.42 11.39L13.44 12.97L14.12 15.41L12.00 14.01L9.88 15.41L10.56 12.97L8.58 " +
            "11.39L11.11 11.28Z\" />";

        /// <summary>A shining orb with 2 stars inside.</summary>
        public const string Two =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M9.30 9.90L9.94 11.62L11.77 11.70L10.34 12.84L10.83 14.60L9.30 13.59L7.77 14.60L8.26 12.84L6.83 11.7" +
            "0L8.66 11.62ZM14.70 9.90L15.34 11.62L17.17 11.70L15.74 12.84L16.23 14.60L14.70 13.59L13.17 14.60L13." +
            "66 12.84L12.23 11.70L14.06 11.62Z\" />";

        /// <summary>A shining orb with 3 stars inside.</summary>
        public const string Three =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M12.00 7.10L12.57 8.62L14.19 8.69L12.92 9.70L13.35 11.26L12.00 10.37L10.65 11.26L11.08 9.70L9.81 8.6" +
            "9L11.43 8.62ZM9.00 12.30L9.57 13.82L11.19 13.89L9.92 14.90L10.35 16.46L9.00 15.57L7.65 16.46L8.08 14" +
            ".90L6.81 13.89L8.43 13.82ZM15.00 12.30L15.57 13.82L17.19 13.89L15.92 14.90L16.35 16.46L15.00 15.57L1" +
            "3.65 16.46L14.08 14.90L12.81 13.89L14.43 13.82Z\" />";

        /// <summary>A shining orb with 4 stars inside.</summary>
        public const string Four =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M9.40 7.70L9.92 9.09L11.40 9.15L10.24 10.07L10.63 11.50L9.40 10.68L8.17 11.50L8.56 10.07L7.40 9.15L8" +
            ".88 9.09ZM14.60 7.70L15.12 9.09L16.60 9.15L15.44 10.07L15.83 11.50L14.60 10.68L13.37 11.50L13.76 10." +
            "07L12.60 9.15L14.08 9.09ZM9.40 12.90L9.92 14.29L11.40 14.35L10.24 15.27L10.63 16.70L9.40 15.88L8.17 " +
            "16.70L8.56 15.27L7.40 14.35L8.88 14.29ZM14.60 12.90L15.12 14.29L16.60 14.35L15.44 15.27L15.83 16.70L" +
            "14.60 15.88L13.37 16.70L13.76 15.27L12.60 14.35L14.08 14.29Z\" />";

        /// <summary>A shining orb with 5 stars inside.</summary>
        public const string Five =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M12.00 6.50L12.47 7.75L13.81 7.81L12.76 8.65L13.12 9.94L12.00 9.20L10.88 9.94L11.24 8.65L10.19 7.81L" +
            "11.53 7.75ZM8.00 9.70L8.47 10.95L9.81 11.01L8.76 11.85L9.12 13.14L8.00 12.40L6.88 13.14L7.24 11.85L6" +
            ".19 11.01L7.53 10.95ZM16.00 9.70L16.47 10.95L17.81 11.01L16.76 11.85L17.12 13.14L16.00 12.40L14.88 1" +
            "3.14L15.24 11.85L14.19 11.01L15.53 10.95ZM9.50 14.10L9.97 15.35L11.31 15.41L10.26 16.25L10.62 17.54L" +
            "9.50 16.80L8.38 17.54L8.74 16.25L7.69 15.41L9.03 15.35ZM14.50 14.10L14.97 15.35L16.31 15.41L15.26 16" +
            ".25L15.62 17.54L14.50 16.80L13.38 17.54L13.74 16.25L12.69 15.41L14.03 15.35Z\" />";

        /// <summary>A shining orb with 6 stars inside.</summary>
        public const string Six =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M8.00 8.30L8.42 9.42L9.62 9.47L8.68 10.22L9.00 11.38L8.00 10.71L7.00 11.38L7.32 10.22L6.38 9.47L7.58" +
            " 9.42ZM12.00 8.30L12.42 9.42L13.62 9.47L12.68 10.22L13.00 11.38L12.00 10.71L11.00 11.38L11.32 10.22L" +
            "10.38 9.47L11.58 9.42ZM16.00 8.30L16.42 9.42L17.62 9.47L16.68 10.22L17.00 11.38L16.00 10.71L15.00 11" +
            ".38L15.32 10.22L14.38 9.47L15.58 9.42ZM8.00 12.90L8.42 14.02L9.62 14.07L8.68 14.82L9.00 15.98L8.00 1" +
            "5.31L7.00 15.98L7.32 14.82L6.38 14.07L7.58 14.02ZM12.00 12.90L12.42 14.02L13.62 14.07L12.68 14.82L13" +
            ".00 15.98L12.00 15.31L11.00 15.98L11.32 14.82L10.38 14.07L11.58 14.02ZM16.00 12.90L16.42 14.02L17.62" +
            " 14.07L16.68 14.82L17.00 15.98L16.00 15.31L15.00 15.98L15.32 14.82L14.38 14.07L15.58 14.02Z\" />";

        /// <summary>A shining orb with 7 stars inside.</summary>
        public const string Seven =
            "<circle cx=\"12\" cy=\"12\" r=\"9.5\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(-" +
            "-veto-orb-fill-opacity, 0.12)\" /><path d=\"M6.5 8.5a6.5 6.5 0 0 1 3.5-3.4\" style=\"stroke: var(--veto-" +
            "orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"" +
            "M12.00 10.70L12.39 11.76L13.52 11.81L12.64 12.51L12.94 13.59L12.00 12.97L11.06 13.59L11.36 12.51L10." +
            "48 11.81L11.61 11.76ZM12.00 6.20L12.37 7.19L13.43 7.24L12.60 7.89L12.88 8.91L12.00 8.33L11.12 8.91L1" +
            "1.40 7.89L10.57 7.24L11.63 7.19ZM15.98 8.50L16.35 9.49L17.41 9.54L16.58 10.19L16.87 11.21L15.98 10.6" +
            "3L15.10 11.21L15.38 10.19L14.56 9.54L15.61 9.49ZM15.98 13.10L16.35 14.09L17.41 14.14L16.58 14.79L16." +
            "87 15.81L15.98 15.23L15.10 15.81L15.38 14.79L14.56 14.14L15.61 14.09ZM12.00 15.40L12.37 16.39L13.43 " +
            "16.44L12.60 17.09L12.88 18.11L12.00 17.53L11.12 18.11L11.40 17.09L10.57 16.44L11.63 16.39ZM8.02 13.1" +
            "0L8.39 14.09L9.44 14.14L8.62 14.79L8.90 15.81L8.02 15.23L7.13 15.81L7.42 14.79L6.59 14.14L7.65 14.09" +
            "ZM8.02 8.50L8.39 9.49L9.44 9.54L8.62 10.19L8.90 11.21L8.02 10.63L7.13 11.21L7.42 10.19L6.59 9.54L7.6" +
            "5 9.49Z\" />";

        /// <summary>All seven star orbs in a ring, glossy, the way they gather before a wish.</summary>
        public const string All =
            "<circle cx=\"12.00\" cy=\"4.00\" r=\"3.05\" stroke-width=\".8\" style=\"fill: var(--veto-orb-fill, currentCol" +
            "or); fill-opacity: var(--veto-orb-fill-opacity, 0.12)\" /><path stroke-width=\".55\" style=\"stroke: var" +
            "(--veto-orb-shine, currentColor)\" d=\"M9.80 3.85A2.29 2.29 0 0 1 11.70 1.80\" /><circle cx=\"10.72\" cy=" +
            "\"2.63\" r=\"0.27\" stroke=\"none\" style=\"fill: var(--veto-orb-shine, currentColor)\" /><path stroke=\"none" +
            "\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"M12.00 2.90L12.33 3.79L13.28 3.83L12.54 4.42L1" +
            "2.79 5.33L12.00 4.81L11.21 5.33L11.46 4.42L10.72 3.83L11.67 3.79Z\" /><circle cx=\"18.25\" cy=\"7.01\" r=" +
            "\"3.05\" stroke-width=\".8\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(--veto-o" +
            "rb-fill-opacity, 0.12)\" /><path stroke-width=\".55\" style=\"stroke: var(--veto-orb-shine, currentColor" +
            ")\" d=\"M16.06 6.86A2.29 2.29 0 0 1 17.95 4.82\" /><circle cx=\"16.97\" cy=\"5.64\" r=\"0.27\" stroke=\"none\" " +
            "style=\"fill: var(--veto-orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-" +
            "star, currentColor)\" d=\"M17.34 6.40L17.57 7.01L18.21 7.03L17.71 7.44L17.88 8.06L17.34 7.70L16.80 8.0" +
            "6L16.97 7.44L16.47 7.03L17.11 7.01ZM19.17 6.40L19.40 7.01L20.04 7.03L19.54 7.44L19.71 8.06L19.17 7.7" +
            "0L18.63 8.06L18.80 7.44L18.30 7.03L18.94 7.01Z\" /><circle cx=\"19.80\" cy=\"13.78\" r=\"3.05\" stroke-widt" +
            "h=\".8\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(--veto-orb-fill-opacity, 0" +
            ".12)\" /><path stroke-width=\".55\" style=\"stroke: var(--veto-orb-shine, currentColor)\" d=\"M17.60 13.63" +
            "A2.29 2.29 0 0 1 19.49 11.58\" /><circle cx=\"18.52\" cy=\"12.41\" r=\"0.27\" stroke=\"none\" style=\"fill: va" +
            "r(--veto-orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentCo" +
            "lor)\" d=\"M19.80 12.26L20.01 12.82L20.61 12.85L20.14 13.22L20.30 13.80L19.80 13.47L19.30 13.80L19.46 " +
            "13.22L18.99 12.85L19.59 12.82ZM18.88 13.84L19.10 14.40L19.70 14.43L19.23 14.81L19.39 15.39L18.88 15." +
            "05L18.38 15.39L18.54 14.81L18.07 14.43L18.67 14.40ZM20.71 13.84L20.93 14.40L21.53 14.43L21.06 14.81L" +
            "21.22 15.39L20.71 15.05L20.21 15.39L20.37 14.81L19.90 14.43L20.50 14.40Z\" /><circle cx=\"15.47\" cy=\"1" +
            "9.21\" r=\"3.05\" stroke-width=\".8\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(" +
            "--veto-orb-fill-opacity, 0.12)\" /><path stroke-width=\".55\" style=\"stroke: var(--veto-orb-shine, curr" +
            "entColor)\" d=\"M13.28 19.06A2.29 2.29 0 0 1 15.17 17.01\" /><circle cx=\"14.19\" cy=\"17.84\" r=\"0.27\" str" +
            "oke=\"none\" style=\"fill: var(--veto-orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(" +
            "--veto-orb-star, currentColor)\" d=\"M14.65 17.84L14.84 18.34L15.37 18.36L14.95 18.70L15.10 19.21L14.6" +
            "5 18.92L14.20 19.21L14.34 18.70L13.92 18.36L14.46 18.34ZM16.29 17.84L16.48 18.34L17.02 18.36L16.60 1" +
            "8.70L16.74 19.21L16.29 18.92L15.85 19.21L15.99 18.70L15.57 18.36L16.11 18.34ZM14.65 19.48L14.84 19.9" +
            "9L15.37 20.01L14.95 20.34L15.10 20.86L14.65 20.57L14.20 20.86L14.34 20.34L13.92 20.01L14.46 19.99ZM1" +
            "6.29 19.48L16.48 19.99L17.02 20.01L16.60 20.34L16.74 20.86L16.29 20.57L15.85 20.86L15.99 20.34L15.57" +
            " 20.01L16.11 19.99Z\" /><circle cx=\"8.53\" cy=\"19.21\" r=\"3.05\" stroke-width=\".8\" style=\"fill: var(--ve" +
            "to-orb-fill, currentColor); fill-opacity: var(--veto-orb-fill-opacity, 0.12)\" /><path stroke-width=\"" +
            ".55\" style=\"stroke: var(--veto-orb-shine, currentColor)\" d=\"M6.33 19.06A2.29 2.29 0 0 1 8.22 17.01\" " +
            "/><circle cx=\"7.25\" cy=\"17.84\" r=\"0.27\" stroke=\"none\" style=\"fill: var(--veto-orb-shine, currentColo" +
            "r)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"M8.53 17.56L8.69 18.00" +
            "L9.17 18.02L8.80 18.32L8.92 18.77L8.53 18.51L8.13 18.77L8.26 18.32L7.89 18.02L8.36 18.00ZM7.37 18.54" +
            "L7.54 18.98L8.01 19.00L7.64 19.29L7.76 19.75L7.37 19.49L6.98 19.75L7.10 19.29L6.73 19.00L7.20 18.98Z" +
            "M9.69 18.54L9.85 18.98L10.33 19.00L9.96 19.29L10.08 19.75L9.69 19.49L9.29 19.75L9.42 19.29L9.05 19.0" +
            "0L9.52 18.98ZM7.80 19.88L7.96 20.32L8.44 20.34L8.06 20.64L8.19 21.09L7.80 20.83L7.40 21.09L7.53 20.6" +
            "4L7.16 20.34L7.63 20.32ZM9.26 19.88L9.43 20.32L9.90 20.34L9.53 20.64L9.66 21.09L9.26 20.83L8.87 21.0" +
            "9L8.99 20.64L8.62 20.34L9.10 20.32Z\" /><circle cx=\"4.20\" cy=\"13.78\" r=\"3.05\" stroke-width=\".8\" style" +
            "=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(--veto-orb-fill-opacity, 0.12)\" /><pat" +
            "h stroke-width=\".55\" style=\"stroke: var(--veto-orb-shine, currentColor)\" d=\"M2.00 13.63A2.29 2.29 0 " +
            "0 1 3.90 11.58\" /><circle cx=\"2.92\" cy=\"12.41\" r=\"0.27\" stroke=\"none\" style=\"fill: var(--veto-orb-sh" +
            "ine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, currentColor)\" d=\"M3.04 " +
            "12.80L3.19 13.21L3.62 13.23L3.29 13.49L3.40 13.91L3.04 13.67L2.68 13.91L2.80 13.49L2.46 13.23L2.89 1" +
            "3.21ZM4.20 12.80L4.35 13.21L4.78 13.23L4.44 13.49L4.56 13.91L4.20 13.67L3.84 13.91L3.96 13.49L3.62 1" +
            "3.23L4.05 13.21ZM5.36 12.80L5.51 13.21L5.94 13.23L5.60 13.49L5.72 13.91L5.36 13.67L5.00 13.91L5.12 1" +
            "3.49L4.78 13.23L5.21 13.21ZM3.04 14.27L3.19 14.67L3.62 14.69L3.29 14.96L3.40 15.37L3.04 15.13L2.68 1" +
            "5.37L2.80 14.96L2.46 14.69L2.89 14.67ZM4.20 14.27L4.35 14.67L4.78 14.69L4.44 14.96L4.56 15.37L4.20 1" +
            "5.13L3.84 15.37L3.96 14.96L3.62 14.69L4.05 14.67ZM5.36 14.27L5.51 14.67L5.94 14.69L5.60 14.96L5.72 1" +
            "5.37L5.36 15.13L5.00 15.37L5.12 14.96L4.78 14.69L5.21 14.67Z\" /><circle cx=\"5.75\" cy=\"7.01\" r=\"3.05\"" +
            " stroke-width=\".8\" style=\"fill: var(--veto-orb-fill, currentColor); fill-opacity: var(--veto-orb-fil" +
            "l-opacity, 0.12)\" /><path stroke-width=\".55\" style=\"stroke: var(--veto-orb-shine, currentColor)\" d=\"" +
            "M3.55 6.86A2.29 2.29 0 0 1 5.44 4.82\" /><circle cx=\"4.46\" cy=\"5.64\" r=\"0.27\" stroke=\"none\" style=\"fi" +
            "ll: var(--veto-orb-shine, currentColor)\" /><path stroke=\"none\" style=\"fill: var(--veto-orb-star, cur" +
            "rentColor)\" d=\"M5.75 6.74L5.89 7.12L6.30 7.14L5.98 7.39L6.09 7.79L5.75 7.56L5.40 7.79L5.51 7.39L5.19" +
            " 7.14L5.60 7.12ZM5.75 5.46L5.87 5.80L6.24 5.81L5.95 6.04L6.05 6.39L5.75 6.19L5.44 6.39L5.54 6.04L5.2" +
            "5 5.81L5.62 5.80ZM7.01 6.13L7.14 6.47L7.51 6.49L7.22 6.71L7.32 7.07L7.01 6.86L6.71 7.07L6.81 6.71L6." +
            "52 6.49L6.89 6.47ZM7.01 7.47L7.14 7.81L7.51 7.83L7.22 8.06L7.32 8.41L7.01 8.21L6.71 8.41L6.81 8.06L6" +
            ".52 7.83L6.89 7.81ZM5.75 8.14L5.87 8.48L6.24 8.50L5.95 8.73L6.05 9.08L5.75 8.88L5.44 9.08L5.54 8.73L" +
            "5.25 8.50L5.62 8.48ZM4.48 7.47L4.61 7.81L4.97 7.83L4.68 8.06L4.78 8.41L4.48 8.21L4.17 8.41L4.27 8.06" +
            "L3.98 7.83L4.35 7.81ZM4.48 6.13L4.61 6.47L4.97 6.49L4.68 6.71L4.78 7.07L4.48 6.86L4.17 7.07L4.27 6.7" +
            "1L3.98 6.49L4.35 6.47Z\" />";
    }

    /// <summary>
    /// AI assistants and model makers, solid like the logos themselves (shapes from Simple Icons,
    /// CC0). Like the brand marks above, these are their owners' trademarks.
    /// </summary>
    public static class AI
    {
        /// <summary>Claude's spark (Anthropic).</summary>
        public const string Claude =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"m4.7144 15.9555 4.7174-2.6471.079-.2307-.079-.1275h-.2307" +
            "l-.7893-.0486-2.6956-.0729-2.3375-.0971-2.2646-.1214-.5707-.1215-.5343-.7042.0546-.3522.4797-.3218.6" +
            "86.0608 1.5179.1032 2.2767.1578 1.6514.0972 2.4468.255h.3886l.0546-.1579-.1336-.0971-.1032-.0972L6.9" +
            "73 9.8356l-2.55-1.6879-1.3356-.9714-.7225-.4918-.3643-.4614-.1578-1.0078.6557-.7225.8803.0607.2246.0" +
            "607.8925.686 1.9064 1.4754 2.4893 1.8336.3643.3035.1457-.1032.0182-.0728-.164-.2733-1.3539-2.4467-1." +
            "445-2.4893-.6435-1.032-.17-.6194c-.0607-.255-.1032-.4674-.1032-.7285L6.287.1335 6.6997 0l.9957.1336." +
            "419.3642.6192 1.4147 1.0018 2.2282 1.5543 3.0296.4553.8985.2429.8318.091.255h.1579v-.1457l.1275-1.70" +
            "6.2368-2.0947.2307-2.6957.0789-.7589.3764-.9107.7468-.4918.5828.2793.4797.686-.0668.4433-.2853 1.851" +
            "7-.5586 2.9021-.3643 1.9429h.2125l.2429-.2429.9835-1.3053 1.6514-2.0643.7286-.8196.85-.9046.5464-.43" +
            "11h1.0321l.759 1.1293-.34 1.1657-1.0625 1.3478-.8804 1.1414-1.2628 1.7-.7893 1.36.0729.1093.1882-.01" +
            "83 2.8535-.607 1.5421-.2794 1.8396-.3157.8318.3886.091.3946-.3278.8075-1.967.4857-2.3072.4614-3.4364" +
            ".8136-.0425.0304.0486.0607 1.5482.1457.6618.0364h1.621l3.0175.2247.7892.522.4736.6376-.079.4857-1.21" +
            "42.6193-1.6393-.3886-3.825-.9107-1.3113-.3279h-.1822v.1093l1.0929 1.0686 2.0035 1.8092 2.5075 2.3314" +
            ".1275.5768-.3218.4554-.34-.0486-2.2039-1.6575-.85-.7468-1.9246-1.621h-.1275v.17l.4432.6496 2.3436 3." +
            "5214.1214 1.0807-.17.3521-.6071.2125-.6679-.1214-1.3721-1.9246L14.38 17.959l-1.1414-1.9428-.1397.079" +
            "-.674 7.2552-.3156.3703-.7286.2793-.6071-.4614-.3218-.7468.3218-1.4753.3886-1.9246.3157-1.53.2853-1." +
            "9004.17-.6314-.0121-.0425-.1397.0182-1.4328 1.9672-2.1796 2.9446-1.7243 1.8456-.4128.164-.7164-.3704" +
            ".0667-.6618.4008-.5889 2.386-3.0357 1.4389-1.882.929-1.0868-.0062-.1579h-.0546l-6.3385 4.1164-1.1293" +
            ".1457-.4857-.4554.0608-.7467.2307-.2429 1.9064-1.3114Z\" />";

        /// <summary>Anthropic's A\ wordmark.</summary>
        public const string Anthropic =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M17.3041 3.541h-3.6718l6.696 16.918H24Zm-10.6082 0L0 20.4" +
            "59h3.7442l1.3693-3.5527h7.0052l1.3693 3.5528h3.7442L10.5363 3.5409Zm-.3712 10.2232 2.2914-5.9456 2.2" +
            "914 5.9456Z\" />";

        /// <summary>Google Gemini's four-point star.</summary>
        public const string Gemini =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M11.04 19.32Q12 21.51 12 24q0-2.49.93-4.68.96-2.19 2.58-3" +
            ".81t3.81-2.55Q21.51 12 24 12q-2.49 0-4.68-.93a12.3 12.3 0 0 1-3.81-2.58 12.3 12.3 0 0 1-2.58-3.81Q12" +
            " 2.49 12 0q0 2.49-.96 4.68-.93 2.19-2.55 3.81a12.3 12.3 0 0 1-3.81 2.58Q2.49 12 0 12q2.49 0 4.68.96 " +
            "2.19.93 3.81 2.55t2.55 3.81\" />";

        /// <summary>OpenAI's knot.</summary>
        public const string OpenAI =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M22.2819 9.8211a5.9847 5.9847 0 0 0-.5157-4.9108 6.0462 6" +
            ".0462 0 0 0-6.5098-2.9A6.0651 6.0651 0 0 0 4.9807 4.1818a5.9847 5.9847 0 0 0-3.9977 2.9 6.0462 6.046" +
            "2 0 0 0 .7427 7.0966 5.98 5.98 0 0 0 .511 4.9107 6.051 6.051 0 0 0 6.5146 2.9001A5.9847 5.9847 0 0 0" +
            " 13.2599 24a6.0557 6.0557 0 0 0 5.7718-4.2058 5.9894 5.9894 0 0 0 3.9977-2.9001 6.0557 6.0557 0 0 0-" +
            ".7475-7.0729zm-9.022 12.6081a4.4755 4.4755 0 0 1-2.8764-1.0408l.1419-.0804 4.7783-2.7582a.7948.7948 " +
            "0 0 0 .3927-.6813v-6.7369l2.02 1.1686a.071.071 0 0 1 .038.052v5.5826a4.504 4.504 0 0 1-4.4945 4.4944" +
            "zm-9.6607-4.1254a4.4708 4.4708 0 0 1-.5346-3.0137l.142.0852 4.783 2.7582a.7712.7712 0 0 0 .7806 0l5." +
            "8428-3.3685v2.3324a.0804.0804 0 0 1-.0332.0615L9.74 19.9502a4.4992 4.4992 0 0 1-6.1408-1.6464zM2.340" +
            "8 7.8956a4.485 4.485 0 0 1 2.3655-1.9728V11.6a.7664.7664 0 0 0 .3879.6765l5.8144 3.3543-2.0201 1.168" +
            "5a.0757.0757 0 0 1-.071 0l-4.8303-2.7865A4.504 4.504 0 0 1 2.3408 7.872zm16.5963 3.8558L13.1038 8.36" +
            "4 15.1192 7.2a.0757.0757 0 0 1 .071 0l4.8303 2.7913a4.4944 4.4944 0 0 1-.6765 8.1042v-5.6772a.79.79 " +
            "0 0 0-.407-.667zm2.0107-3.0231l-.142-.0852-4.7735-2.7818a.7759.7759 0 0 0-.7854 0L9.409 9.2297V6.897" +
            "4a.0662.0662 0 0 1 .0284-.0615l4.8303-2.7866a4.4992 4.4992 0 0 1 6.6802 4.66zM8.3065 12.863l-2.02-1." +
            "1638a.0804.0804 0 0 1-.038-.0567V6.0742a4.4992 4.4992 0 0 1 7.3757-3.4537l-.142.0805L8.704 5.459a.79" +
            "48.7948 0 0 0-.3927.6813zm1.0976-2.3654l2.602-1.4998 2.6069 1.4998v2.9994l-2.5974 1.4997-2.6067-1.49" +
            "97Z\" />";

        /// <summary>DeepSeek's whale.</summary>
        public const string DeepSeek =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M23.748 4.651c-.254-.124-.364.113-.512.233-.051.04-.094.0" +
            "9-.137.137-.372.397-.806.657-1.373.626-.829-.046-1.537.214-2.163.848-.133-.782-.575-1.248-1.247-1.54" +
            "8-.352-.155-.708-.311-.955-.65-.172-.24-.219-.509-.305-.774-.055-.16-.11-.323-.293-.35-.2-.031-.278." +
            "136-.356.276-.313.572-.434 1.202-.422 1.84.027 1.436.633 2.58 1.838 3.393.137.094.172.187.129.323-.0" +
            "82.28-.18.553-.266.833-.055.179-.137.218-.328.14a5.5 5.5 0 0 1-1.737-1.179c-.857-.828-1.631-1.743-2." +
            "597-2.46a12 12 0 0 0-.689-.47c-.985-.957.13-1.743.387-1.836.27-.098.094-.433-.778-.428-.872.003-1.67" +
            ".295-2.687.685a3 3 0 0 1-.465.136 9.6 9.6 0 0 0-2.883-.101c-1.885.21-3.39 1.1-4.497 2.622C.082 8.776" +
            "-.231 10.854.152 13.02c.403 2.284 1.568 4.175 3.36 5.653 1.857 1.533 3.997 2.284 6.438 2.14 1.482-.0" +
            "85 3.132-.284 4.994-1.86.47.234.962.328 1.78.398.629.058 1.235-.031 1.705-.129.735-.155.684-.836.418" +
            "-.961-2.155-1.004-1.682-.595-2.112-.926 1.095-1.295 2.768-3.598 3.284-6.733.05-.346.115-.834.108-1.1" +
            "14-.004-.171.035-.238.23-.257a4.2 4.2 0 0 0 1.545-.475c1.397-.763 1.96-2.016 2.093-3.517.02-.23-.004" +
            "-.467-.247-.588M11.58 18.168c-2.088-1.642-3.101-2.183-3.52-2.16-.39.024-.32.472-.234.763.09.288.207." +
            "487.371.74.114.167.192.416-.113.603-.673.416-1.842-.14-1.897-.168-1.361-.801-2.5-1.86-3.301-3.306-.7" +
            "75-1.393-1.225-2.888-1.299-4.482-.02-.385.094-.522.477-.592a4.7 4.7 0 0 1 1.53-.038c2.131.311 3.946 " +
            "1.264 5.467 2.774.868.86 1.525 1.887 2.202 2.89.72 1.066 1.494 2.082 2.48 2.915.348.291.626.513.892." +
            "677-.802.09-2.14.109-3.055-.615zm1.001-6.44a.306.306 0 0 1 .415-.287.3.3 0 0 1 .113.074.3.3 0 0 1 .0" +
            "86.214c0 .17-.136.307-.308.307a.303.303 0 0 1-.306-.307m3.11 1.596c-.2.081-.4.151-.591.16a1.25 1.25 " +
            "0 0 1-.798-.254c-.274-.23-.47-.358-.551-.758a1.7 1.7 0 0 1 .015-.588c.07-.327-.007-.537-.238-.727-.1" +
            "88-.156-.426-.199-.689-.199a.6.6 0 0 1-.254-.078.253.253 0 0 1-.114-.358 1 1 0 0 1 .192-.21c.356-.20" +
            "2.767-.136 1.146.016.352.144.618.408 1.001.782.392.451.462.576.685.915.176.264.336.536.446.848.066.1" +
            "94-.02.353-.25.45\" />";

        /// <summary>Mistral AI's pixel M.</summary>
        public const string Mistral =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M17.143 3.429v3.428h-3.429v3.429h-3.428V6.857H6.857V3.43H" +
            "3.43v13.714H0v3.428h10.286v-3.428H6.857v-3.429h3.429v3.429h3.429v-3.429h3.428v3.429h-3.428v3.428H24v" +
            "-3.428h-3.43V3.429z\" />";

        /// <summary>Meta's infinity loop (Llama).</summary>
        public const string Meta =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M6.915 4.03c-1.968 0-3.683 1.28-4.871 3.113C.704 9.208 0 " +
            "11.883 0 14.449c0 .706.07 1.369.21 1.973a6.624 6.624 0 0 0 .265.86 5.297 5.297 0 0 0 .371.761c.696 1" +
            ".159 1.818 1.927 3.593 1.927 1.497 0 2.633-.671 3.965-2.444.76-1.012 1.144-1.626 2.663-4.32l.756-1.3" +
            "39.186-.325c.061.1.121.196.183.3l2.152 3.595c.724 1.21 1.665 2.556 2.47 3.314 1.046.987 1.992 1.22 3" +
            ".06 1.22 1.075 0 1.876-.355 2.455-.843a3.743 3.743 0 0 0 .81-.973c.542-.939.861-2.127.861-3.745 0-2." +
            "72-.681-5.357-2.084-7.45-1.282-1.912-2.957-2.93-4.716-2.93-1.047 0-2.088.467-3.053 1.308-.652.57-1.2" +
            "57 1.29-1.82 2.05-.69-.875-1.335-1.547-1.958-2.056-1.182-.966-2.315-1.303-3.454-1.303zm10.16 2.053c1" +
            ".147 0 2.188.758 2.992 1.999 1.132 1.748 1.647 4.195 1.647 6.4 0 1.548-.368 2.9-1.839 2.9-.58 0-1.02" +
            "7-.23-1.664-1.004-.496-.601-1.343-1.878-2.832-4.358l-.617-1.028a44.908 44.908 0 0 0-1.255-1.98c.07-." +
            "109.141-.224.211-.327 1.12-1.667 2.118-2.602 3.358-2.602zm-10.201.553c1.265 0 2.058.791 2.675 1.446." +
            "307.327.737.871 1.234 1.579l-1.02 1.566c-.757 1.163-1.882 3.017-2.837 4.338-1.191 1.649-1.81 1.817-2" +
            ".486 1.817-.524 0-1.038-.237-1.383-.794-.263-.426-.464-1.13-.464-2.046 0-2.221.63-4.535 1.66-6.088.4" +
            "54-.687.964-1.226 1.533-1.533a2.264 2.264 0 0 1 1.088-.285z\" />";

        /// <summary>Perplexity's mark.</summary>
        public const string Perplexity =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M22.3977 7.0896h-2.3106V.0676l-7.5094 6.3542V.1577h-1.155" +
            "4v6.1966L4.4904 0v7.0896H1.6023v10.3976h2.8882V24l6.932-6.3591v6.2005h1.1554v-6.0469l6.9318 6.1807v-" +
            "6.4879h2.8882V7.0896zm-3.4657-4.531v4.531h-5.355l5.355-4.531zm-13.2862.0676 4.8691 4.4634H5.6458V2.6" +
            "262zM2.7576 16.332V8.245h7.8476l-6.1149 6.1147v1.9723H2.7576zm2.8882 5.0404v-3.8852h.0001v-2.6488l5." +
            "7763-5.7764v7.0111l-5.7764 5.2993zm12.7086.0248-5.7766-5.1509V9.0618l5.7766 5.7766v6.5588zm2.8882-5." +
            "0652h-1.733v-1.9723L13.3948 8.245h7.8478v8.087z\" />";

        /// <summary>GitHub Copilot's face.</summary>
        public const string Copilot =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M23.922 16.997C23.061 18.492 18.063 22.02 12 22.02 5.937 " +
            "22.02.939 18.492.078 16.997A.641.641 0 0 1 0 16.741v-2.869a.883.883 0 0 1 .053-.22c.372-.935 1.347-2" +
            ".292 2.605-2.656.167-.429.414-1.055.644-1.517a10.098 10.098 0 0 1-.052-1.086c0-1.331.282-2.499 1.132" +
            "-3.368.397-.406.89-.717 1.474-.952C7.255 2.937 9.248 1.98 11.978 1.98c2.731 0 4.767.957 6.166 2.093." +
            "584.235 1.077.546 1.474.952.85.869 1.132 2.037 1.132 3.368 0 .368-.014.733-.052 1.086.23.462.477 1.0" +
            "88.644 1.517 1.258.364 2.233 1.721 2.605 2.656a.841.841 0 0 1 .053.22v2.869a.641.641 0 0 1-.078.256Z" +
            "m-11.75-5.992h-.344a4.359 4.359 0 0 1-.355.508c-.77.947-1.918 1.492-3.508 1.492-1.725 0-2.989-.359-3" +
            ".782-1.259a2.137 2.137 0 0 1-.085-.104L4 11.746v6.585c1.435.779 4.514 2.179 8 2.179 3.486 0 6.565-1." +
            "4 8-2.179v-6.585l-.098-.104s-.033.045-.085.104c-.793.9-2.057 1.259-3.782 1.259-1.59 0-2.738-.545-3.5" +
            "08-1.492a4.359 4.359 0 0 1-.355-.508Zm2.328 3.25c.549 0 1 .451 1 1v2c0 .549-.451 1-1 1-.549 0-1-.451" +
            "-1-1v-2c0-.549.451-1 1-1Zm-5 0c.549 0 1 .451 1 1v2c0 .549-.451 1-1 1-.549 0-1-.451-1-1v-2c0-.549.451" +
            "-1 1-1Zm3.313-6.185c.136 1.057.403 1.913.878 2.497.442.544 1.134.938 2.344.938 1.573 0 2.292-.337 2." +
            "657-.751.384-.435.558-1.15.558-2.361 0-1.14-.243-1.847-.705-2.319-.477-.488-1.319-.862-2.824-1.025-1" +
            ".487-.161-2.192.138-2.533.529-.269.307-.437.808-.438 1.578v.021c0 .265.021.562.063.893Zm-1.626 0c.04" +
            "2-.331.063-.628.063-.894v-.02c-.001-.77-.169-1.271-.438-1.578-.341-.391-1.046-.69-2.533-.529-1.505.1" +
            "63-2.347.537-2.824 1.025-.462.472-.705 1.179-.705 2.319 0 1.211.175 1.926.558 2.361.365.414 1.084.75" +
            "1 2.657.751 1.21 0 1.902-.394 2.344-.938.475-.584.742-1.44.878-2.497Z\" />";

        /// <summary>Hugging Face's smiley.</summary>
        public const string HuggingFace =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M12.025 1.13c-5.77 0-10.449 4.647-10.449 10.378 0 1.112.1" +
            "78 2.181.503 3.185.064-.222.203-.444.416-.577a.96.96 0 0 1 .524-.15c.293 0 .584.124.84.284.278.173.4" +
            "8.408.71.694.226.282.458.611.684.951v-.014c.017-.324.106-.622.264-.874s.403-.487.762-.543c.3-.047.59" +
            "6.06.787.203s.31.313.4.467c.15.257.212.468.233.542.01.026.653 1.552 1.657 2.54.616.605 1.01 1.223 1." +
            "082 1.912.055.537-.096 1.059-.38 1.572.637.121 1.294.187 1.967.187.657 0 1.298-.063 1.921-.178-.287-" +
            ".517-.44-1.041-.384-1.581.07-.69.465-1.307 1.081-1.913 1.004-.987 1.647-2.513 1.657-2.539.021-.074.0" +
            "83-.285.233-.542.09-.154.208-.323.4-.467a1.08 1.08 0 0 1 .787-.203c.359.056.604.29.762.543s.247.55.2" +
            "65.874v.015c.225-.34.457-.67.683-.952.23-.286.432-.52.71-.694.257-.16.547-.284.84-.285a.97.97 0 0 1 " +
            ".524.151c.228.143.373.388.43.625l.006.04a10.3 10.3 0 0 0 .534-3.273c0-5.731-4.678-10.378-10.449-10.3" +
            "78M8.327 6.583a1.5 1.5 0 0 1 .713.174 1.487 1.487 0 0 1 .617 2.013c-.183.343-.762-.214-1.102-.094-.3" +
            "8.134-.532.914-.917.71a1.487 1.487 0 0 1 .69-2.803m7.486 0a1.487 1.487 0 0 1 .689 2.803c-.385.204-.5" +
            "36-.576-.916-.71-.34-.12-.92.437-1.103.094a1.487 1.487 0 0 1 .617-2.013 1.5 1.5 0 0 1 .713-.174m-10." +
            "68 1.55a.96.96 0 1 1 0 1.921.96.96 0 0 1 0-1.92m13.838 0a.96.96 0 1 1 0 1.92.96.96 0 0 1 0-1.92M8.48" +
            "9 11.458c.588.01 1.965 1.157 3.572 1.164 1.607-.007 2.984-1.155 3.572-1.164.196-.003.305.12.305.454 " +
            "0 .886-.424 2.328-1.563 3.202-.22-.756-1.396-1.366-1.63-1.32q-.011.001-.02.006l-.044.026-.01.008-.03" +
            ".024q-.018.017-.035.036l-.032.04a1 1 0 0 0-.058.09l-.014.025q-.049.088-.11.19a1 1 0 0 1-.083.116 1.2" +
            " 1.2 0 0 1-.173.18q-.035.029-.075.058a1.3 1.3 0 0 1-.251-.243 1 1 0 0 1-.076-.107c-.124-.193-.177-.3" +
            "63-.337-.444-.034-.016-.104-.008-.2.022q-.094.03-.216.087-.06.028-.125.063l-.13.074q-.067.04-.136.08" +
            "6a3 3 0 0 0-.135.096 3 3 0 0 0-.26.219 2 2 0 0 0-.12.121 2 2 0 0 0-.106.128l-.002.002a2 2 0 0 0-.09." +
            "132l-.001.001a1.2 1.2 0 0 0-.105.212q-.013.036-.024.073c-1.139-.875-1.563-2.317-1.563-3.203 0-.334.1" +
            "09-.457.305-.454m.836 10.354c.824-1.19.766-2.082-.365-3.194-1.13-1.112-1.789-2.738-1.789-2.738s-.246" +
            "-.945-.806-.858-.97 1.499.202 2.362c1.173.864-.233 1.45-.685.64-.45-.812-1.683-2.896-2.322-3.295s-1." +
            "089-.175-.938.647 2.822 2.813 2.562 3.244-1.176-.506-1.176-.506-2.866-2.567-3.49-1.898.473 1.23 2.03" +
            "7 2.16c1.564.932 1.686 1.178 1.464 1.53s-3.675-2.511-4-1.297c-.323 1.214 3.524 1.567 3.287 2.405-.23" +
            "8.839-2.71-1.587-3.216-.642-.506.946 3.49 2.056 3.522 2.064 1.29.33 4.568 1.028 5.713-.624m5.349 0c-" +
            ".824-1.19-.766-2.082.365-3.194 1.13-1.112 1.789-2.738 1.789-2.738s.246-.945.806-.858.97 1.499-.202 2" +
            ".362c-1.173.864.233 1.45.685.64.451-.812 1.683-2.896 2.322-3.295s1.089-.175.938.647-2.822 2.813-2.56" +
            "2 3.244 1.176-.506 1.176-.506 2.866-2.567 3.49-1.898-.473 1.23-2.037 2.16c-1.564.932-1.686 1.178-1.4" +
            "64 1.53s3.675-2.511 4-1.297c.323 1.214-3.524 1.567-3.287 2.405.238.839 2.71-1.587 3.216-.642.506.946" +
            "-3.49 2.056-3.522 2.064-1.29.33-4.568 1.028-5.713-.624\" />";

        /// <summary>Ollama's llama.</summary>
        public const string Ollama =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M16.361 10.26a.894.894 0 0 0-.558.47l-.072.148.001.207c0 " +
            ".193.004.217.059.353.076.193.152.312.291.448.24.238.51.3.872.205a.86.86 0 0 0 .517-.436.752.752 0 0 " +
            "0 .08-.498c-.064-.453-.33-.782-.724-.897a1.06 1.06 0 0 0-.466 0zm-9.203.005c-.305.096-.533.32-.65.63" +
            "9a1.187 1.187 0 0 0-.06.52c.057.309.31.59.598.667.362.095.632.033.872-.205.14-.136.215-.255.291-.448" +
            ".055-.136.059-.16.059-.353l.001-.207-.072-.148a.894.894 0 0 0-.565-.472 1.02 1.02 0 0 0-.474.007Zm4." +
            "184 2c-.131.071-.223.25-.195.383.031.143.157.288.353.407.105.063.112.072.117.136.004.038-.01.146-.02" +
            "9.243-.02.094-.036.194-.036.222.002.074.07.195.143.253.064.052.076.054.255.059.164.005.198.001.264-." +
            "03.169-.082.212-.234.15-.525-.052-.243-.042-.28.087-.355.137-.08.281-.219.324-.314a.365.365 0 0 0-.1" +
            "75-.48.394.394 0 0 0-.181-.033c-.126 0-.207.03-.355.124l-.085.053-.053-.032c-.219-.13-.259-.145-.391" +
            "-.143a.396.396 0 0 0-.193.032zm.39-2.195c-.373.036-.475.05-.654.086-.291.06-.68.195-.951.328-.94.46-" +
            "1.589 1.226-1.787 2.114-.04.176-.045.234-.045.53 0 .294.005.357.043.524.264 1.16 1.332 2.017 2.714 2" +
            ".173.3.033 1.596.033 1.896 0 1.11-.125 2.064-.727 2.493-1.571.114-.226.169-.372.22-.602.039-.167.044" +
            "-.23.044-.523 0-.297-.005-.355-.045-.531-.288-1.29-1.539-2.304-3.072-2.497a6.873 6.873 0 0 0-.855-.0" +
            "31zm.645.937a3.283 3.283 0 0 1 1.44.514c.223.148.537.458.671.662.166.251.26.508.303.82.02.143.01.251" +
            "-.043.482-.08.345-.332.705-.672.957a3.115 3.115 0 0 1-.689.348c-.382.122-.632.144-1.525.138-.582-.00" +
            "6-.686-.01-.853-.042-.57-.107-1.022-.334-1.35-.68-.264-.28-.385-.535-.45-.946-.03-.192.025-.509.137-" +
            ".776.136-.326.488-.73.836-.963.403-.269.934-.46 1.422-.512.187-.02.586-.02.773-.002zm-5.503-11a1.653" +
            " 1.653 0 0 0-.683.298C5.617.74 5.173 1.666 4.985 2.819c-.07.436-.119 1.04-.119 1.503 0 .544.064 1.24" +
            ".155 1.721.02.107.031.202.023.208a8.12 8.12 0 0 1-.187.152 5.324 5.324 0 0 0-.949 1.02 5.49 5.49 0 0" +
            " 0-.94 2.339 6.625 6.625 0 0 0-.023 1.357c.091.78.325 1.438.727 2.04l.13.195-.037.064c-.269.452-.498" +
            " 1.105-.605 1.732-.084.496-.095.629-.095 1.294 0 .67.009.803.088 1.266.095.555.288 1.143.503 1.534.0" +
            "71.128.243.393.264.407.007.003-.014.067-.046.141a7.405 7.405 0 0 0-.548 1.873c-.062.417-.071.552-.07" +
            "1.991 0 .56.031.832.148 1.279L3.42 24h1.478l-.05-.091c-.297-.552-.325-1.575-.068-2.597.117-.472.25-." +
            "819.498-1.296l.148-.29v-.177c0-.165-.003-.184-.057-.293a.915.915 0 0 0-.194-.25 1.74 1.74 0 0 1-.385" +
            "-.543c-.424-.92-.506-2.286-.208-3.451.124-.486.329-.918.544-1.154a.787.787 0 0 0 .223-.531c0-.195-.0" +
            "7-.355-.224-.522a3.136 3.136 0 0 1-.817-1.729c-.14-.96.114-2.005.69-2.834.563-.814 1.353-1.336 2.237" +
            "-1.475.199-.033.57-.028.776.01.226.04.367.028.512-.041.179-.085.268-.19.374-.431.093-.215.165-.333.3" +
            "6-.576.234-.29.46-.489.822-.729.413-.27.884-.467 1.352-.561.17-.035.25-.04.569-.04.319 0 .398.005.56" +
            "9.04a4.07 4.07 0 0 1 1.914.997c.117.109.398.457.488.602.034.057.095.177.132.267.105.241.195.346.374." +
            "43.14.068.286.082.503.045.343-.058.607-.053.943.016 1.144.23 2.14 1.173 2.581 2.437.385 1.108.276 2." +
            "267-.296 3.153-.097.15-.193.27-.333.419-.301.322-.301.722-.001 1.053.493.539.801 1.866.708 3.036-.06" +
            "2.772-.26 1.463-.533 1.854a2.096 2.096 0 0 1-.224.258.916.916 0 0 0-.194.25c-.054.109-.057.128-.057." +
            "293v.178l.148.29c.248.476.38.823.498 1.295.253 1.008.231 2.01-.059 2.581a.845.845 0 0 0-.044.098c0 ." +
            "006.329.009.732.009h.73l.02-.074.036-.134c.019-.076.057-.3.088-.516.029-.217.029-1.016 0-1.258-.11-." +
            "875-.295-1.57-.597-2.226-.032-.074-.053-.138-.046-.141.008-.005.057-.074.108-.152.376-.569.607-1.284" +
            ".724-2.228.031-.26.031-1.378 0-1.628-.083-.645-.182-1.082-.348-1.525a6.083 6.083 0 0 0-.329-.7l-.038" +
            "-.064.131-.194c.402-.604.636-1.262.727-2.04a6.625 6.625 0 0 0-.024-1.358 5.512 5.512 0 0 0-.939-2.33" +
            "9 5.325 5.325 0 0 0-.95-1.02 8.097 8.097 0 0 1-.186-.152.692.692 0 0 1 .023-.208c.208-1.087.201-2.44" +
            "3-.017-3.503-.19-.924-.535-1.658-.98-2.082-.354-.338-.716-.482-1.15-.455-.996.059-1.8 1.205-2.116 3." +
            "01a6.805 6.805 0 0 0-.097.726c0 .036-.007.066-.015.066a.96.96 0 0 1-.149-.078A4.857 4.857 0 0 0 12 3" +
            ".03c-.832 0-1.687.243-2.456.698a.958.958 0 0 1-.148.078c-.008 0-.015-.03-.015-.066a6.71 6.71 0 0 0-." +
            "097-.725C8.997 1.392 8.337.319 7.46.048a2.096 2.096 0 0 0-.585-.041Zm.293 1.402c.248.197.523.759.682" +
            " 1.388.03.113.06.244.069.292.007.047.026.152.041.233.067.365.098.76.102 1.24l.002.475-.12.175-.118.1" +
            "78h-.278c-.324 0-.646.041-.954.124l-.238.06c-.033.007-.038-.003-.057-.144a8.438 8.438 0 0 1 .016-2.3" +
            "23c.124-.788.413-1.501.696-1.711.067-.05.079-.049.157.013zm9.825-.012c.17.126.358.46.498.888.28.854." +
            "36 2.028.212 3.145-.019.14-.024.151-.057.144l-.238-.06a3.693 3.693 0 0 0-.954-.124h-.278l-.119-.178-" +
            ".119-.175.002-.474c.004-.669.066-1.19.214-1.772.157-.623.434-1.185.68-1.382.078-.062.09-.063.159-.01" +
            "2z\" />";

        /// <summary>Qwen's mark.</summary>
        public const string Qwen =
            "<path fill=\"currentColor\" stroke=\"none\" d=\"M23.919 14.545 20.817 9.17l1.47-2.544a.56.56 0 0 0 0-.566" +
            "l-1.633-2.83a.57.57 0 0 0-.49-.283h-6.207L12.487.402a.57.57 0 0 0-.49-.284H8.732a.56.56 0 0 0-.49.28" +
            "4L5.139 5.775h-2.94a.56.56 0 0 0-.49.284L.077 8.887a.56.56 0 0 0 0 .567L3.18 14.83l-1.47 2.545a.56.5" +
            "6 0 0 0 0 .566l1.634 2.83a.57.57 0 0 0 .49.283h6.205l1.47 2.545a.57.57 0 0 0 .49.284h3.266a.57.57 0 " +
            "0 0 .49-.284l3.104-5.375h2.94a.57.57 0 0 0 .49-.283l1.634-2.828a.55.55 0 0 0-.004-.568M8.733.686l1.6" +
            "34 2.828-1.634 2.828H21.8L20.164 9.17H7.425L5.63 6.06Zm1.306 19.801-6.205-.002 1.634-2.83h3.265L2.20" +
            "1 6.344h3.267q3.182 5.517 6.367 11.032zm10.124-5.66L18.53 12l-6.532 11.315-1.634-2.83c2.129-3.673 4." +
            "25-7.351 6.373-11.028h3.592l3.102 5.374z\" />";
    }

    /// <summary>
    /// Other drawings of the icons above: the same idea in another style, such as an arrow in a
    /// circle, a bell ringing, or a solid Filled twin for an "on" state. Each name starts with the
    /// icon it belongs to - <c>VetoIcons.Alt.ArrowRightCircle</c> is a version of <see cref="ArrowRight"/>.
    /// </summary>
    /// <remarks>
    /// Filled icons draw with fill, not stroke, so Variant, StrokeWidth and Duotone leave them as they are.
    /// </remarks>
    public static class Alt
    {
        /// <summary>Bell with Zz - do not disturb, notifications asleep.</summary>
        public const string BellSnooze =
            "<g transform=\"translate(-2 1) scale(.92)\"><path d=\"M18 16V11a6 6 0 1 0-12 0v5l-2 3h16Z\" /><path d=\"M" +
            "10 21h4\" /></g><path d=\"M16 2.5h4l-4 4.5h4\" />";

        /// <summary>Arrow pointing right, in a circle.</summary>
        public const string ArrowRightCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M8 12h8\" /><path d=\"m12 8 4 4-4 4\" />";

        /// <summary>Arrow pointing right, in a square.</summary>
        public const string ArrowRightSquare =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"M8 12h8\" /><path d=\"m12 8 4 4-4 4\" />";

        /// <summary>Arrow pointing right, with a double line.</summary>
        public const string ArrowRightDouble =
            "<path d=\"M3 9.5h12M3 14.5h12\" /><path d=\"m14 6 6 6-6 6\" />";

        /// <summary>Arrow pointing right, with a long tail.</summary>
        public const string ArrowRightLong =
            "<path d=\"M2 12h19\" /><path d=\"m17 8 4 4-4 4\" />";

        /// <summary>Arrow pointing right, with a solid head.</summary>
        public const string ArrowRightTriangle =
            "<path d=\"M3 12h11\" /><path d=\"M14 7l6 5-6 5Z\" />";

        /// <summary>Arrow pointing left, in a circle.</summary>
        public const string ArrowLeftCircle =
            "<g transform=\"rotate(180 12 12)\"><circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M8 12h8\" /><path d=\"m12 8" +
            " 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing left, in a square.</summary>
        public const string ArrowLeftSquare =
            "<g transform=\"rotate(180 12 12)\"><rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"M8 12" +
            "h8\" /><path d=\"m12 8 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing left, with a double line.</summary>
        public const string ArrowLeftDouble =
            "<g transform=\"rotate(180 12 12)\"><path d=\"M3 9.5h12M3 14.5h12\" /><path d=\"m14 6 6 6-6 6\" /></g>";

        /// <summary>Arrow pointing left, with a long tail.</summary>
        public const string ArrowLeftLong =
            "<g transform=\"rotate(180 12 12)\"><path d=\"M2 12h19\" /><path d=\"m17 8 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing left, with a solid head.</summary>
        public const string ArrowLeftTriangle =
            "<g transform=\"rotate(180 12 12)\"><path d=\"M3 12h11\" /><path d=\"M14 7l6 5-6 5Z\" /></g>";

        /// <summary>Arrow pointing up, in a circle.</summary>
        public const string ArrowUpCircle =
            "<g transform=\"rotate(-90 12 12)\"><circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M8 12h8\" /><path d=\"m12 8" +
            " 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing up, in a square.</summary>
        public const string ArrowUpSquare =
            "<g transform=\"rotate(-90 12 12)\"><rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"M8 12" +
            "h8\" /><path d=\"m12 8 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing up, with a double line.</summary>
        public const string ArrowUpDouble =
            "<g transform=\"rotate(-90 12 12)\"><path d=\"M3 9.5h12M3 14.5h12\" /><path d=\"m14 6 6 6-6 6\" /></g>";

        /// <summary>Arrow pointing up, with a long tail.</summary>
        public const string ArrowUpLong =
            "<g transform=\"rotate(-90 12 12)\"><path d=\"M2 12h19\" /><path d=\"m17 8 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing up, with a solid head.</summary>
        public const string ArrowUpTriangle =
            "<g transform=\"rotate(-90 12 12)\"><path d=\"M3 12h11\" /><path d=\"M14 7l6 5-6 5Z\" /></g>";

        /// <summary>Arrow pointing down, in a circle.</summary>
        public const string ArrowDownCircle =
            "<g transform=\"rotate(90 12 12)\"><circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M8 12h8\" /><path d=\"m12 8 " +
            "4 4-4 4\" /></g>";

        /// <summary>Arrow pointing down, in a square.</summary>
        public const string ArrowDownSquare =
            "<g transform=\"rotate(90 12 12)\"><rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"M8 12h" +
            "8\" /><path d=\"m12 8 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing down, with a double line.</summary>
        public const string ArrowDownDouble =
            "<g transform=\"rotate(90 12 12)\"><path d=\"M3 9.5h12M3 14.5h12\" /><path d=\"m14 6 6 6-6 6\" /></g>";

        /// <summary>Arrow pointing down, with a long tail.</summary>
        public const string ArrowDownLong =
            "<g transform=\"rotate(90 12 12)\"><path d=\"M2 12h19\" /><path d=\"m17 8 4 4-4 4\" /></g>";

        /// <summary>Arrow pointing down, with a solid head.</summary>
        public const string ArrowDownTriangle =
            "<g transform=\"rotate(90 12 12)\"><path d=\"M3 12h11\" /><path d=\"M14 7l6 5-6 5Z\" /></g>";

        /// <summary>Chevron pointing right, in a circle.</summary>
        public const string ChevronRightCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"m10.5 8 4 4-4 4\" />";

        /// <summary>Chevron pointing right, in a square.</summary>
        public const string ChevronRightSquare =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"m10.5 8 4 4-4 4\" />";

        /// <summary>House with a chimney.</summary>
        public const string HomeChimney =
            "<path d=\"M3 10.5 12 3l9 7.5\" /><path d=\"M5 9.5V21h14V9.5\" /><path d=\"M16 5.5V3h2.5v4.5\" />";

        /// <summary>House with a door.</summary>
        public const string HomeDoor =
            "<path d=\"M3 10.5 12 3l9 7.5\" /><path d=\"M5 9.5V21h14V9.5\" /><path d=\"M10 21v-6h4v6\" />";

        /// <summary>Person in a circle - an avatar.</summary>
        public const string UserCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><circle cx=\"12\" cy=\"10\" r=\"3\" /><path d=\"M6.5 18.5a6.5 6.5 0 0 1 " +
            "11 0\" />";

        /// <summary>Person in a square - a profile card.</summary>
        public const string UserSquare =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><circle cx=\"12\" cy=\"10\" r=\"3\" /><path d=\"M6" +
            ".5 18.5a6.5 6.5 0 0 1 11 0\" />";

        /// <summary>Bell ringing - a new notification.</summary>
        public const string BellRing =
            "<path d=\"M18 16V11a6 6 0 1 0-12 0v5l-2 3h16Z\" /><path d=\"M10 21h4\" /><path d=\"M2.5 8a9 9 0 0 1 2.5-4.5M21" +
            ".5 8A9 9 0 0 0 19 3.5\" />";

        /// <summary>Bell struck through - muted.</summary>
        public const string BellOff =
            "<path d=\"M18 16V11a6 6 0 1 0-12 0v5l-2 3h16Z\" /><path d=\"M10 21h4\" /><path d=\"m3 3 18 18\" />";

        /// <summary>Heart with a pulse line - health.</summary>
        public const string HeartPulse =
            "<path d=\"M12 20s-7.5-4.4-7.5-9.4A4.1 4.1 0 0 1 12 7.6a4.1 4.1 0 0 1 7.5 3C19.5 15.6 12 20 12 20Z\" /><path d=" +
            "\"M3.5 12h4l1.5-3 3 6 1.5-3h7\" />";

        /// <summary>Broken heart.</summary>
        public const string HeartCrack =
            "<path d=\"M12 20s-7.5-4.4-7.5-9.4A4.1 4.1 0 0 1 12 7.6a4.1 4.1 0 0 1 7.5 3C19.5 15.6 12 20 12 20Z\" /><path d=" +
            "\"m12 7.6-1.5 4 3 2-1.5 3.5\" />";

        /// <summary>Half a star - for ratings.</summary>
        public const string StarHalf =
            "<path d=\"m12 3 2.7 5.6 6.1.9-4.4 4.3 1 6.1-5.4-2.9-5.4 2.9 1-6.1L3.2 9.5l6.1-.9Z\" /><path fill=\"currentColo" +
            "r\" stroke=\"none\" d=\"M12 3v14.1l-5.4 2.9 1-6.1L3.2 9.5l6.1-.9Z\" />";

        /// <summary>Magnifier with a tick - found.</summary>
        public const string SearchCheck =
            "<circle cx=\"11\" cy=\"11\" r=\"7\" /><path d=\"m20 20-3.5-3.5\" /><path d=\"m8 11 2 2 4-4\" />";

        /// <summary>Magnifier with a cross - nothing found.</summary>
        public const string SearchX =
            "<circle cx=\"11\" cy=\"11\" r=\"7\" /><path d=\"m20 20-3.5-3.5\" /><path d=\"m9 9 4 4M13 9l-4 4\" />";

        /// <summary>Open envelope - read.</summary>
        public const string MailOpen =
            "<path d=\"M3 10l9-6 9 6v9a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2Z\" /><path d=\"m3 10 9 6 9-6\" />";

        /// <summary>A cog with teeth.</summary>
        public const string SettingsGear =
            "<path d=\"M18.76 10.19L21.38 10.51L21.38 13.49L18.76 13.81L18.06 15.50L19.69 17.58L17.58 19.69L15.50 18.06L13." +
            "81 18.76L13.49 21.38L10.51 21.38L10.19 18.76L8.50 18.06L6.42 19.69L4.31 17.58L5.94 15.50L5.24 13.81L2.62 13.49" +
            "L2.62 10.51L5.24 10.19L5.94 8.50L4.31 6.42L6.42 4.31L8.50 5.94L10.19 5.24L10.51 2.62L13.49 2.62L13.81 5.24L15." +
            "50 5.94L17.58 4.31L19.69 6.42L18.06 8.50Z\" /><circle cx=\"12\" cy=\"12\" r=\"3\" />";

        /// <summary>Sliders - adjust, filter.</summary>
        public const string SettingsSliders =
            "<path d=\"M4 6h9M17 6h3M4 12h3M11 12h9M4 18h11M19 18h1\" /><circle cx=\"15\" cy=\"6\" r=\"2\" /><circle cx=\"9" +
            "\" cy=\"12\" r=\"2\" /><circle cx=\"17\" cy=\"18\" r=\"2\" />";

        /// <summary>Tick in a circle.</summary>
        public const string CheckCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"m8 12 3 3 5-6\" />";

        /// <summary>Tick in a square - a checked box.</summary>
        public const string CheckSquare =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"m8 12 3 3 5-6\" />";

        /// <summary>Two ticks - delivered, read.</summary>
        public const string CheckDouble =
            "<path d=\"m2 12 5 5L18 6\" /><path d=\"m12 16 1 1L22 7\" />";

        /// <summary>Cross in a circle.</summary>
        public const string CloseCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"m15 9-6 6M9 9l6 6\" />";

        /// <summary>Cross in a square.</summary>
        public const string CloseSquare =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"m15 9-6 6M9 9l6 6\" />";

        /// <summary>Plus in a circle.</summary>
        public const string PlusCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M12 8v8M8 12h8\" />";

        /// <summary>Plus in a square.</summary>
        public const string PlusSquare =
            "<rect x=\"3\" y=\"3\" width=\"18\" height=\"18\" rx=\"2\" /><path d=\"M12 8v8M8 12h8\" />";

        /// <summary>Bin with ribs.</summary>
        public const string TrashLines =
            "<path d=\"M4 7h16M9 7V4h6v3M6 7l1 14h10l1-14\" /><path d=\"M10 11v6M14 11v6\" />";

        /// <summary>Bin with a cross - delete for good.</summary>
        public const string TrashX =
            "<path d=\"M4 7h16M9 7V4h6v3M6 7l1 14h10l1-14\" /><path d=\"m10 11 4 5M14 11l-4 5\" />";

        /// <summary>Calendar with a tick - booked.</summary>
        public const string CalendarCheck =
            "<rect x=\"3\" y=\"5\" width=\"18\" height=\"16\" rx=\"2\" /><path d=\"M3 10h18M8 3v4M16 3v4\" /><path d=\"m9 1" +
            "5 2 2 4-4\" />";

        /// <summary>Calendar with days marked.</summary>
        public const string CalendarDays =
            "<rect x=\"3\" y=\"5\" width=\"18\" height=\"16\" rx=\"2\" /><path d=\"M3 10h18M8 3v4M16 3v4\" /><path d=\"M8 1" +
            "4h.01M12 14h.01M16 14h.01M8 17.5h.01M12 17.5h.01\" />";

        /// <summary>Padlock with a round keyhole.</summary>
        public const string LockKeyhole =
            "<rect x=\"4\" y=\"10\" width=\"16\" height=\"11\" rx=\"2\" /><path d=\"M8 10V7a4 4 0 0 1 8 0v3\" /><circle cx=" +
            "\"12\" cy=\"15\" r=\"1.5\" /><path d=\"M12 16.5V18\" />";

        /// <summary>Download arrow in a circle.</summary>
        public const string DownloadCircle =
            "<circle cx=\"12\" cy=\"12\" r=\"9\" /><path d=\"M12 7v9\" /><path d=\"m8 12 4 4 4-4\" />";

        /// <summary>Download from the cloud.</summary>
        public const string DownloadCloud =
            "<path d=\"M7 17a4 4 0 0 1 .5-8 5.5 5.5 0 0 1 10.4 1.6A3.5 3.5 0 0 1 17.5 17\" /><path d=\"M12 12v9\" /><path d" +
            "=\"m9 18 3 3 3-3\" />";

        /// <summary>Home, filled. The solid twin of <see cref="Home"/>.</summary>
        public const string HomeFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M21.59 12 21.96 11.89 22.12 11.78 22." +
            "38 11.48 22.49 11.11 22.46 10.72 22.39 10.54 22.14 10.24 19.46 7.97 19.5 7.7 19.5 3.5 19.42 3.12 19." +
            "21 2.79 18.88 2.58 18.5 2.5 16 2.5 15.62 2.58 15.29 2.79 15.08 3.12 15 3.5 15 4.22 12.64 2.24 12.48 " +
            "2.12 12.1 2 11.7 2.04 11.36 2.24 1.86 10.24 1.61 10.54 1.5 10.91 1.51 11.11 1.62 11.48 1.88 11.78 2." +
            "22 11.96 2.61 11.99 2.8 11.95 3.14 11.76 3.5 11.47 3.5 20 3.53 20.36 3.75 20.97 3.93 21.24 4.21 21.5" +
            "2 4.77 21.86 5.4 22 10 22 9.62 21.92 9.29 21.71 9.08 21.38 9 21 9.01 15.84 9.17 15.2 9.52 14.65 9.17" +
            " 14.88 8.75 14.99 6.84 15 6.51 14.94 6.25 14.84 5.83 14.5 5.62 14.17 5.51 13.75 5.51 11.78 5.56 11.4" +
            "8 5.72 11.15 5.93 10.89 6.17 10.7 6.48 10.56 6.78 10.51 8.72 10.51 9.19 10.63 9.63 10.95 9.91 11.39 " +
            "10 11.9 9.98 13.82 9.87 14.19 9.65 14.52 9.92 14.32 10.27 14.14 10.64 14.03 11 14 13.29 14.02 13.85 " +
            "14.19 14.35 14.52 14.12 14.17 14.01 13.75 14 11.87 14.13 11.31 14.45 10.87 14.81 10.63 15.18 10.52 1" +
            "7.16 10.5 17.49 10.56 17.77 10.67 18.05 10.87 18.25 11.1 18.41 11.42 18.49 11.75 18.5 13.66 18.37 14" +
            ".19 18.07 14.61 17.61 14.91 17.1 15 15.18 14.98 14.81 14.87 14.48 14.65 14.83 15.2 14.99 15.84 15 21" +
            " 14.92 21.38 14.71 21.71 14.38 21.92 14 22 18.79 21.98 19.17 21.88 19.53 21.72 19.84 21.48 20.11 21." +
            "19 20.38 20.67 20.5 20.1 20.5 11.47 21.02 11.88 21.39 11.99ZM12 4.31 18.17 9.5 5.83 9.5ZM17.5 4.5 17" +
            ".5 6.32 16.93 5.85 17 5.5 17 4.5ZM13.62 21.92 13.29 21.71 13.08 21.38 13.02 21.2 13 16 11 16 10.98 2" +
            "1.2 10.92 21.38 10.71 21.71 10.38 21.92 10 22 14 22ZM8 13 8 12.5 7.5 12.5 7.5 13ZM16 13 16.5 13 16.5" +
            " 12.5 16 12.5Z\" />";

        /// <summary>Heart, filled. The solid twin of <see cref="Heart"/>.</summary>
        public const string HeartFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M11.66 3.85 11.14 3.4 10.67 3.07 10.0" +
            "6 2.74 9.31 2.44 8.64 2.27 7.96 2.17 7.38 2.16 6.7 2.21 5.91 2.37 5.25 2.59 4.63 2.88 4.13 3.18 3.5 " +
            "3.68 3.01 4.16 2.58 4.71 2.27 5.19 1.92 5.92 1.7 6.57 1.58 7.13 1.5 7.82 1.5 8.51 1.55 9.37 1.7 10.2" +
            "7 1.95 11.15 2.27 12.01 2.67 12.83 3.12 13.62 4.19 15.14 4.77 15.83 5.97 17.1 7.18 18.21 8.37 19.2 9" +
            ".94 20.36 11.29 21.24 11.69 21.45 12.11 21.49 12.51 21.36 13.63 20.65 15.06 19.64 16.22 18.72 18.06 " +
            "17.07 19.23 15.83 19.84 15.1 20.85 13.67 21.3 12.89 21.7 12.08 22.02 11.24 22.28 10.37 22.44 9.48 22" +
            ".51 7.94 22.42 7.13 22.27 6.46 22.03 5.81 21.78 5.29 21.35 4.61 20.91 4.08 20.42 3.6 19.96 3.25 19.3" +
            "7 2.88 18.64 2.55 17.98 2.34 17.3 2.21 16.62 2.16 16.04 2.17 15.36 2.27 14.58 2.48 14.04 2.69 13.43 " +
            "3.01 12.77 3.47 12 4.21ZM7.12 8.14 6.81 8.89 6.53 9.15 6.35 9.24 5.96 9.3 5.58 9.21 5.41 9.11 5.15 8" +
            ".83 5.01 8.46 5.03 8.07 5.23 7.44 5.47 7 5.77 6.6 6.12 6.25 6.53 5.96 6.97 5.73 7.56 5.55 7.92 5.5 8" +
            ".3 5.58 8.62 5.81 8.83 6.13 8.9 6.52 8.82 6.9 8.59 7.22 8.44 7.34 7.74 7.58 7.41 7.79Z\" />";

        /// <summary>Star, filled. The solid twin of <see cref="Star"/>.</summary>
        public const string StarFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M8.63 7.69 3.05 8.51 2.86 8.56 2.52 8.77 2.28 9.1 2.22 9.29 2.22 9.69 2.28 9.88 2.5 10.22 6.53 14.15 5.61 19.7" +
            "4 5.63 20.14 5.8 20.5 5.94 20.65 6.29 20.85 6.69 20.9 6.89 20.86 12 18.14 16.93 20.78 17.31 20.9 17.51 20.89 1" +
            "7.71 20.85 18.06 20.65 18.2 20.5 18.37 20.14 18.39 19.74 17.47 14.15 21.63 10.06 21.78 9.69 21.8 9.49 21.78 9." +
            "29 21.62 8.92 21.32 8.65 20.95 8.51 15.37 7.69 12.9 2.57 12.79 2.39 12.49 2.13 12.1 2.01 11.7 2.05 11.51 2.13 " +
            "11.35 2.24 11.1 2.57Z" +
            "\" />";

        /// <summary>Bell, filled. The solid twin of <see cref="Bell"/>.</summary>
        public const string BellFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M12.92 2.12 12.71 1.79 12.38 1.58 12 " +
            "1.5 11.62 1.58 11.44 1.67 11.29 1.79 11.08 2.12 11 2.5 11 3.07 10.13 3.26 9.38 3.51 8.44 3.97 7.79 4" +
            ".41 7.1 5.01 6.41 5.79 5.91 6.56 5.56 7.26 5.22 8.25 5.05 9.15 4.97 11.02 4.85 12.34 4.65 13.44 4.38" +
            " 14.35 4.17 14.86 3.83 15.5 3.46 16.04 3.07 16.5 2.5 16.5 2.12 16.58 1.94 16.67 1.67 16.94 1.52 17.3" +
            " 1.52 17.7 1.67 18.06 1.94 18.33 2.3 18.48 2.5 18.5 21.5 18.5 21.88 18.42 22.06 18.33 22.33 18.06 22" +
            ".48 17.7 22.5 17.5 22.48 17.3 22.33 16.94 22.06 16.67 21.88 16.58 21.5 16.5 20.93 16.5 20.54 16.04 2" +
            "0.17 15.5 19.83 14.86 19.62 14.35 19.35 13.44 19.15 12.34 19.03 11.02 18.95 9.15 18.78 8.25 18.44 7." +
            "26 18.03 6.44 17.51 5.69 16.99 5.1 16.21 4.41 15.44 3.91 14.74 3.56 13.87 3.26 13 3.07 13 2.5ZM8.27 " +
            "6.81 8.59 6.59 8.78 6.52 8.97 6.5 9.36 6.57 9.53 6.65 9.82 6.92 9.98 7.28 10 7.47 9.93 7.86 9.85 8.0" +
            "3 9.41 8.58 9.15 9.1 9.03 9.58 8.98 10.2 8.83 10.56 8.71 10.71 8.38 10.92 8 11 7.8 10.98 7.44 10.83 " +
            "7.17 10.55 7.02 10.19 7.01 9.7 7.11 8.97 7.37 8.16 7.74 7.48ZM9.26 21.23 9.55 21.64 9.99 22.07 10.31" +
            " 22.3 10.77 22.54 11.15 22.67 11.65 22.76 12.05 22.78 12.56 22.73 12.95 22.64 13.51 22.41 13.94 22.1" +
            "3 14.24 21.87 14.63 21.4 14.89 20.96 14.96 20.78 14.99 20.39 14.88 20.02 14.62 19.72 14.28 19.54 13." +
            "89 19.51 13.7 19.55 13.36 19.74 13.22 19.88 12.91 20.37 12.65 20.59 12.23 20.76 11.77 20.76 11.45 20" +
            ".65 11.17 20.45 10.78 19.88 10.48 19.62 10.11 19.51 9.92 19.5 9.72 19.54 9.38 19.72 9.24 19.86 9.05 " +
            "20.2 9.01 20.39 9.04 20.78Z\" />";

        /// <summary>User, filled. The solid twin of <see cref="User"/>.</summary>
        public const string UserFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M17.5 7.47 17.39 6.4 17.07 5.37 16.55" +
            " 4.42 15.87 3.59 15.03 2.91 14.07 2.41 13.04 2.1 11.97 2 10.9 2.11 9.87 2.43 8.92 2.95 8.09 3.63 7.4" +
            "1 4.47 6.91 5.43 6.6 6.46 6.5 7.53 6.61 8.6 6.93 9.63 7.45 10.58 8.13 11.41 8.97 12.09 9.93 12.59 10" +
            ".96 12.9 12.03 13 13.1 12.89 14.13 12.57 15.08 12.05 15.91 11.37 16.59 10.53 17.09 9.57 17.4 8.54ZM1" +
            "9.52 21.7 19.67 22.06 19.94 22.33 20.3 22.48 20.5 22.5 20.7 22.48 21.06 22.33 21.33 22.06 21.48 21.7" +
            " 21.49 20.07 21.37 19.17 21.14 18.28 20.76 17.37 20.3 16.58 19.74 15.86 19.14 15.26 18.42 14.7 17.63" +
            " 14.24 16.78 13.88 16.28 13.73 15.38 13.56 14.53 13.5 14.91 13.59 15.08 13.69 15.35 13.97 15.44 14.1" +
            "5 15.5 14.53 15.41 14.91 12.81 18.58 12.54 18.84 12.37 18.93 12.19 18.98 11.81 18.98 11.46 18.84 11." +
            "31 18.72 8.69 15.08 8.53 14.73 8.5 14.53 8.56 14.15 8.65 13.97 8.92 13.69 9.09 13.59 9.47 13.5 9.01 " +
            "13.52 7.72 13.73 6.79 14.05 5.64 14.66 5.21 14.97 4.57 15.53 3.93 16.26 3.24 17.37 3.02 17.85 2.75 1" +
            "8.66 2.56 19.62 2.5 20.47 2.52 21.7 2.58 21.88 2.79 22.21 2.94 22.33 3.3 22.48 3.7 22.48 4.06 22.33 " +
            "4.21 22.21 4.42 21.88 4.5 21.5 19.5 21.5ZM14.53 13.5 9.5 13.5 9.47 13.5 9.85 13.56 10.18 13.77 12 16" +
            ".28 13.82 13.77 14.15 13.56Z\" />";

        /// <summary>Users, filled. The solid twin of <see cref="Users"/>.</summary>
        public const string UsersFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M13.99 7.64 13.82 6.67 13.47 5.76 12." +
            "95 4.93 12.27 4.22 11.47 3.65 10.58 3.26 9.62 3.04 8.64 3.01 7.67 3.18 6.76 3.53 5.93 4.05 5.22 4.73" +
            " 4.65 5.53 4.26 6.42 4.04 7.38 4.01 8.36 4.18 9.33 4.53 10.24 5.05 11.07 5.73 11.78 6.53 12.35 7.42 " +
            "12.74 8.38 12.96 9.36 12.99 10.33 12.82 11.24 12.47 12.07 11.95 12.78 11.27 13.35 10.47 13.74 9.58 1" +
            "3.96 8.62ZM15.08 21.38 15.29 21.71 15.62 21.92 15.8 21.98 16.2 21.98 16.56 21.83 16.83 21.56 16.92 2" +
            "1.38 17 21 16.95 19.18 16.79 18.35 16.49 17.48 16.15 16.78 15.68 16.07 15.36 15.69 14.76 15.09 14.08" +
            " 14.58 13.4 14.19 12.62 13.86 11.8 13.63 11.32 13.55 10.96 13.52 10.53 13.5 7.5 13.5 7.47 13.5 7.11 " +
            "13.51 7.04 13.52 5.85 13.71 4.65 14.16 4.22 14.39 3.52 14.86 2.88 15.43 2.36 16.02 1.89 16.72 1.66 1" +
            "7.15 1.36 17.88 1.13 18.7 1.01 19.61 1.02 21.2 1.08 21.38 1.29 21.71 1.44 21.83 1.8 21.98 2.2 21.98 " +
            "2.56 21.83 2.71 21.71 2.92 21.38 3 21 15 21ZM6.7 15.1 6.53 14.75 6.5 14.55 6.56 14.17 6.76 13.83 7.0" +
            "7 13.6 7.25 13.53 7.64 13.51 7.83 13.56 8.17 13.76 9 14.83 9.83 13.76 9.99 13.64 10.36 13.51 10.75 1" +
            "3.53 11.1 13.7 11.36 13.99 11.49 14.36 11.47 14.75 11.3 15.1 9.8 17.1 9.49 17.37 9.1 17.49 8.7 17.45" +
            " 8.34 17.25ZM16.1 5.88 16.47 6.33 16.85 7.13 16.96 7.71 16.96 8.29 16.75 9.15 16.29 9.91 15.64 10.5 " +
            "14.91 10.9 14.64 11.18 14.56 11.36 14.5 11.75 14.59 12.13 14.7 12.29 14.98 12.56 15.35 12.69 15.55 1" +
            "2.7 15.93 12.61 16.71 12.19 17.18 11.84 17.81 11.22 18.16 10.74 18.58 9.96 18.78 9.41 18.95 8.54 18." +
            "96 7.56 18.87 6.97 18.58 6.04 18.1 5.18 17.47 4.42 16.71 3.81 16.28 3.56 15.74 3.33 15.55 3.3 15.16 " +
            "3.36 14.83 3.56 14.59 3.87 14.5 4.25 14.56 4.64 14.76 4.97 14.91 5.1 15.64 5.5ZM18.75 16.03 19.49 16" +
            ".56 19.96 17.05 20.36 17.6 20.66 18.21 20.87 18.86 20.96 19.31 21 21 21.02 21.2 21.17 21.56 21.44 21" +
            ".83 21.8 21.98 22.2 21.98 22.56 21.83 22.83 21.56 22.98 21.2 23 19.71 22.94 19.06 22.82 18.41 22.62 " +
            "17.73 22.37 17.13 21.91 16.32 21.27 15.5 20.8 15.05 20.28 14.64 19.48 14.15 18.89 13.88 18.7 13.82 1" +
            "8.31 13.82 17.95 13.97 17.67 14.24 17.52 14.6 17.52 14.99 17.67 15.35 17.79 15.5 17.94 15.63Z\" />";

        /// <summary>Bookmark, filled. The solid twin of <see cref="Bookmark"/>.</summary>
        public const string BookmarkFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M5.8 1.51 5.38 1.58 4.92 1.74 4.58 1." +
            "94 4.26 2.21 4 2.5 3.77 2.87 3.59 3.32 3.52 3.71 3.5 21.5 3.52 21.69 3.67 22.06 3.94 22.33 4.12 22.4" +
            "2 4.5 22.5 4.88 22.42 12 17.7 18.95 22.33 19.12 22.42 19.5 22.5 19.88 22.42 20.06 22.33 20.33 22.06 " +
            "20.42 21.88 20.5 21.5 20.5 3.97 20.38 3.23 20.06 2.58 19.67 2.14 19.22 1.82 18.77 1.62 18.2 1.51ZM11" +
            ".2 5.4 11.51 5.13 11.7 5.05 12.1 5.01 12.49 5.13 12.8 5.4 12.9 5.57 13.67 7.18 15.63 7.46 15.98 7.67" +
            " 16.22 8 16.3 8.4 16.22 8.79 16.12 8.97 14.68 10.36 15 12.33 14.9 12.73 14.8 12.9 14.5 13.17 14.31 1" +
            "3.25 14.11 13.29 13.71 13.26 12 12.34 10.48 13.18 10.09 13.3 9.69 13.25 9.5 13.17 9.2 12.9 9.1 12.73" +
            " 9 12.33 9.01 12.13 9.32 10.36 7.88 8.97 7.72 8.6 7.72 8.19 7.89 7.82 8.19 7.54 8.37 7.46 10.33 7.18" +
            "ZM12 8.33 11.67 8.85 11.5 8.96 11.32 9.05 10.92 9.12 11.21 9.42 11.38 9.78 11.4 9.97 11.34 10.42 11." +
            "7 10.25 11.9 10.21 12.3 10.25 12.66 10.42 12.6 9.97 12.62 9.78 12.79 9.42 13.08 9.12 12.68 9.05 12.3" +
            "3 8.85 12.2 8.7Z\" />";

        /// <summary>Folder, filled. The solid twin of <see cref="Folder"/>.</summary>
        public const string FolderFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M1.5 18.13 1.55 18.52 1.7 18.99 1.9 1" +
            "9.36 2.21 19.74 2.5 20 2.87 20.23 3.23 20.38 3.71 20.48 20 20.5 20.46 20.46 20.93 20.32 21.5 20 21.9" +
            "6 19.55 22.3 18.99 22.47 18.36 22.5 10 22.42 10.38 22.21 10.71 21.88 10.92 21.5 11 2.5 11 2.12 10.92" +
            " 1.79 10.71 1.58 10.38 1.5 10ZM10 14.5 9.62 14.42 9.29 14.21 9.08 13.88 9 13.5 9.08 13.12 9.29 12.79" +
            " 9.62 12.58 9.8 12.52 14.2 12.52 14.38 12.58 14.71 12.79 14.92 13.12 14.98 13.3 14.98 13.7 14.83 14." +
            "06 14.56 14.33 14.2 14.48ZM22.5 8.47 22.38 7.73 22.06 7.08 21.55 6.54 21.22 6.32 20.83 6.14 20.46 6." +
            "04 20 6 11.48 6 9.78 3.88 9.51 3.64 9.18 3.52 4 3.5 3.32 3.59 2.64 3.9 2.1 4.38 1.74 4.92 1.53 5.64 " +
            "1.5 10 1.58 9.62 1.79 9.29 2.12 9.08 2.5 9 21.5 9 21.88 9.08 22.21 9.29 22.42 9.62 22.5 10Z\" />";

        /// <summary>Mail, filled. The solid twin of <see cref="Mail"/>.</summary>
        public const string MailFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M3.64 3.52 3.19 3.61 2.7 3.8 2.31 4.0" +
            "2 1.86 4.4 1.49 4.86 1.24 5.32 1.09 5.76 1.01 6.27 1.01 17.73 1.11 18.31 1.32 18.86 1.64 19.35 2.05 " +
            "19.78 2.47 20.08 2.88 20.28 3.38 20.44 3.84 20.5 20 20.5 20.62 20.44 21.3 20.2 21.8 19.9 22.28 19.45" +
            " 22.58 19.03 22.78 18.62 22.94 18.12 23 17.66 23 6.47 22.94 5.88 22.7 5.2 22.4 4.7 21.95 4.22 21.53 " +
            "3.92 21.12 3.72 20.62 3.56 20.16 3.5ZM1.74 6.65 1.55 6.31 1.5 5.93 1.54 5.73 1.71 5.38 2.01 5.13 2.1" +
            "9 5.05 2.57 5 2.95 5.11 11.4 11.68 11.71 11.84 12.06 11.88 12.35 11.82 12.6 11.68 20.88 5.21 21.05 5" +
            ".11 21.43 5 21.81 5.05 21.99 5.13 22.29 5.38 22.39 5.55 22.5 5.93 22.45 6.31 22.26 6.65 15.43 12 21." +
            "89 18.07 22.01 18.22 22.17 18.57 22.19 18.96 22.05 19.33 21.78 19.61 21.43 19.77 21.04 19.79 20.67 1" +
            "9.65 13.84 13.25 13.49 13.48 13.01 13.7 12.5 13.84 12.03 13.88 11.5 13.84 10.99 13.7 10.51 13.48 10." +
            "16 13.25 3.49 19.53 3.15 19.74 2.96 19.79 2.57 19.77 2.22 19.61 1.95 19.33 1.81 18.96 1.83 18.57 1.9" +
            "9 18.22 8.57 12Z\" />";

        /// <summary>Calendar, filled. The solid twin of <see cref="Calendar"/>.</summary>
        public const string CalendarFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M4.58 3.53 3.82 3.74 3.15 4.14 2.6 4." +
            "7 2.24 5.32 2.06 5.88 2 6.34 2 9.5 2.08 9.12 2.29 8.79 2.62 8.58 3 8.5 21 8.5 21.38 8.58 21.71 8.79 " +
            "21.92 9.12 22 9.5 22 6.34 21.83 5.5 21.51 4.86 21.1 4.36 20.64 3.99 20 3.67 19.16 3.5 17 3.5 16.98 6" +
            ".7 16.83 7.06 16.56 7.33 16.38 7.42 16 7.5 15.62 7.42 15.29 7.21 15.17 7.06 15.02 6.7 15 3.5 9 3.5 8" +
            ".98 6.7 8.83 7.06 8.71 7.21 8.38 7.42 8 7.5 7.62 7.42 7.29 7.21 7.08 6.88 7.02 6.7 7 3.5ZM2 19.66 2." +
            "06 20.12 2.22 20.62 2.42 21.03 2.77 21.5 3.15 21.86 3.53 22.11 4.07 22.35 4.58 22.47 19.03 22.5 19.7" +
            "4 22.41 20.36 22.18 21 21.73 21.48 21.19 21.83 20.5 21.98 19.86 22 9.5 21.92 9.88 21.71 10.21 21.38 " +
            "10.42 21 10.5 3 10.5 2.62 10.42 2.29 10.21 2.08 9.88 2 9.5ZM7.51 14 7.12 13.92 6.79 13.71 6.58 13.38" +
            " 6.5 13 6.58 12.62 6.79 12.29 7.12 12.08 7.5 12 7.89 12.08 8.22 12.29 8.43 12.62 8.51 13 8.43 13.38 " +
            "8.22 13.71 7.89 13.92ZM12.01 14 11.62 13.92 11.29 13.71 11.08 13.38 11 13 11.08 12.62 11.29 12.29 11" +
            ".62 12.08 12 12 12.39 12.08 12.72 12.29 12.93 12.62 13.01 13 12.93 13.38 12.72 13.71 12.39 13.92ZM16" +
            ".51 14 16.12 13.92 15.79 13.71 15.58 13.38 15.5 13 15.58 12.62 15.79 12.29 16.12 12.08 16.5 12 16.89" +
            " 12.08 17.22 12.29 17.43 12.62 17.51 13 17.43 13.38 17.22 13.71 16.89 13.92ZM7.71 17.98 7.3 17.98 6." +
            "94 17.83 6.67 17.56 6.52 17.2 6.52 16.8 6.67 16.44 6.94 16.17 7.3 16.02 7.71 16.02 8.07 16.17 8.34 1" +
            "6.44 8.49 16.8 8.49 17.2 8.34 17.56 8.07 17.83ZM12.21 17.98 11.8 17.98 11.44 17.83 11.17 17.56 11.02" +
            " 17.2 11.02 16.8 11.17 16.44 11.44 16.17 11.8 16.02 12.21 16.02 12.57 16.17 12.84 16.44 12.99 16.8 1" +
            "2.99 17.2 12.84 17.56 12.57 17.83ZM15.5 14.5 17.53 14.5 17.86 14.54 18.19 14.67 18.44 14.83 18.81 15" +
            ".28 18.94 15.58 19 15.93 18.98 18.23 18.9 18.54 18.73 18.86 18.51 19.11 18.22 19.31 17.92 19.44 17.5" +
            "7 19.5 15.27 19.48 14.96 19.4 14.64 19.23 14.39 19.01 14.19 18.72 14.06 18.42 14 18.07 14 15.97 14.0" +
            "7 15.55 14.29 15.11 14.61 14.79 15.05 14.57ZM16 17.5 17 17.5 17 16.5 16 16.5Z\" />";

        /// <summary>Shield, filled. The solid twin of <see cref="Shield"/>.</summary>
        public const string ShieldFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M12 1 11.65 1.06 3.65 4.06 3.31 4.28 " +
            "3.18 4.43 3.08 4.61 3 5 3 11.5 3.07 12.81 3.18 13.51 3.46 14.71 3.67 15.36 4.17 16.51 4.76 17.55 5.4" +
            "8 18.56 6.3 19.49 7.25 20.37 8.25 21.13 9.85 22.11 11.05 22.69 11.62 22.92 12 23 12.38 22.92 13.58 2" +
            "2.4 14.71 21.8 15.75 21.13 16.75 20.37 17.25 19.92 18.09 19.07 18.52 18.56 19.21 17.59 19.56 17.01 2" +
            "0.09 15.95 20.35 15.31 20.69 14.15 20.83 13.46 20.98 12.2 21 11.5 21 5 20.92 4.61 20.69 4.28 20.35 4" +
            ".06 12.35 1.06ZM6.64 6.17 11.83 4.21 12.22 4.23 12.58 4.39 12.85 4.67 12.99 5.03 12.97 5.42 12.91 5." +
            "61 12.69 5.93 12.36 6.13 8 7.79 8.01 11.87 8.08 12.58 8.32 13.58 8.71 14.51 9.23 15.37 9.87 16.15 10" +
            ".63 16.86 11.49 17.47 12.62 18.11 12.87 18.41 12.99 18.78 12.96 19.17 12.89 19.35 12.79 19.52 12.49 " +
            "19.77 12.12 19.89 11.92 19.9 11.55 19.79 10.77 19.38 10.04 18.91 9.35 18.39 8.73 17.85 7.84 16.86 7." +
            "12 15.78 6.56 14.6 6.19 13.31 6.01 11.95 6 7.1 6.08 6.71 6.18 6.53 6.47 6.26Z\" />";

        /// <summary>ShieldCheck, filled. The solid twin of <see cref="ShieldCheck"/>.</summary>
        public const string ShieldCheckFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M3.47 5.15 3.31 5.28 3.08 5.61 3 6 3 12.03 3.02 12.7 3.17 13.94 3.48 15.22 3.68 15.8 4.16 16.84 4.82 17.91 5.5" +
            "2 18.77 5.98 19.23 6.41 19.62 7.31 20.29 7.86 20.63 8.88 21.14 9.49 21.38 10.6 21.73 12 22 12.79 21.87 13.94 2" +
            "1.58 14.56 21.36 15.62 20.91 16.64 20.32 17.17 19.95 18.02 19.23 18.48 18.77 19.18 17.91 19.51 17.42 20.08 16." +
            "36 20.54 15.16 20.83 13.94 20.98 12.7 21 12.03 21 6 20.92 5.61 20.69 5.28 20.35 5.06 12.35 2.06 12 2 11.65 2.0" +
            "6ZM8.29 12.71 8.08 12.38 8.02 12.2 8.02 11.8 8.08 11.62 8.29 11.29 8.62 11.08 9 11 9.2 11.02 9.56 11.17 11 12." +
            "59 14.44 9.17 14.8 9.02 15.2 9.02 15.56 9.17 15.71 9.29 15.92 9.62 15.98 9.8 15.98 10.2 15.92 10.38 15.71 10.7" +
            "1 11.71 14.71 11.38 14.92 11 15 10.8 14.98 10.44 14.83Z" +
            "\" />";

        /// <summary>Lock, filled. The solid twin of <see cref="Lock"/>.</summary>
        public const string LockFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M5.08 9.53 4.57 9.65 4.14 9.82 3.7 10" +
            ".1 3.36 10.4 3.02 10.81 2.8 11.2 2.61 11.69 2.52 12.14 2.52 19.86 2.65 20.43 2.92 21.03 3.27 21.5 3." +
            "7 21.9 4.03 22.11 4.5 22.33 5.34 22.5 18.66 22.5 19.31 22.39 19.97 22.11 20.5 21.73 20.9 21.3 21.11 " +
            "20.97 21.33 20.5 21.5 19.66 21.5 12.5 21.39 11.69 21.2 11.2 20.9 10.7 20.6 10.36 20.14 9.99 19.68 9." +
            "74 19.12 9.56 18.66 9.5 18 9.5 18 6.93 17.94 6.15 17.78 5.38 17.57 4.77 17.23 4.06 16.8 3.4 16.19 2." +
            "71 15.6 2.2 14.94 1.77 14.23 1.43 13.62 1.22 12.85 1.06 12.07 1 11.28 1.04 10.38 1.22 9.77 1.43 9.06" +
            " 1.77 8.4 2.2 7.81 2.71 7.2 3.4 6.77 4.06 6.48 4.64 6.22 5.38 6.06 6.15 6 6.93 6 9.5ZM8.04 6.48 8.14" +
            " 5.97 8.31 5.47 8.54 5 8.83 4.57 9.17 4.17 9.57 3.83 10 3.54 10.47 3.31 10.97 3.14 11.48 3.04 12 3 1" +
            "2.52 3.04 13.03 3.14 13.53 3.31 14 3.54 14.43 3.83 14.83 4.17 15.17 4.57 15.46 5 15.69 5.47 15.86 5." +
            "97 15.96 6.48 16 9.5 8 9.5ZM14.5 15.13 14.38 15.77 14.06 16.42 13.62 16.9 13 17.29 13 18.5 12.92 18." +
            "88 12.83 19.06 12.56 19.33 12.2 19.48 11.8 19.48 11.44 19.33 11.17 19.06 11.02 18.7 11 17.29 10.5 17" +
            " 10.1 16.62 9.77 16.13 9.58 15.62 9.5 15.03 9.55 14.48 9.7 14.01 10 13.5 10.26 13.21 10.58 12.94 10." +
            "92 12.74 11.32 12.59 12.03 12.5 12.46 12.54 12.83 12.64 13.22 12.82 13.55 13.04 14.06 13.58 14.26 13" +
            ".92 14.41 14.32 14.48 14.71ZM12.5 14.93 12.43 14.75 12.3 14.6 12.13 14.52 11.93 14.5 11.75 14.57 11." +
            "6 14.7 11.52 14.87 11.5 15.07 11.57 15.25 11.7 15.4 11.87 15.48 12.07 15.5 12.25 15.43 12.4 15.3 12." +
            "48 15.13Z\" />";

        /// <summary>Eye, filled. The solid twin of <see cref="Eye"/>.</summary>
        public const string EyeFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M0.71 12.64 1.36 13.71 1.92 14.52 3.0" +
            "5 15.93 4.52 17.41 5.74 18.39 7.09 19.22 7.82 19.58 8.59 19.9 9.4 20.15 10.25 20.34 11.13 20.46 12.0" +
            "5 20.5 12.87 20.46 13.75 20.34 14.6 20.15 15.41 19.9 16.18 19.58 16.91 19.22 18.3 18.35 18.91 17.89 " +
            "19.98 16.95 21.37 15.45 22.37 14.12 23.04 13.08 23.46 12.28 23.5 11.9 23.39 11.54 22.86 10.62 22.08 " +
            "9.48 21.35 8.53 19.98 7.05 18.91 6.11 18.3 5.65 16.91 4.78 16.18 4.42 15.41 4.1 14.6 3.85 13.75 3.66" +
            " 12.87 3.54 11.95 3.5 11.13 3.54 10.25 3.66 9.4 3.85 8.52 4.13 7.03 4.81 6.34 5.21 5.09 6.11 4.02 7." +
            "05 3.07 8.04 2.26 9.03 1.37 10.27 0.81 11.17 0.54 11.72 0.5 12.1 0.54 12.28ZM16.79 12.28 16.64 13.21" +
            " 16.32 14.09 15.83 14.9 15.19 15.59 14.43 16.14 13.57 16.53 12.66 16.75 11.72 16.79 10.79 16.64 9.91" +
            " 16.32 9.1 15.83 8.41 15.19 7.86 14.43 7.47 13.57 7.25 12.66 7.21 11.72 7.36 10.79 7.68 9.91 8.17 9." +
            "1 8.81 8.41 9.57 7.86 10.43 7.47 11.34 7.25 12.28 7.21 13.21 7.36 14.09 7.68 14.9 8.17 15.59 8.81 16" +
            ".14 9.57 16.53 10.43 16.75 11.34ZM14.78 11.63 14.59 10.93 14.18 10.24 13.89 10.42 13.71 10.48 13.5 1" +
            "0.5 13.12 10.42 12.79 10.21 12.58 9.88 12.5 9.5 12.54 9.25 12 9.2 11.63 9.22 11.1 9.35 10.6 9.58 10." +
            "15 9.9 9.78 10.3 9.49 10.76 9.3 11.28 9.21 11.82 9.22 12.37 9.35 12.9 9.58 13.4 9.9 13.85 10.3 14.22" +
            " 10.76 14.51 11.28 14.7 11.82 14.79 12.37 14.78 12.9 14.65 13.4 14.42 13.85 14.1 14.22 13.7 14.51 13" +
            ".24 14.7 12.72 14.79 12.18Z\" />";

        /// <summary>Settings, filled. The solid twin of <see cref="Settings"/>.</summary>
        public const string SettingsFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M20.86 6.41 20.97 6.01 20.96 5.8 20.8" +
            "1 5.42 18.75 3.32 18.4 3.1 17.99 3.03 17.59 3.14 15.93 4.45 14.56 3.88 14.32 1.78 14.11 1.42 13.96 1" +
            ".28 13.58 1.11 10.63 1.09 10.22 1.18 10.04 1.28 9.89 1.42 9.68 1.78 9.44 3.88 8.07 4.45 6.41 3.14 6." +
            "01 3.03 5.8 3.04 5.42 3.19 3.32 5.25 3.1 5.6 3.04 5.8 3.03 6.01 3.14 6.41 4.45 8.07 3.88 9.44 1.78 9" +
            ".68 1.42 9.89 1.28 10.04 1.11 10.42 1.09 13.37 1.18 13.78 1.28 13.96 1.42 14.11 1.78 14.32 3.88 14.5" +
            "6 4.45 15.93 3.14 17.59 3.03 17.99 3.1 18.4 3.19 18.58 5.25 20.68 5.42 20.81 5.8 20.96 6.01 20.97 6." +
            "41 20.86 8.07 19.55 9.44 20.12 9.68 22.22 9.89 22.58 10.04 22.72 10.42 22.89 13.37 22.91 13.58 22.89" +
            " 13.96 22.72 14.24 22.41 14.32 22.22 14.56 20.12 15.93 19.55 17.59 20.86 17.99 20.97 18.2 20.96 18.5" +
            "8 20.81 20.68 18.75 20.81 18.58 20.96 18.2 20.97 17.99 20.86 17.59 19.55 15.93 20.12 14.56 22.22 14." +
            "32 22.58 14.11 22.72 13.96 22.89 13.58 22.91 10.63 22.89 10.42 22.72 10.04 22.41 9.76 22.22 9.68 20." +
            "12 9.44 19.55 8.07ZM18.6 12.03 18.55 12.83 18.47 13.32 18.26 14.09 18.08 14.56 17.73 15.27 17.47 15." +
            "69 16.98 16.33 16.64 16.69 16.04 17.22 15.64 17.51 14.95 17.9 14.5 18.11 13.74 18.37 13.26 18.48 12." +
            "46 18.58 11.97 18.6 11.17 18.55 10.68 18.47 9.91 18.26 9.44 18.08 8.73 17.73 8.31 17.47 7.67 16.98 7" +
            ".31 16.64 6.78 16.04 6.49 15.64 6.1 14.95 5.89 14.5 5.63 13.74 5.52 13.26 5.42 12.46 5.4 11.97 5.45 " +
            "11.17 5.53 10.68 5.74 9.91 5.92 9.44 6.27 8.73 6.53 8.31 7.02 7.67 7.36 7.31 7.96 6.78 8.36 6.49 9.0" +
            "5 6.1 9.5 5.89 10.26 5.63 10.74 5.52 11.54 5.42 12.03 5.4 12.83 5.45 13.32 5.53 14.09 5.74 14.56 5.9" +
            "2 15.27 6.27 15.69 6.53 16.33 7.02 16.69 7.36 17.22 7.96 17.51 8.36 17.9 9.05 18.11 9.5 18.37 10.26 " +
            "18.48 10.74 18.58 11.54ZM14.18 11.71 14.08 11.29 13.9 10.9 13.65 10.55 13.34 10.26 12.97 10.03 12.57" +
            " 9.88 12.14 9.81 11.71 9.82 11.29 9.92 10.9 10.1 10.55 10.35 10.26 10.66 10.03 11.03 9.88 11.43 9.81" +
            " 11.86 9.82 12.29 9.92 12.71 10.1 13.1 10.35 13.45 10.66 13.74 11.03 13.97 11.43 14.12 11.86 14.19 1" +
            "2.29 14.18 12.71 14.08 13.1 13.9 13.45 13.65 13.74 13.34 13.97 12.97 14.12 12.57 14.19 12.14ZM16.59 " +
            "11.7 16.44 10.81 16.13 9.97 15.65 9.2 15.03 8.54 14.3 8.02 13.48 7.64 12.6 7.44 11.7 7.41 10.81 7.56" +
            " 9.97 7.87 9.2 8.35 8.54 8.97 8.02 9.7 7.64 10.52 7.44 11.4 7.41 12.3 7.56 13.19 7.87 14.03 8.35 14." +
            "8 8.97 15.46 9.7 15.98 10.52 16.36 11.4 16.56 12.3 16.59 13.19 16.44 14.03 16.13 14.8 15.65 15.46 15" +
            ".03 15.98 14.3 16.36 13.48 16.56 12.6ZM16.19 12.24 16.06 13.06 15.78 13.83 15.35 14.53 14.79 15.14 1" +
            "4.13 15.62 13.38 15.97 12.58 16.16 11.76 16.19 10.94 16.06 10.17 15.78 9.47 15.35 8.86 14.79 8.38 14" +
            ".13 8.03 13.38 7.84 12.58 7.81 11.76 7.94 10.94 8.22 10.17 8.65 9.47 9.21 8.86 9.87 8.38 10.62 8.03 " +
            "11.42 7.84 12.24 7.81 13.06 7.94 13.83 8.22 14.53 8.65 15.14 9.21 15.62 9.87 15.97 10.62 16.16 11.42" +
            "Z\" />";

        /// <summary>Info, filled. The solid twin of <see cref="Info"/>.</summary>
        public const string InfoFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M22 11.97 21.92 10.73 21.8 10.02 21.48 8.82 21.23 8.14 20.68 7.03 20.3 6.42 19.54 5.43 19.05 4.91 18.11 4.09 1" +
            "7.53 3.67 16.45 3.05 15.8 2.75 14.62 2.35 13.92 2.19 12.69 2.02 11.97 2 10.73 2.08 10.02 2.2 8.82 2.52 8.14 2." +
            "77 7.03 3.32 6.42 3.7 5.43 4.46 4.91 4.95 4.09 5.89 3.67 6.47 3.05 7.55 2.75 8.2 2.35 9.38 2.19 10.08 2.02 11." +
            "31 2 12.03 2.08 13.27 2.2 13.98 2.52 15.18 2.77 15.86 3.32 16.97 3.7 17.58 4.46 18.57 4.95 19.09 5.89 19.91 6." +
            "47 20.33 7.55 20.95 8.2 21.25 9.38 21.65 10.08 21.81 11.31 21.98 12.03 22 13.27 21.92 13.98 21.8 15.18 21.48 1" +
            "5.86 21.23 16.97 20.68 17.58 20.3 18.57 19.54 19.09 19.05 19.91 18.11 20.33 17.53 20.95 16.45 21.25 15.8 21.65" +
            " 14.62 21.81 13.92 21.98 12.69ZM11.02 8.2 11 7.5 11.08 7.12 11.29 6.79 11.62 6.58 12 6.5 12.38 6.58 12.71 6.79" +
            " 12.92 7.12 13 7.5 12.98 8.2 12.92 8.38 12.71 8.71 12.38 8.92 12 9 11.8 8.98 11.44 8.83 11.17 8.56ZM11 17 11.0" +
            "2 10.8 11.17 10.44 11.44 10.17 11.8 10.02 12.2 10.02 12.56 10.17 12.71 10.29 12.92 10.62 12.98 10.8 12.98 17.2" +
            " 12.83 17.56 12.56 17.83 12.2 17.98 11.8 17.98 11.44 17.83 11.29 17.71 11.08 17.38Z" +
            "\" />";

        /// <summary>Warning, filled. The solid twin of <see cref="Warning"/>.</summary>
        public const string WarningFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M12.63 2.22 12.29 2.04 11.9 2 11.71 2.04 11.37 2.22 11.13 2.51 1.63 19.51 1.51 19.87 1.53 20.24 1.69 20.59 1.9" +
            "6 20.84 2.13 20.93 2.5 21 21.5 21 21.87 20.93 22.04 20.84 22.31 20.59 22.41 20.42 22.5 20.06 22.49 19.87 22.37" +
            " 19.51 12.87 2.51ZM11 14 11.02 9.8 11.17 9.44 11.44 9.17 11.8 9.02 12.2 9.02 12.56 9.17 12.71 9.29 12.92 9.62 " +
            "12.98 9.8 12.98 14.2 12.92 14.38 12.71 14.71 12.38 14.92 12 15 11.62 14.92 11.29 14.71 11.08 14.38ZM11 18 11 1" +
            "7.5 11.08 17.12 11.29 16.79 11.62 16.58 12 16.5 12.38 16.58 12.71 16.79 12.92 17.12 13 17.5 12.98 18.2 12.92 1" +
            "8.38 12.71 18.71 12.38 18.92 12.2 18.98 11.8 18.98 11.44 18.83 11.29 18.71 11.08 18.38Z" +
            "\" />";

        /// <summary>Error, filled. The solid twin of <see cref="Error"/>.</summary>
        public const string ErrorFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M22 11.97 21.92 10.73 21.8 10.02 21.48 8.82 21.23 8.14 20.68 7.03 20.3 6.42 19.54 5.43 19.05 4.91 18.11 4.09 1" +
            "7.53 3.67 16.45 3.05 15.8 2.75 14.62 2.35 13.92 2.19 12.69 2.02 11.97 2 10.73 2.08 10.02 2.2 8.82 2.52 8.14 2." +
            "77 7.03 3.32 6.42 3.7 5.43 4.46 4.91 4.95 4.09 5.89 3.67 6.47 3.05 7.55 2.75 8.2 2.35 9.38 2.19 10.08 2.02 11." +
            "31 2 12.03 2.08 13.27 2.2 13.98 2.52 15.18 2.77 15.86 3.32 16.97 3.7 17.58 4.46 18.57 4.95 19.09 5.89 19.91 6." +
            "47 20.33 7.55 20.95 8.2 21.25 9.38 21.65 10.08 21.81 11.31 21.98 12.03 22 13.27 21.92 13.98 21.8 15.18 21.48 1" +
            "5.86 21.23 16.97 20.68 17.58 20.3 18.57 19.54 19.09 19.05 19.91 18.11 20.33 17.53 20.95 16.45 21.25 15.8 21.65" +
            " 14.62 21.81 13.92 21.98 12.69ZM8.29 14.29 10.59 12 8.17 9.56 8.02 9.2 8.02 8.8 8.17 8.44 8.44 8.17 8.8 8.02 9" +
            " 8 9.2 8.02 9.56 8.17 12 10.59 14.44 8.17 14.8 8.02 15.2 8.02 15.56 8.17 15.83 8.44 15.98 8.8 16 9 15.98 9.2 1" +
            "5.83 9.56 13.41 12 15.83 14.44 15.98 14.8 15.98 15.2 15.83 15.56 15.56 15.83 15.2 15.98 15 16 14.8 15.98 14.44" +
            " 15.83 12 13.41 9.71 15.71 9.38 15.92 9.2 15.98 8.8 15.98 8.62 15.92 8.29 15.71 8.17 15.56 8.02 15.2 8 15 8.08" +
            " 14.62Z" +
            "\" />";

        /// <summary>Success, filled. The solid twin of <see cref="Success"/>.</summary>
        public const string SuccessFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M22 11.97 21.92 10.73 21.8 10.02 21.48 8.82 21.23 8.14 20.68 7.03 20.3 6.42 19.54 5.43 19.05 4.91 18.11 4.09 1" +
            "7.53 3.67 16.45 3.05 15.8 2.75 14.62 2.35 13.92 2.19 12.69 2.02 11.97 2 10.73 2.08 10.02 2.2 8.82 2.52 8.14 2." +
            "77 7.03 3.32 6.42 3.7 5.43 4.46 4.91 4.95 4.09 5.89 3.67 6.47 3.05 7.55 2.75 8.2 2.35 9.38 2.19 10.08 2.02 11." +
            "31 2 12.03 2.08 13.27 2.2 13.98 2.52 15.18 2.77 15.86 3.32 16.97 3.7 17.58 4.46 18.57 4.95 19.09 5.89 19.91 6." +
            "47 20.33 7.55 20.95 8.2 21.25 9.38 21.65 10.08 21.81 11.31 21.98 12.03 22 13.27 21.92 13.98 21.8 15.18 21.48 1" +
            "5.86 21.23 16.97 20.68 17.58 20.3 18.57 19.54 19.09 19.05 19.91 18.11 20.33 17.53 20.95 16.45 21.25 15.8 21.65" +
            " 14.62 21.81 13.92 21.98 12.69ZM7.29 12.71 7.08 12.38 7.02 12.2 7 12 7.08 11.62 7.29 11.29 7.44 11.17 7.8 11.0" +
            "2 8.2 11.02 8.56 11.17 8.71 11.29 10.93 13.52 15.37 8.22 15.72 8.04 16.11 8.01 16.48 8.12 16.64 8.23 16.89 8.5" +
            "4 16.96 8.72 16.99 9.11 16.88 9.48 16.77 9.64 11.77 15.64 11.44 15.9 11.05 16 10.84 15.99 10.45 15.84Z" +
            "\" />";

        /// <summary>Help, filled. The solid twin of <see cref="Help"/>.</summary>
        public const string HelpFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M21.98 11.38 21.91 10.66 21.67 9.44 21.46 8.75 20.98 7.61 20.64 6.97 19.95 5.94 19.5 5.38 18.62 4.5 18.06 4.05" +
            " 17.03 3.36 16.39 3.02 15.25 2.54 14.56 2.33 13.34 2.09 12.62 2.02 11.38 2.02 10.66 2.09 9.44 2.33 8.75 2.54 7" +
            ".61 3.02 6.97 3.36 5.94 4.05 5.38 4.5 4.5 5.38 4.05 5.94 3.36 6.97 3.02 7.61 2.54 8.75 2.33 9.44 2.09 10.66 2." +
            "02 11.38 2.02 12.62 2.09 13.34 2.33 14.56 2.54 15.25 3.02 16.39 3.36 17.03 4.05 18.06 4.5 18.62 5.38 19.5 5.94" +
            " 19.95 6.97 20.64 7.61 20.98 8.75 21.46 9.44 21.67 10.66 21.91 11.38 21.98 12.62 21.98 13.34 21.91 14.56 21.67" +
            " 15.25 21.46 16.39 20.98 17.03 20.64 18.06 19.95 18.62 19.5 19.5 18.62 19.95 18.06 20.64 17.03 20.98 16.39 21." +
            "46 15.25 21.67 14.56 21.91 13.34 21.98 12.62ZM10.46 9.79 10.28 10.13 9.98 10.38 9.6 10.49 9.41 10.5 9.03 10.38" +
            " 8.73 10.14 8.54 9.8 8.5 9.41 8.55 8.96 8.76 8.19 9.05 7.63 9.31 7.27 9.75 6.83 10.27 6.47 11.01 6.16 11.44 6." +
            "06 12.07 6.01 12.69 6.08 13.29 6.26 13.85 6.54 14.34 6.91 14.77 7.37 15.11 7.9 15.34 8.48 15.47 9.09 15.49 9.7" +
            "2 15.4 10.33 15.2 10.93 14.89 11.47 14.5 11.96 14.02 12.36 13.35 12.75 13.14 12.96 13.01 13.29 13 14 12.92 14." +
            "38 12.71 14.71 12.38 14.92 12.2 14.98 11.8 14.98 11.44 14.83 11.17 14.56 11.02 14.2 11 14 11.05 12.89 11.26 12" +
            ".23 11.67 11.59 12.14 11.16 12.83 10.75 13.22 10.38 13.35 10.15 13.49 9.64 13.44 9.11 13.21 8.63 12.82 8.26 12" +
            ".33 8.05 11.8 8.03 11.29 8.19 10.88 8.52 10.6 8.98ZM11 17 11.08 16.62 11.29 16.29 11.44 16.17 11.8 16.02 12.2 " +
            "16.02 12.38 16.08 12.71 16.29 12.92 16.62 12.98 16.8 13 17.5 12.92 17.88 12.71 18.21 12.38 18.42 12 18.5 11.62" +
            " 18.42 11.29 18.21 11.08 17.88 11 17.5Z" +
            "\" />";

        /// <summary>Flag, filled. The solid twin of <see cref="Flag"/>.</summary>
        public const string FlagFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M5.21 2.29 4.88 2.08 4.7 2.02 4.5 2 4" +
            ".12 2.08 3.94 2.17 3.67 2.44 3.52 2.8 3.5 21 2.3 21.02 1.94 21.17 1.67 21.44 1.58 21.62 1.5 22 1.58 " +
            "22.38 1.79 22.71 1.94 22.83 2.3 22.98 6.7 22.98 7.06 22.83 7.21 22.71 7.42 22.38 7.5 22 7.42 21.62 7" +
            ".21 21.29 7.06 21.17 6.7 21.02 5.5 21 5.5 14.6 6.22 14.34 6.6 14.26 6.99 14.23 7.79 14.26 9.06 14.51" +
            " 11.94 15.31 13.01 15.49 14.14 15.52 15.31 15.33 16.34 14.94 19.77 13.96 20.1 13.8 20.24 13.67 20.35" +
            " 13.53 20.48 13.18 20.5 3 20.42 2.6 20.18 2.27 20.02 2.14 19.63 2.01 19.23 2.04 15.73 3.04 14.76 3.4" +
            " 14.37 3.48 13.59 3.53 12.34 3.36 9.58 2.58 8.52 2.34 7.5 2.23 6.85 2.23 6.27 2.29 5.36 2.51Z\" />";

        /// <summary>Tag, filled. The solid twin of <see cref="Tag"/>.</summary>
        public const string TagFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M1.5 10.63 1.57 11.21 1.74 11.74 2.02" +
            " 12.25 2.34 12.66 11.32 21.64 11.73 21.96 12.12 22.18 12.48 22.33 12.98 22.44 13.63 22.46 14.32 22.3" +
            "3 14.91 22.06 15.38 21.72 21.72 15.38 22.18 14.68 22.33 14.32 22.44 13.82 22.46 13.17 22.33 12.48 22" +
            ".06 11.89 21.64 11.32 12.59 2.28 12.25 2.02 11.86 1.79 11.46 1.64 11.02 1.53 10.6 1.5 3.8 1.51 3.32 " +
            "1.59 2.92 1.74 2.58 1.94 2.26 2.21 1.94 2.58 1.74 2.92 1.58 3.38 1.51 3.8ZM9.9 7.44 9.82 7.94 9.65 8" +
            ".42 9.38 8.86 9.04 9.23 8.63 9.53 8.17 9.75 7.67 9.87 7.16 9.9 6.66 9.82 6.18 9.65 5.74 9.38 5.37 9." +
            "04 5.07 8.63 4.85 8.17 4.73 7.67 4.7 7.16 4.78 6.66 4.95 6.18 5.22 5.74 5.56 5.37 5.97 5.07 6.43 4.8" +
            "5 6.93 4.73 7.44 4.7 7.94 4.78 8.42 4.95 8.86 5.22 9.23 5.56 9.53 5.97 9.75 6.43 9.87 6.93ZM15.21 10" +
            ".21 11.56 13.83 11.2 13.98 10.8 13.98 10.44 13.83 10.17 13.56 10.02 13.2 10 13 10.02 12.8 10.17 12.4" +
            "4 13.94 8.67 14.3 8.52 14.5 8.5 14.88 8.58 15.21 8.79 15.42 9.12 15.5 9.5 15.42 9.88ZM16.33 13.06 13" +
            ".56 15.83 13.2 15.98 12.8 15.98 12.44 15.83 12.17 15.56 12.02 15.2 12 15 12.02 14.8 12.17 14.44 14.9" +
            "4 11.67 15.3 11.52 15.7 11.52 16.06 11.67 16.33 11.94 16.48 12.3 16.48 12.7ZM7.89 7.22 7.82 7 7.66 6" +
            ".82 7.46 6.72 7.22 6.71 7 6.78 6.82 6.94 6.72 7.14 6.71 7.38 6.78 7.6 6.94 7.78 7.14 7.88 7.38 7.89 " +
            "7.6 7.82 7.78 7.66 7.88 7.46Z\" />";

        /// <summary>Location, filled. The solid twin of <see cref="Location"/>.</summary>
        public const string LocationFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M11.9 22.99 12.1 22.99 12.49 22.87 12" +
            ".94 22.5 16.2 22.48 16.56 22.33 16.83 22.06 16.98 21.7 16.98 21.3 16.83 20.94 16.71 20.79 16.56 20.6" +
            "7 16.2 20.52 14.95 20.5 16.53 18.67 17.49 17.38 18.42 15.95 19.22 14.48 19.88 12.9 20.15 12.01 20.33" +
            " 11.25 20.45 10.41 20.5 9.55 20.42 8.33 20.23 7.36 19.88 6.31 19.33 5.19 18.78 4.38 18.06 3.54 17.12" +
            " 2.72 16.31 2.17 15.31 1.67 14.14 1.27 13.04 1.07 12.07 1 10.83 1.08 9.86 1.27 8.81 1.62 7.69 2.17 6" +
            ".77 2.8 6.04 3.44 5.22 4.38 4.67 5.19 4.17 6.19 3.77 7.36 3.57 8.46 3.5 9.55 3.55 10.41 3.67 11.25 3" +
            ".85 12.01 4.12 12.9 4.78 14.48 5.58 15.95 6.51 17.38 7.47 18.67 9.05 20.5 7.8 20.52 7.62 20.58 7.29 " +
            "20.79 7.08 21.12 7 21.5 7.08 21.88 7.17 22.06 7.44 22.33 7.8 22.48 11.06 22.5 11.51 22.87ZM14.79 9.6" +
            "8 14.7 10.22 14.51 10.74 14.22 11.2 13.85 11.61 13.4 11.92 12.9 12.15 12.37 12.28 11.82 12.29 11.28 " +
            "12.2 10.76 12.01 10.3 11.72 9.89 11.35 9.58 10.9 9.35 10.4 9.22 9.87 9.21 9.32 9.3 8.78 9.49 8.26 9." +
            "78 7.8 10.15 7.39 10.6 7.08 11.1 6.85 11.63 6.72 12.18 6.71 12.72 6.8 13.24 6.99 13.7 7.28 14.11 7.6" +
            "5 14.42 8.1 14.65 8.6 14.78 9.13Z\" />";

        /// <summary>Camera, filled. The solid twin of <see cref="Camera"/>.</summary>
        public const string CameraFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M1.01 18.23 1.11 18.81 1.3 19.3 1.52 " +
            "19.69 1.86 20.1 2.2 20.4 2.7 20.7 3.19 20.89 3.64 20.98 20 21 20.62 20.94 21.3 20.7 21.85 20.36 22.4" +
            " 19.8 22.78 19.12 22.98 18.36 23 8.97 22.94 8.38 22.7 7.7 22.4 7.2 22 6.77 21.53 6.42 21 6.17 20.16 " +
            "6 18.04 6 16.57 3.84 16.05 3.4 15.44 3.11 14.72 3 9.22 3 8.71 3.07 8.2 3.26 7.76 3.53 7.37 3.91 6 5." +
            "95 5.98 7.2 5.83 7.56 5.56 7.83 5.38 7.92 5 8 4.62 7.92 4.29 7.71 4.08 7.38 4.02 7.2 4 6 3.19 6.11 2" +
            ".82 6.24 2.36 6.49 1.77 7 1.3 7.7 1.06 8.38 1 8.97ZM17.19 13.37 17.01 14.38 16.65 15.33 16.11 16.19 " +
            "15.4 16.93 14.57 17.52 13.64 17.93 12.65 18.16 11.63 18.19 10.62 18.01 9.67 17.65 8.81 17.11 8.07 16" +
            ".4 7.48 15.57 7.07 14.64 6.84 13.65 6.81 12.63 6.99 11.62 7.35 10.67 7.89 9.81 8.6 9.07 9.43 8.48 10" +
            ".36 8.07 11.35 7.84 12.37 7.81 13.38 7.99 14.33 8.35 15.19 8.89 15.93 9.6 16.52 10.43 16.93 11.36 17" +
            ".16 12.35ZM18.51 11 18.12 10.92 17.79 10.71 17.58 10.38 17.5 10 17.58 9.62 17.79 9.29 18.12 9.08 18." +
            "5 9 18.89 9.08 19.22 9.29 19.43 9.62 19.51 10 19.43 10.38 19.22 10.71 18.89 10.92ZM15.14 12.38 14.96" +
            " 11.78 14.66 11.22 14.26 10.74 13.78 10.34 13.22 10.04 12.62 9.86 12 9.8 11.38 9.86 10.78 10.04 10.2" +
            "2 10.34 9.74 10.74 9.34 11.22 9.04 11.78 8.86 12.38 8.8 13 8.86 13.62 9.04 14.22 9.34 14.78 9.74 15." +
            "26 10.22 15.66 10.78 15.96 11.38 16.14 12 16.2 12.62 16.14 13.22 15.96 13.78 15.66 14.26 15.26 14.66" +
            " 14.78 14.96 14.22 15.14 13.62 15.2 13ZM14.8 13.15 14.71 13.69 14.53 14.21 14.24 14.68 13.87 15.08 1" +
            "3.43 15.41 12.93 15.64 12.4 15.77 11.85 15.8 11.31 15.71 10.79 15.53 10.32 15.24 9.92 14.87 9.59 14." +
            "43 9.36 13.93 9.23 13.4 9.2 12.85 9.29 12.31 9.47 11.79 9.76 11.32 10.13 10.92 10.57 10.59 11.07 10." +
            "36 11.6 10.23 12.15 10.2 12.69 10.29 13.21 10.47 13.68 10.76 14.08 11.13 14.41 11.57 14.64 12.07 14." +
            "77 12.6ZM12.79 12.9 12.69 12.6 12.49 12.37 12.21 12.23 11.9 12.21 11.6 12.31 11.37 12.51 11.23 12.79" +
            " 11.21 13.1 11.31 13.4 11.51 13.63 11.79 13.77 12.1 13.79 12.4 13.69 12.63 13.49 12.77 13.21Z\" />";

        /// <summary>Document, filled. The solid twin of <see cref="Document"/>.</summary>
        public const string DocumentFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M6.37 1.5 5.88 1.58 5.51 1.7 5.14 1.9" +
            " 4.83 2.14 4.54 2.45 4.27 2.87 4.12 3.23 4.02 3.71 4 20.03 4.09 20.68 4.35 21.28 4.76 21.79 5.22 22." +
            "15 5.73 22.38 6.37 22.5 17.53 22.5 18.18 22.41 18.78 22.15 19.24 21.79 19.6 21.36 19.88 20.77 19.99 " +
            "20.2 20 7.5 19.92 7.88 19.71 8.21 19.38 8.42 19.2 8.48 14 8.5 13.62 8.42 13.29 8.21 13.08 7.88 13.02" +
            " 7.7 13 2.5 13.08 2.12 13.29 1.79 13.62 1.58 14 1.5ZM8.5 12.5 8.12 12.42 7.79 12.21 7.58 11.88 7.5 1" +
            "1.5 7.58 11.12 7.79 10.79 7.94 10.67 8.3 10.52 15.5 10.5 15.88 10.58 16.21 10.79 16.33 10.94 16.48 1" +
            "1.3 16.48 11.7 16.33 12.06 16.06 12.33 15.7 12.48ZM15.5 15.5 8.3 15.48 7.94 15.33 7.67 15.06 7.52 14" +
            ".7 7.52 14.3 7.58 14.12 7.79 13.79 8.12 13.58 8.5 13.5 15.7 13.52 16.06 13.67 16.33 13.94 16.48 14.3" +
            " 16.48 14.7 16.33 15.06 16.21 15.21 15.88 15.42ZM13 18.5 8.3 18.48 7.94 18.33 7.67 18.06 7.52 17.7 7" +
            ".52 17.3 7.58 17.12 7.79 16.79 7.94 16.67 8.3 16.52 13.2 16.52 13.56 16.67 13.71 16.79 13.92 17.12 1" +
            "4 17.5 13.92 17.88 13.71 18.21 13.38 18.42ZM8.5 9 8.12 8.92 7.79 8.71 7.58 8.38 7.52 8.2 7.52 7.8 7." +
            "67 7.44 7.79 7.29 8.12 7.08 8.5 7 11.2 7.02 11.38 7.08 11.71 7.29 11.92 7.62 12 8 11.92 8.38 11.71 8" +
            ".71 11.38 8.92 11 9ZM19.92 7.12 19.71 6.79 19.92 7.12 20 7.5 19.98 7.3ZM14.92 2.12 15 2.5 15 6.5 19 " +
            "6.5 19.38 6.58 19.71 6.79 14.71 1.79Z\" />";

        /// <summary>MessageSquare, filled. The solid twin of <see cref="MessageSquare"/>.</summary>
        public const string MessageSquareFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M2.02 21.69 2.16 22.04 2.43 22.32 2.5" +
            "9 22.41 2.96 22.5 3.34 22.44 3.51 22.36 8.38 18 19.23 17.99 19.74 17.91 20.18 17.76 20.64 17.51 21.1" +
            " 17.14 21.48 16.69 21.76 16.18 21.94 15.62 22 15 21.99 4.77 21.91 4.26 21.76 3.82 21.48 3.31 21.14 2" +
            ".9 20.69 2.52 20.18 2.24 19.62 2.06 19 2 4.84 2 4.38 2.06 3.82 2.24 3.31 2.52 2.9 2.86 2.52 3.31 2.2" +
            "4 3.82 2.06 4.38 2 4.84ZM16.5 9 7.3 8.98 6.94 8.83 6.67 8.56 6.52 8.2 6.52 7.8 6.67 7.44 6.79 7.29 7" +
            ".12 7.08 7.5 7 16.7 7.02 17.06 7.17 17.33 7.44 17.48 7.8 17.48 8.2 17.33 8.56 17.21 8.71 16.88 8.92Z" +
            "M13.5 13 7.3 12.98 6.94 12.83 6.67 12.56 6.52 12.2 6.52 11.8 6.58 11.62 6.79 11.29 7.12 11.08 7.3 11" +
            ".02 13.7 11.02 13.88 11.08 14.21 11.29 14.42 11.62 14.5 12 14.42 12.38 14.21 12.71 13.88 12.92Z\" />";

        /// <summary>Play, filled. The solid twin of <see cref="Play"/>.</summary>
        public const string PlayFilled = "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"" +
            "M6 20 6.07 20.38 6.16 20.55 6.28 20.7 6.6 20.92 6.97 21 7.16 20.99 7.52 20.85 20.52 12.85 20.82 12.57 20.98 12" +
            ".2 20.98 11.8 20.82 11.43 20.52 11.15 7.52 3.15 7.16 3.01 6.97 3 6.6 3.08 6.43 3.18 6.16 3.45 6.07 3.62 6 4Z" +
            "\" />";

        /// <summary>Microphone, filled. The solid twin of <see cref="Microphone"/>.</summary>
        public const string MicrophoneFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M11.38 1.04 10.8 1.16 10.25 1.36 9.72" +
            " 1.62 9.23 1.95 8.8 2.34 8.41 2.79 8.09 3.28 7.83 3.81 7.59 4.59 7.51 5.24 7.5 5.5 7.5 6.5 7.5 9.5 7" +
            ".5 10.5 7.51 10.76 7.65 11.63 7.95 12.46 8.41 13.21 9.01 13.86 9.72 14.38 10.52 14.75 11.38 14.96 12" +
            ".26 14.99 12.85 14.92 13.42 14.77 13.96 14.55 14.53 14.22 15.16 13.7 15.55 13.27 15.88 12.78 16.14 1" +
            "2.25 16.35 11.63 16.49 10.76 16.49 5.24 16.34 4.3 16.02 3.48 15.72 2.97 15.4 2.56 14.77 1.95 14.02 1" +
            ".48 13.2 1.16 12.33 1.01ZM7.52 6.3 7.67 5.94 7.79 5.79 7.94 5.67 8.3 5.52 11 5.5 11.38 5.58 11.71 5." +
            "79 11.92 6.12 12 6.5 11.92 6.88 11.71 7.21 11.38 7.42 11.2 7.48 8.5 7.5 8.12 7.42 7.79 7.21 7.58 6.8" +
            "8 7.52 6.7ZM7.5 9.5 7.58 9.12 7.79 8.79 7.94 8.67 8.3 8.52 11 8.5 11.38 8.58 11.71 8.79 11.92 9.12 1" +
            "2 9.5 11.92 9.88 11.71 10.21 11.56 10.33 11.2 10.48 8.5 10.5 8.12 10.42 7.79 10.21 7.58 9.88ZM4.29 1" +
            "3.13 4.64 14.12 5.11 15.06 5.69 15.92 6.39 16.7 7.08 17.31 7.94 17.89 8.88 18.36 9.87 18.71 11 18.94" +
            " 11 21 8.5 21 8.12 21.08 7.94 21.17 7.67 21.44 7.52 21.8 7.5 22 7.58 22.38 7.79 22.71 8.12 22.92 8.5" +
            " 23 15.7 22.98 16.06 22.83 16.33 22.56 16.42 22.38 16.48 22.2 16.48 21.8 16.33 21.44 16.06 21.17 15." +
            "7 21.02 13 21 13 18.94 14.13 18.71 15.12 18.36 15.94 17.96 16.92 17.31 17.61 16.7 18.31 15.92 18.96 " +
            "14.94 19.36 14.12 19.71 13.13 19.94 11.98 19.99 10.87 19.87 10.5 19.75 10.34 19.44 10.1 19.26 10.03 " +
            "18.87 10.01 18.5 10.13 18.34 10.25 18.21 10.39 18.03 10.74 17.95 11.78 17.79 12.55 17.54 13.3 17.19 " +
            "14 16.76 14.65 16.24 15.24 15.65 15.76 15 16.19 14.3 16.54 13.55 16.79 12.78 16.95 12 17 11.22 16.95" +
            " 10.45 16.79 9.7 16.54 9 16.19 8.35 15.76 7.76 15.24 7.24 14.65 6.81 14 6.46 13.3 6.21 12.55 6.05 11" +
            ".78 5.97 10.74 5.79 10.39 5.5 10.13 5.32 10.05 4.93 10 4.56 10.1 4.25 10.34 4.05 10.68 4 11.07 4.06 " +
            "11.98Z\" />";

        /// <summary>Lightbulb, filled. The solid twin of <see cref="Lightbulb"/>.</summary>
        public const string LightbulbFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M15.38 18.92 15.71 18.71 15.92 18.38 " +
            "15.98 18.2 16.01 16.24 16.06 15.93 16.19 15.57 16.63 14.91 17.96 13.48 18.76 12.19 19.22 10.95 19.48" +
            " 9.45 19.43 7.93 19 6.27 18.43 5.08 17.51 3.86 16.38 2.85 15.06 2.1 13.61 1.62 12.1 1.44 10.59 1.58 " +
            "9.13 2.01 7.62 2.85 6.49 3.86 5.57 5.08 4.93 6.46 4.57 7.93 4.52 9.45 4.78 10.95 5.34 12.37 6.04 13." +
            "48 7.37 14.91 7.81 15.57 7.94 15.93 7.99 16.24 8.02 18.2 8.17 18.56 8.44 18.83 8.8 18.98 9 19 15 19Z" +
            "M10.87 13.5 10.76 13.66 10.45 13.89 10.26 13.96 9.87 13.99 9.5 13.87 9.34 13.76 9.11 13.45 9.04 13.2" +
            "6 9.01 12.87 9.05 12.68 10.14 9.49 10.42 9.19 10.79 9.02 11 9 13 9 13.21 9.02 13.58 9.19 13.86 9.49 " +
            "13.95 9.68 14.95 12.68 14.99 12.87 14.96 13.26 14.79 13.61 14.5 13.87 14.13 13.99 13.93 14 13.55 13." +
            "89 13.24 13.66 13.05 13.32 12.28 11 11.72 11ZM9.22 7.96 8.83 9.06 8.7 9.21 8.55 9.34 8.19 9.48 7.8 9" +
            ".48 7.61 9.42 7.29 9.2 7.07 8.87 7 8.49 7.12 7.88 7.4 7.13 7.7 6.57 8.08 6.05 8.51 5.59 9.01 5.18 9." +
            "54 4.84 10.12 4.57 10.51 4.5 10.89 4.58 11.21 4.8 11.43 5.12 11.5 5.51 11.42 5.89 11.2 6.21 11.05 6." +
            "33 10.19 6.8 9.63 7.31ZM15.06 21.33 15.21 21.21 15.42 20.88 15.48 20.7 15.48 20.3 15.42 20.12 15.21 " +
            "19.79 15.06 19.67 14.7 19.52 9.3 19.52 9.12 19.58 8.79 19.79 8.58 20.12 8.52 20.3 8.52 20.7 8.58 20." +
            "88 8.79 21.21 8.94 21.33 9.3 21.48 10.5 21.5 10.12 21.58 9.79 21.79 9.58 22.12 9.5 22.5 9.58 22.88 9" +
            ".79 23.21 9.94 23.33 10.3 23.48 13.5 23.5 13.88 23.42 14.21 23.21 14.42 22.88 14.48 22.7 14.48 22.3 " +
            "14.42 22.12 14.21 21.79 13.88 21.58 13.5 21.5 14.7 21.48Z\" />";

        /// <summary>Bolt, filled. The solid twin of <see cref="Bolt"/>.</summary>
        public const string BoltFilled =
            "<path fill=\"currentColor\" stroke=\"none\" fill-rule=\"evenodd\" d=\"M14.46 1.73 14.28 1.38 14.14 1.24 13." +
            "8 1.05 13.61 1.01 13.22 1.04 13.03 1.12 12.73 1.36 3.23 12.86 3.05 13.19 3 13.56 3.1 13.93 3.32 14.2" +
            "3 3.46 14.34 3.81 14.48 9.88 14.5 9.01 21.88 9.04 22.27 9.11 22.46 9.36 22.76 9.7 22.95 10.09 23 10." +
            "28 22.96 10.63 22.78 10.77 22.64 20.27 11.14 20.45 10.81 20.49 10.62 20.47 10.25 20.31 9.91 20.04 9." +
            "66 19.69 9.52 13.62 9.5 14.49 2.12ZM11.71 6.39 12.01 6.13 12.38 6.01 12.77 6.04 12.95 6.11 13.26 6.3" +
            "5 13.45 6.68 13.5 7.07 13.39 7.45 9.65 12.26 9.32 12.45 9.12 12.49 8.93 12.5 8.55 12.39 8.24 12.15 8" +
            ".05 11.82 8 11.43 8.11 11.05Z\" />";
    }
}