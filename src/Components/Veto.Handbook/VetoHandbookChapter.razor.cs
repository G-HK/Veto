using Microsoft.AspNetCore.Components;

namespace Veto.Components.Handbook;

/// <summary>
/// One section of a <see cref="VetoHandbookPage"/>, declared in markup: a heading, an anchor,
/// and whatever is inside it.
/// </summary>
/// <remarks>
/// Registers with the enclosing page, which publishes every section on its
/// <see cref="VetoHandbookState"/> for a <see cref="VetoHandbookToc"/> to list. Loops,
/// <c>@if</c> and chapters rendered by another component all work: the rail follows the page.
/// </remarks>
/// <example>
/// <code>
/// &lt;VetoHandbookPage Title="Tools" State="_state"&gt;
///     &lt;VetoHandbookChapter Id="converters" Title="@L["Converters"]"&gt;&lt;ConverterTool /&gt;&lt;/VetoHandbookChapter&gt;
/// &lt;/VetoHandbookPage&gt;
/// &lt;VetoHandbookToc State="_state" /&gt;
/// </code>
/// </example>
public partial class VetoHandbookChapter : ComponentBase, IDisposable
{
    /// <summary>The page this chapter belongs to.</summary>
    [CascadingParameter]
    private VetoHandbookPage? Page { get; set; }

    /// <summary>
    /// The anchor for this section, used as the element's <c>id</c> and as the link target.
    /// Keep it URL-safe: lowercase, hyphens, no spaces.
    /// </summary>
    [Parameter, EditorRequired]
    public string Id { get; set; } = "";

    /// <summary>The section's heading.</summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = "";

    /// <summary>A shorter label for the contents rail. Defaults to <see cref="Title"/>.</summary>
    [Parameter]
    public string? TocTitle { get; set; }

    /// <summary>Keeps the section on the page but out of the contents rail.</summary>
    [Parameter]
    public bool HideFromToc { get; set; }

    /// <summary>The section's body - text, markup, components.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>What this chapter tells the rail about itself.</summary>
    internal VetoHandbookSection Section { get; private set; } = null!;

    /// <inheritdoc />
    protected override void OnInitialized ()
    {
        if (Page is null)
        {
            throw new InvalidOperationException($"{nameof(VetoHandbookChapter)} must be placed inside a {nameof(VetoHandbookPage)}.");
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet ()
    {
        var section = new VetoHandbookSection { Id = Id, Title = Title, TocTitle = TocTitle, HideFromToc = HideFromToc };

        // A record: equal unless something the rail shows has changed.
        if (section != Section)
        {
            Section = section;
            Page!.Update(this);
        }
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync ( bool firstRender )
        => firstRender ? Page!.SortAsync() : Task.CompletedTask;

    /// <summary>Redraws the section, for the page's landing highlight.</summary>
    internal void Refresh () => StateHasChanged();

    /// <inheritdoc />
    public void Dispose () => Page?.Remove(this);
}
