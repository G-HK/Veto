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

```razor
<VetoHandbookPage Eyebrow="Guides"
                  Title="Getting started"
                  Lead="Install the package and render your first component."
                  Sections="Sections" />

@code {
    private static readonly IReadOnlyList<VetoHandbookSection> Sections =
    [
        new() { Id = "install", Title = "Install", Body = "…" },
        new() { Id = "register", Title = "Register the services", Body = "…" }
    ];
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/handbook-page`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoHandbookPage

A documentation article: an eyebrow, a title, a lead paragraph, and a list of anchored sections. Pairs with `VetoHandbookToc`, which builds its table of contents from the same list.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Sections` | `IReadOnlyList<VetoHandbookSection>` | `[]` | The page's sections, in the order they should appear. |
| `Title` | `string?` |  | The page's heading. |
| `Eyebrow` | `string?` |  | A short label above the title - the part of the documentation this page belongs to. |
| `Lead` | `string?` |  | One sentence saying what the page covers. |
| `Header` | `RenderFragment?` |  | Extra content in the page header, below the lead - badges, metadata, actions. |
| `ChildContent` | `RenderFragment?` |  | Content rendered after the last section. |
| `State` | `VetoHandbookState?` |  | State shared with this page's `VetoHandbookToc`. Supply the same instance to both for choosing a section in the rail to highlight it here. |
| `HighlightOnNavigate` | `bool` | `true` | Briefly highlights a section when the reader jumps to it, so it is obvious where they landed on a long page. Requires `State` to be shared with the contents rail. |
| `HighlightDuration` | `int` | `5000` | How long the highlight lasts, in milliseconds. Ignored when `HighlightPersists` is set. |
| `HighlightPersists` | `bool` |  | Keeps the highlight until another section is chosen, rather than fading it after `HighlightDuration`. Off by default. |

### VetoHandbookToc

A table of contents for a `VetoHandbookPage`, built from the same section list so the two cannot drift apart.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Sections` | `IReadOnlyList<VetoHandbookSection>` | `[]` | The sections to list, in page order. |
| `Title` | `string?` | `"On this page"` | The heading above the list. Set to null to render none. |
| `Label` | `string` | `"On this page"` | The navigation landmark's accessible name. |
| `State` | `VetoHandbookState?` |  | State shared with the `VetoHandbookPage` this rail belongs to. Supply the same instance to both and choosing a section here can highlight it there. |
| `ScrollSpy` | `bool` |  | When true the rail follows the reader: the section they have scrolled to is marked as current, not only the one they last clicked. Needs the sections' headings on the same page as the rail. |
| `ScrollSpyOffset` | `int` | `96` | How far below the top of the viewport, in pixels, a section's top has to pass before it counts as the one being read - the height of a fixed app bar, plus a little. |
