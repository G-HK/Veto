# Veto.Layout.Spacer

Fixed space between two elements, or, inside a flex row, a spring that pushes what follows to the far end.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/stack>

## Install

```powershell
dotnet add package Veto.Layout.Spacer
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
<div style="display: flex">
    <span>My app</span>
    <VetoSpacer />
    <span>Pushed to the far end</span>
</div>

<p>First paragraph.</p>
<VetoSpacer Size="VetoSpacing.Large" />
<p>Second paragraph, a large step below.</p>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/layouts/shell`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoSpacer

Space between siblings. With no `Size` it takes whatever room is going, which pushes the items either side of it apart - the usual way to send one item in a toolbar to the far end. Give it a size and it becomes a fixed gap instead.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Size` | `VetoSpacing` | `VetoSpacing.None` | A fixed size from the spacing scale. Left at `None` the spacer is flexible and absorbs the free space instead. |
