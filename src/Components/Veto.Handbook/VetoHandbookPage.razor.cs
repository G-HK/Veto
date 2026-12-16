using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Veto.Core;

namespace Veto.Components.Handbook;

/// <summary>
/// A documentation article: an eyebrow, a title, a lead paragraph, and anchored sections -
/// from a list (<see cref="Sections"/>), from <see cref="VetoHandbookChapter"/> children, or
/// both. Pairs with <see cref="VetoHandbookToc"/>, which lists the same sections.
/// </summary>
/// <remarks>
/// Usable on its own, inside any layout - it renders an <c>&lt;article&gt;</c> and nothing else.
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoDocsLayout Items="Nav"&gt;
///     &lt;Toc&gt;&lt;VetoHandbookToc Sections="Sections" /&gt;&lt;/Toc&gt;
///     &lt;ChildContent&gt;
///         &lt;VetoHandbookPage Eyebrow="Guides"
///                           Title="Getting started"
///                           Lead="Install the package and render your first component."
///                           Sections="Sections" /&gt;
///     &lt;/ChildContent&gt;
/// &lt;/VetoDocsLayout&gt;
/// </code>
/// </example>
public partial class VetoHandbookPage : VetoComponentBase, IDisposable
{
    // Every section on the page, data and markup alike, in page order once sorted.
    private readonly List<VetoHandbookChapter> _chapters = [];
    private bool _unsorted;
    private CancellationTokenSource? _fadeHighlight;
    private string? _highlighted;
    // The instance actually subscribed to, which is not necessarily the current State: when
    // the parameter changes, the old one has to be let go and the new one taken up.
    private VetoHandbookState? _subscribed;

    /// <inheritdoc />
    protected override string RootClass => "veto-handbook-page";

    /// <summary>
    /// The page's sections, in the order they should appear. They come before any
    /// <see cref="VetoHandbookChapter"/> in <see cref="ChildContent"/>.
    /// </summary>
    [Parameter]
    public IReadOnlyList<VetoHandbookSection> Sections { get; set; } = [];

    /// <summary>The page's heading.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>A short label above the title - the part of the documentation this page belongs to.</summary>
    [Parameter]
    public string? Eyebrow { get; set; }

    /// <summary>One sentence saying what the page covers.</summary>
    [Parameter]
    public string? Lead { get; set; }

    /// <summary>Extra content in the page header, below the lead - badges, metadata, actions.</summary>
    [Parameter]
    public RenderFragment? Header { get; set; }

    /// <summary>
    /// <see cref="VetoHandbookChapter"/> sections, and any other content, after the
    /// <see cref="Sections"/>.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// State shared with this page's <see cref="VetoHandbookToc"/>. Supply the same instance to
    /// both for choosing a section in the rail to highlight it here. The page publishes its
    /// sections on it, so a rail without <c>Sections</c> lists them.
    /// </summary>
    [Parameter]
    public VetoHandbookState? State { get; set; }

    /// <summary>
    /// Briefly highlights a section when the reader jumps to it, so it is obvious where they
    /// landed on a long page. Requires <see cref="State"/> to be shared with the contents rail.
    /// </summary>
    [Parameter]
    public bool HighlightOnNavigate { get; set; } = true;

    /// <summary>
    /// How long the highlight lasts, in milliseconds. Ignored when
    /// <see cref="HighlightPersists"/> is set.
    /// </summary>
    [Parameter]
    public int HighlightDuration { get; set; } = 5000;

    /// <summary>
    /// Keeps the highlight until another section is chosen, rather than fading it after
    /// <see cref="HighlightDuration"/>. Off by default.
    /// </summary>
    [Parameter]
    public bool HighlightPersists { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        base.OnParametersSet();

        if (!ReferenceEquals(State, _subscribed))
        {
            if (_subscribed is not null)
            {
                _subscribed.SectionSelected -= OnSectionSelected;
            }

            if (State is not null)
            {
                State.SectionSelected += OnSectionSelected;
            }

            _subscribed = State;
            Publish();
        }
    }

    /// <summary>Adds a chapter, or takes in a change to its title or rail options.</summary>
    internal void Update ( VetoHandbookChapter chapter )
    {
        if (!_chapters.Contains(chapter))
        {
            _chapters.Add(chapter);
            _unsorted = true;
        }

        Publish();
    }

    internal void Remove ( VetoHandbookChapter chapter )
    {
        if (_chapters.Remove(chapter))
        {
            Publish();
        }
    }

    /// <summary>
    /// Puts the chapters in page order. They register in render order, which is page order only
    /// on the first render and only for the page's own markup: a chapter an <c>@if</c> adds later,
    /// or one rendered by another component, registers after its neighbours.
    /// </summary>
    /// <remarks>
    /// Needs the DOM, so a prerendered rail keeps render order until the page is interactive.
    /// </remarks>
    internal async Task SortAsync ()
    {
        // Sections alone are always in order: only chapters in ChildContent can be out of it.
        if (!_unsorted || _chapters.Count < 2 || ChildContent is null)
        {
            return;
        }

        _unsorted = false;

        try
        {
            await using var module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/Veto.Navigation/veto-scroll-spy.js");
            var ids = await module.InvokeAsync<string[]>("idsInOrder", RootElement, ".veto-handbook-page__section");

            var sorted = _chapters.OrderBy(c => Array.IndexOf(ids, c.Id) is var i and >= 0 ? i : int.MaxValue).ToList();

            if (!sorted.SequenceEqual(_chapters))
            {
                _chapters.Clear();
                _chapters.AddRange(sorted);
                Publish();
            }
        }
        catch (Exception ex) when (ex is JSException or InvalidOperationException or JSDisconnectedException)
        {
            // The page has gone. The rail keeps render order.
        }
    }

    private void Publish () => State?.Publish([.. _chapters.Select(c => c.Section)]);

    internal bool IsHighlighted ( string sectionId ) => _highlighted == sectionId;

    internal string? SectionTestId ( string sectionId ) => TestId is null ? null : $"{TestId}-{sectionId}";

    // A chapter redraws itself, so the highlight reaches chapters rendered by other components too.
    private void RefreshChapters ()
    {
        foreach (var chapter in _chapters.ToArray())
        {
            chapter.Refresh();
        }
    }

    private async void OnSectionSelected ( string sectionId )
    {
        if (!HighlightOnNavigate)
        {
            return;
        }

        _highlighted = sectionId;
        await InvokeAsync(RefreshChapters);

        if (HighlightPersists)
        {
            return;
        }

        // A newer selection cancels the previous fade, so jumping twice in quick succession
        // does not clear the highlight that has only just been applied.
        _fadeHighlight?.Cancel();
        _fadeHighlight?.Dispose();
        _fadeHighlight = new CancellationTokenSource();

        try
        {
            await Task.Delay(HighlightDuration, _fadeHighlight.Token);

            _highlighted = null;
            await InvokeAsync(RefreshChapters);
        }
        catch (OperationCanceledException)
        {
            // Superseded by a later selection, which owns the highlight now.
        }
    }

    /// <inheritdoc />
    public void Dispose ()
    {
        if (_subscribed is not null)
        {
            _subscribed.SectionSelected -= OnSectionSelected;
        }

        _fadeHighlight?.Cancel();
        _fadeHighlight?.Dispose();
    }
}
