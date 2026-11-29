# Veto.Layout.Divider

A horizontal or vertical rule between pieces of content.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/divider>

## Install

```powershell
dotnet add package Veto.Layout.Divider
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
<span>Above</span>
<VetoDivider />
<span>Below</span>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/divider`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoDivider

A rule that separates content. With a `Label` or child content the rule breaks to make room for it; without one it renders as a plain `<hr>`.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Orientation` | `VetoOrientation` | `VetoOrientation.Horizontal` | Which way the rule itself runs - horizontal by default, separating stacked content. A vertical divider needs a parent that gives it a height. |
| `Label` | `string?` |  | Text to sit in a gap in the rule. |
| `ChildContent` | `RenderFragment?` |  | Content to sit in a gap in the rule. Takes precedence over `Label`. |
