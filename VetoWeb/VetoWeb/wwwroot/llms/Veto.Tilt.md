# Veto.Tilt

A wrapper that tilts its content in 3D toward the pointer on hover.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/tilt>

## Install

```powershell
dotnet add package Veto.Tilt
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Tilt
@using Veto.Components.Layout
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoTilt3D>
    <VetoCard Title="Hover me" Elevation="VetoElevation.Raised">
        The whole card is the tilt surface.
    </VetoCard>
</VetoTilt3D>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/tilt`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoTilt3D

Tilts its content in three dimensions as the pointer moves across it, as though the surface were being pushed. Wrap anything: a card, an image, a whole panel.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The content to tilt. |
| `MaxTilt` | `double` | `12` | How far the surface tilts at the edges, in degrees. Small values read as depth; past roughly 20 it starts to look like a fairground mirror. |
| `Perspective` | `string` | `"1000px"` | The depth of the perspective, as a CSS length. Shorter values exaggerate the effect because the vanishing point is nearer the surface. |
| `Scale` | `double` | `1.02` | How much the surface grows while the pointer is over it. 1 leaves it unscaled. |
| `Glare` | `bool` |  | Adds a soft highlight that follows the pointer, like light across a glossy surface. |
| `Reset` | `bool` | `true` | Whether the surface returns to flat when the pointer leaves. True by default. |
| `ResetDuration` | `int` | `400` | How long the surface takes to settle when the pointer leaves, in milliseconds. |
| `Reverse` | `bool` |  | When true the surface leans towards the pointer instead of being pushed away from it - as though it were being pulled. |
| `Axis` | `VetoTiltAxis` | `VetoTiltAxis.Both` | Limits the tilt to one axis: left-right only, or up-down only. |
| `Disabled` | `bool` |  | Turns the effect off while leaving the content and its layout untouched. |
