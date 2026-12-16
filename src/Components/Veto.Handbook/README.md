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
        new() { Id = "install", Title = "Install", Body = "…" },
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
        <VetoHandbookChapter Id="advanced" Title="Advanced options" TocTitle="Advanced">…</VetoHandbookChapter>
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
