using Microsoft.AspNetCore.Components;

namespace Veto.Components.Navigation;

/// <summary>
/// Works out whether a link points at the page currently being shown.
/// </summary>
/// <remarks>
/// Shared by <see cref="VetoNavMenu"/> and <see cref="VetoLink"/> so a link marks itself as the
/// current page by the same rule wherever it appears - a menu entry and a link in the body of a
/// page disagreeing about which one is "here" would be a strange thing to ship.
/// </remarks>
internal static class VetoRouteMatch
{
    /// <summary>The current URL's path, leading slash included and trailing slash removed.</summary>
    public static string CurrentPath ( NavigationManager navigation )
        => "/" + navigation.ToBaseRelativePath(navigation.Uri)
            .Split('?')[0]
            .Split('#')[0]
            .TrimEnd('/');

    /// <summary>
    /// Whether <paramref name="href"/> is the current page. A prefix match by default, so
    /// <c>/docs</c> stays lit while a reader is on <c>/docs/installation</c>; exact when asked,
    /// which the root link always needs because every path starts with "/".
    /// </summary>
    public static bool IsActive ( string currentPath, string? href, bool exact )
    {
        if (string.IsNullOrWhiteSpace(href))
        {
            return false;
        }

        // An absolute URL leaves the app, and a link with a fragment names a section, not a page:
        // stripped of it, "/#services", "/#about" and "/#contact" all read as "/" and lit up
        // together on the home page. A section link is current only while its section is the
        // one on screen - see SectionOn.
        if (href.Contains('#') || href.Contains("://", StringComparison.Ordinal))
        {
            return false;
        }

        var path = PathOf(href);

        if (exact || path == "/")
        {
            return string.Equals(currentPath, path, StringComparison.OrdinalIgnoreCase);
        }

        // A prefix only counts at a segment boundary: /docs/button is not an ancestor of
        // /docs/button-group, which a bare StartsWith said it was - both lit up in the nav.
        return string.Equals(currentPath, path, StringComparison.OrdinalIgnoreCase)
            || currentPath.StartsWith(path + "/", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The section <paramref name="href"/> points at when it is a section of the current page -
    /// <c>services</c> for <c>/#services</c> on <c>/</c> - and null otherwise. The path has to
    /// match exactly: <c>/#services</c> is not a section of <c>/tools</c>.
    /// </summary>
    /// <remarks>
    /// A bare <c>#services</c> is not one: it resolves against the document's base URL, not the
    /// page it is written on, so which page it names is not this one's to say.
    /// </remarks>
    public static string? SectionOn ( string currentPath, string? href )
    {
        var hash = href?.IndexOf('#') ?? -1;

        if (hash <= 0 || hash == href!.Length - 1 || href.Contains("://", StringComparison.Ordinal))
        {
            return null;
        }

        return string.Equals(currentPath, PathOf(href), StringComparison.OrdinalIgnoreCase)
            ? href[(hash + 1)..]
            : null;
    }

    // The query and fragment say nothing about which page it is.
    private static string PathOf ( string href )
        => "/" + href.Split('?')[0].Split('#')[0].TrimStart('/').TrimEnd('/');
}