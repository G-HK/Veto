# Veto.Layout.Card

A card surface for grouping related content, with optional composed sections: header, title, description, content and footer.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/card>

## Install

```powershell
dotnet add package Veto.Layout.Card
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
<VetoCard Padding="VetoSpacing.None">
    <VetoCardHeader>
        <VetoCardTitle>Deploy to production</VetoCardTitle>
        <VetoCardDescription>Three commits are waiting.</VetoCardDescription>
    </VetoCardHeader>

    <VetoCardContent>
        <p>Deploying runs the full test suite first.</p>
    </VetoCardContent>

    <VetoCardFooter Justify="VetoJustify.End">
        Footer actions go here.
    </VetoCardFooter>
</VetoCard>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/card`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoCard

A surface that groups related content, with optional header and footer regions. The general-purpose content box - dashboard tiles, list rows, panels.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The card's main content. |
| `Header` | `RenderFragment?` |  | Content for the header region. Takes precedence over `Title`. |
| `Footer` | `RenderFragment?` |  | Content for the footer region - actions, metadata. |
| `Title` | `string?` |  | A plain-text heading, rendered when no `Header` is given. |
| `Elevation` | `VetoElevation` | `VetoElevation.Outlined` | How much the card lifts off the page. |
| `Padding` | `VetoSpacing` | `VetoSpacing.Large` | Padding inside each region. |
| `OnClick` | `EventCallback<MouseEventArgs>` |  | Raised when an interactive card is activated by click, Enter or Space. |
| `Disabled` | `bool` |  | Disables an interactive card. Has no effect on a plain one. |

### VetoCardContent

The main content of a composed `VetoCard`.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The content. |

### VetoCardDescription

The supporting line inside a `VetoCardHeader` - muted, one size down from the title. Put it after the title for a subtitle, or before it for a label above a figure.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The description's content. |

### VetoCardFooter

The footer of a composed `VetoCard` - typically the card's actions.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The footer's content. |
| `Justify` | `VetoJustify` | `VetoJustify.Start` | How the footer's children are distributed along the row. |
| `Bordered` | `bool` |  | When true a hairline runs above the footer, separating it from the content. |

### VetoCardHeader

The header of a composed `VetoCard` - normally a `VetoCardTitle` and a `VetoCardDescription`, and whatever else belongs beside them.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The header's content. |
| `Bordered` | `bool` |  | When true a hairline runs under the header, separating it from the content. |

### VetoCardTitle

The title inside a `VetoCardHeader`.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The title's content. |
| `Level` | `int` | `3` | Heading level 1-6, or 0 for a plain `div` that is not a heading at all. |
| `Display` | `bool` |  | When true the title is rendered at display size, for the figure on a statistic tile. |
