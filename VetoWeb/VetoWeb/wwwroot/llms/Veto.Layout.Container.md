# Veto.Layout.Container

Centres content and caps its width at one of a fixed set of sizes.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/container>

## Install

```powershell
dotnet add package Veto.Layout.Container
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Layout
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoContainer Size="VetoContainerSize.Large">
    Page content, at most 64rem wide.
</VetoContainer>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/container`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoContainer

Constrains content to a comfortable reading width and centres it in the space available. Wrap a page's content in one of these rather than letting text run the full width of a wide display.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The page content. |
| `Size` | `VetoContainerSize` | `VetoContainerSize.Medium` | How wide the content is allowed to get. |
| `Padding` | `VetoSpacing` | `VetoSpacing.Large` | Horizontal padding, so content never touches the viewport edge on small screens. |
| `Centered` | `bool` | `true` | Whether the container is centred in the space available. True by default. |
