namespace Veto.Components.Handbook;

/// <summary>One entry of a <see cref="VetoHandbookToc"/>, as its <c>ItemTemplate</c> sees it.</summary>
/// <param name="Id">The section's anchor.</param>
/// <param name="Title">The rail label: the section's <c>TocTitle</c> when set, otherwise its <c>Title</c>.</param>
/// <param name="Index">The entry's zero-based position in the rail.</param>
/// <param name="IsCurrent">Whether this is the section being read.</param>
public sealed record VetoHandbookTocItem ( string Id, string Title, int Index, bool IsCurrent );
