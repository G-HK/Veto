# Veto.Layouts.DocsLayout

A ready-made documentation page: an app bar, a navigation drawer, the page and an optional table of contents.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/layouts/docs>

## Install

```powershell
dotnet add package Veto.Layouts.DocsLayout
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Layouts.DocsLayout
@using Veto.Components.Navigation
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
@inherits LayoutComponentBase

<VetoDocsLayout Items="Nav">
    <Brand>My library</Brand>
    <ChildContent>@Body</ChildContent>
</VetoDocsLayout>

@code {
    private static readonly IReadOnlyList<VetoNavEntry> Nav =
    [
        new() { Label = "Getting started", Href = "/docs" },
        new() { Label = "Components", Children =
        [
            new() { Label = "Button", Href = "/docs/button" }
        ] }
    ];
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/layouts`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoDocsLayout

A documentation frame: app bar, navigation drawer, a reading column, and an optional table of contents down the right-hand side.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The page content. |
| `Brand` | `RenderFragment?` |  | The product name or logo, at the leading end of the app bar. |
| `Toolbar` | `RenderFragment?` |  | Controls at the trailing end of the app bar - search, theme, links. |
| `Toc` | `RenderFragment?` |  | The table of contents for the current page. |
| `Footer` | `RenderFragment?` |  | Footer content. No footer is rendered without it. |
| `Items` | `IReadOnlyList<VetoNavEntry>` | `[]` | The navigation entries. |
| `DrawerWidth` | `string` | `"15rem"` | The navigation drawer's width. |
| `ShowToc` | `bool` | `true` | Whether to reserve a column for the table of contents. |
