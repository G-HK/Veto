# Veto.Layout.AspectRatio

A box that keeps a width-to-height ratio at any width - for images, video, maps and embeds that would otherwise collapse or jump while they load.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/aspect-ratio>

## Install

```powershell
dotnet add package Veto.Layout.AspectRatio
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
@* 16:9 by default; the box takes the full width and derives its height. *@
<VetoAspectRatio>
    <iframe src="https://www.youtube-nocookie.com/embed/..." title="Intro video"></iframe>
</VetoAspectRatio>

@* A square, the photo letterboxed rather than cropped. *@
<VetoAspectRatio Ratio="1" Fit="VetoAspectFit.Contain" RootWidth="8rem">
    <img src="me.jpg" alt="Profile photo" />
</VetoAspectRatio>
```

Every direct child is stretched over the box, so content can never make it taller than its ratio. Several children stack, which is how a caption goes over an image.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/aspect-ratio`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoAspectRatio

A box that keeps a width-to-height ratio as its width changes - for images, video, maps and embeds that would otherwise collapse or jump while they load. Takes the full width it is given and derives its height from `Ratio`.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Ratio` | `double` | `16d / 9` | Width divided by height. Defaults to 16:9; write `Ratio="4.0 / 3"`, `Ratio="1"` for a square, or `Ratio="9.0 / 16"` for portrait. Must be greater than zero. |
| `Fit` | `VetoAspectFit` | `VetoAspectFit.Cover` | How an image or video child fills the box. |
| `ChildContent` | `RenderFragment?` |  | The media, or anything else, to hold at the ratio. |
