namespace Veto.Components.Handbook;

/// <summary>
/// Shared state for one handbook page and its table of contents.
/// </summary>
/// <remarks>
/// The two are separate components so either can be used on its own, which leaves them with no
/// way to talk to each other. Passing both the same state is what lets choosing a section in the
/// contents rail highlight it in the article. Without it each still works; they just act
/// independently.
/// </remarks>
public sealed class VetoHandbookState
{
    /// <summary>Raised when a section is chosen.</summary>
    public event Action<string>? SectionSelected;

    /// <summary>Raised when <see cref="Sections"/> changes.</summary>
    public event Action? SectionsChanged;

    /// <summary>
    /// The page's sections, in page order, as its <see cref="VetoHandbookPage"/> publishes them:
    /// what a <see cref="VetoHandbookToc"/> without <c>Sections</c> lists.
    /// </summary>
    public IReadOnlyList<VetoHandbookSection> Sections { get; private set; } = [];

    /// <summary>The section most recently chosen, or null when none has been.</summary>
    public string? Selected { get; private set; }

    /// <summary>Records a chosen section and notifies anything listening.</summary>
    public void Select ( string sectionId )
    {
        Selected = sectionId;
        SectionSelected?.Invoke(sectionId);
    }

    internal void Publish ( IReadOnlyList<VetoHandbookSection> sections )
    {
        Sections = sections;
        SectionsChanged?.Invoke();
    }
}
