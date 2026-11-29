# Veto.Navigation

`VetoLink` (active-route aware), `VetoNavMenu` (driven by a list of `VetoNavEntry`, with groups and badges) and `VetoBreadcrumbs`.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try them live in the docs site: [Link](https://veto.blackpanda.be/docs/components/link) · [Breadcrumbs](https://veto.blackpanda.be/docs/components/breadcrumbs)

## Install

```powershell
dotnet add package Veto.Navigation
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Navigation
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoNavMenu Items="Nav" />

<VetoBreadcrumbs Items="Trail" />

@code {
    private static readonly IReadOnlyList<VetoNavEntry> Nav =
    [
        new() { Label = "Home", Href = "/", Icon = VetoIcons.Home },
        new() { Label = "Docs", Href = "/docs" }
    ];

    private static readonly VetoBreadcrumbItem[] Trail =
    [
        new("Home", "/", VetoIcons.Home),
        new("Docs", "/docs"),
        new("Breadcrumbs")          // no Href: this is where you are
    ];
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/link`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoBreadcrumb

One step of a `VetoBreadcrumbs` trail, written as a child rather than passed in a list.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Label` | `string?` |  | The step's text. Ignored when `ChildContent` is given. |
| `Href` | `string?` |  | Where the step goes. Null renders it as text instead of a link. |
| `Icon` | `string?` |  | SVG markup drawn before the label, normally a constant from `VetoIcons`. |
| `Disabled` | `bool` |  | When true the step is drawn as text even if it carries an `Href`. |
| `ChildContent` | `RenderFragment?` |  | The step's content, for anything a plain label cannot say. |

### VetoBreadcrumbs

A trail of steps showing where you are, with the last step marked as the current one.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VetoBreadcrumbItem>?` |  | The steps, in order from the root of the trail to where you are now. |
| `ChildContent` | `RenderFragment?` |  | `VetoBreadcrumb` children, for steps that need markup of their own. |
| `Separator` | `string` | `"/"` | What is drawn between two steps when no icon or fragment is given. |
| `SeparatorIcon` | `string?` |  | SVG markup drawn between two steps, normally a constant from `VetoIcons`. Beats `Separator`. |
| `SeparatorContent` | `RenderFragment?` |  | Arbitrary markup drawn between two steps. Beats both `SeparatorIcon` and `Separator`. |
| `MaxItems` | `int` |  | The most steps to show before the middle collapses into a single expand button. Zero - the default - never collapses. |
| `ItemsBeforeCollapse` | `int` | `1` | How many steps stay visible at the start of a collapsed trail. |
| `ItemsAfterCollapse` | `int` | `1` | How many steps stay visible at the end of a collapsed trail. |
| `CollapsedSeparator` | `string` | `"…"` | What the expand button shows in place of the hidden steps. |
| `ExpandLabel` | `string` | `"Show the rest of the trail"` | Accessible name for the expand button. |
| `AriaLabel` | `string` | `"Breadcrumb"` | The trail's accessible name. Leave it as "Breadcrumb" for navigation; rename it when the trail is something else, so it is not announced as navigation it is not. |
| `LinkCurrent` | `bool` |  | When true the last step is a link like any other. Off by default: the last step is where you already are, and a link to the current page is noise. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The trail's size. |
| `OnItemClick` | `EventCallback<VetoBreadcrumbItem>` |  | Raised when a step is activated, with the step's item. |

### VetoLink

A text link that starts bare and reveals a thin neon underline, growing from the middle, when the pointer or the keyboard reaches it.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The link's text. |
| `Href` | `string?` |  | Where the link goes. |
| `Underline` | `VetoUnderline` | `VetoUnderline.Reveal` | How the underline behaves. |
| `UnderlineColor` | `string?` |  | The underline's colour - any CSS colour. Defaults to the theme's accent. |
| `Inherit` | `bool` |  | Takes its colour from the surrounding text instead of the accent. |
| `Target` | `string?` |  | The link's `target`. |
| `Rel` | `string?` |  | The link's `rel`. Left alone a link opening in a new tab is given `noopener noreferrer`, because the page it opens can otherwise reach back through `window.opener`. |
| `MatchExact` | `bool` |  | Matches the current URL exactly rather than as a prefix. Needed on a link to "/", which every other path would otherwise start with. |

### VetoNavMenu

A vertical navigation list, normally the contents of a `VetoDrawer`. Takes its entries as data rather than markup, so the same navigation can feed a drawer, a dock and a footer without being written out three times.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VetoNavEntry>` | `[]` | The entries to render. |
| `ChildContent` | `RenderFragment?` |  | Extra content rendered after the list. |
| `Label` | `string` | `"Main"` | The menu's accessible name, which distinguishes it from other nav landmarks. |
| `IconsOnly` | `bool` |  | Hides the labels and shows icons only, for when the drawer is collapsed to a rail. Labels remain in the markup as accessible names. |
| `Dense` | `bool` |  | Reduces the height of each row. |
| `Underline` | `VetoUnderline` | `VetoUnderline.None` | Gives each link the underline reveal - a thin neon line growing out from the middle of the label as the row is hovered or focused. Off by default, because a drawer already marks the current page and a menu full of moving lines is busy. |
| `UnderlineColor` | `string?` |  | The underline's colour. Defaults to the theme's accent. |
| `Accordion` | `bool` |  | The effect class for the label, or null when the underline is off. |
