# Veto.Handbook

A long-form documentation page built from a list of sections, with `VetoHandbookToc` for the table of contents that tracks where the reader is.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/handbook-page>

## Install

```powershell
dotnet add package Veto.Handbook
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Handbook
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

Sections as data. `Body` takes plain text, `Content` takes markup:

```razor
<VetoHandbookPage Eyebrow="Guides"
                  Title="Getting started"
                  Lead="Install the package and render your first component."
                  Sections="Sections" />

@code {
    private static readonly IReadOnlyList<VetoHandbookSection> Sections =
    [
        new() { Id = "install", Title = "Install", Body = "�" },
        new() { Id = "register", Title = "Register the services", Content = @<p>Call <code>AddVeto()</code> in Program.cs.</p> }
    ];
}
```

A `static` list can't use the page's members, such as a localizer, fields or handlers. Build it in a property for that, or declare the sections in markup.

### Sections in markup

`VetoHandbookChapter` children can use the page's members and sit in a loop or an `@if`. They can also come from another component. The page publishes them on the shared `VetoHandbookState`, so a `VetoHandbookToc` without `Sections` lists them in page order:

```razor
<VetoHandbookToc State="_state" />

<VetoHandbookPage Title="Tools" State="_state">
    <VetoHandbookChapter Id="converters" Title="@L["Converters"]">
        <ConverterTool />
    </VetoHandbookChapter>

    @if (_showAdvanced)
    {
        <VetoHandbookChapter Id="advanced" Title="Advanced options" TocTitle="Advanced">�</VetoHandbookChapter>
    }
</VetoHandbookPage>

@code {
    private readonly VetoHandbookState _state = new();
    private bool _showAdvanced;
}
```

A page can mix both forms: `Sections` render first, then the chapters.

### The contents rail

- **`TocTitle` and `HideFromToc`:** available on a chapter and on a `VetoHandbookSection`. `TocTitle` gives the rail a shorter label, and `HideFromToc` keeps a section on the page but out of the rail.
- **`TitleContent` and `ItemTemplate`:** replace the rail's heading and its entries. The template gets a `VetoHandbookTocItem` (`Id`, `Title`, `Index`, `IsCurrent`), and the rail keeps the link, `aria-current` and the scroll-spy around it.
- **Colours:** set `--veto-handbook-toc-color`, `--veto-handbook-toc-current-color` and `--veto-handbook-toc-indicator-color`.

```razor
<VetoHandbookToc State="_state" Style="--veto-handbook-toc-current-color: #0d9488">
    <ItemTemplate Context="item">@(item.Index + 1). @item.Title</ItemTemplate>
</VetoHandbookToc>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/handbook-page`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoHandbookChapter

One section of a `VetoHandbookPage`, declared in markup: a heading, an anchor, and whatever is inside it.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Id` | `string` | `""` | **Required.** The anchor for this section, used as the element's `id` and as the link target. Keep it URL-safe: lowercase, hyphens, no spaces. |
| `Title` | `string` | `""` | **Required.** The section's heading. |
| `TocTitle` | `string?` |  | A shorter label for the contents rail. Defaults to `Title`. |
| `HideFromToc` | `bool` |  | Keeps the section on the page but out of the contents rail. |
| `ChildContent` | `RenderFragment?` |  | The section's body - text, markup, components. |

### VetoHandbookPage

A documentation article: an eyebrow, a title, a lead paragraph, and anchored sections - from a list (`Sections`), from `VetoHandbookChapter` children, or both. Pairs with `VetoHandbookToc`, which lists the same sections.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Sections` | `IReadOnlyList<VetoHandbookSection>` | `[]` | The page's sections, in the order they should appear. They come before any `VetoHandbookChapter` in `ChildContent`. |
| `Title` | `string?` |  | The page's heading. |
| `Eyebrow` | `string?` |  | A short label above the title - the part of the documentation this page belongs to. |
| `Lead` | `string?` |  | One sentence saying what the page covers. |
| `Header` | `RenderFragment?` |  | Extra content in the page header, below the lead - badges, metadata, actions. |
| `ChildContent` | `RenderFragment?` |  | `VetoHandbookChapter` sections, and any other content, after the `Sections`. |
| `State` | `VetoHandbookState?` |  | State shared with this page's `VetoHandbookToc`. Supply the same instance to both for choosing a section in the rail to highlight it here. The page publishes its sections on it, so a rail without `Sections` lists them. |
| `HighlightOnNavigate` | `bool` | `true` | Briefly highlights a section when the reader jumps to it, so it is obvious where they landed on a long page. Requires `State` to be shared with the contents rail. |
| `HighlightDuration` | `int` | `5000` | How long the highlight lasts, in milliseconds. Ignored when `HighlightPersists` is set. |
| `HighlightPersists` | `bool` |  | Keeps the highlight until another section is chosen, rather than fading it after `HighlightDuration`. Off by default. |

### VetoHandbookToc

A table of contents for a `VetoHandbookPage`: the same section list, or the sections the page publishes on a shared `VetoHandbookState`, so the two cannot drift apart.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Sections` | `IReadOnlyList<VetoHandbookSection>?` |  | The sections to list, in page order. Leave unset to list the page's own, published on `State` - including its `VetoHandbookChapter` children. |
| `Title` | `string?` | `"On this page"` | The heading above the list. Set to null to render none. |
| `TitleContent` | `RenderFragment?` |  | Markup for the heading above the list - an icon, a link. Replaces `Title`. |
| `ItemTemplate` | `RenderFragment<VetoHandbookTocItem>?` |  | What each entry shows, instead of its label. The rail keeps the link around it - the `href`, `aria-current`, the click and the scroll-spy - so a template cannot break navigation. |
| `Label` | `string` | `"On this page"` | The navigation landmark's accessible name. |
| `State` | `VetoHandbookState?` |  | State shared with the `VetoHandbookPage` this rail belongs to. Supply the same instance to both and choosing a section here can highlight it there. |
| `ScrollSpy` | `bool` |  | When true the rail follows the reader: the section they have scrolled to is marked as current, not only the one they last clicked. Needs the sections' headings on the same page as the rail. |
| `ScrollSpyOffset` | `int` | `96` | How far below the top of the viewport, in pixels, a section's top has to pass before it counts as the one being read - the height of a fixed app bar, plus a little. |
