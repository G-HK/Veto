# Veto.Navigation

`VetoLink` (active-route aware), `VetoNavMenu` (driven by a list of `VetoNavEntry`, with groups and badges), `VetoNavBar` (the same list as horizontal links that fold into a menu on small screens) and `VetoBreadcrumbs`.

Section links such as `/#services` are marked while their section is on screen: `aria-current="true"`, from a shared scroll-spy. A link to the page being shown gets `aria-current="page"`. Following one scrolls there smoothly by default - `ScrollDuration` (ms) slows it down - and `ScrollBehavior` switches that to `Instant` or `Auto` (the page's CSS decides).

`VetoNavBar` takes `Variant` (how the current page is marked: `Text`, `Underlined`, `Filled`, `Soft`, `Outlined`), `Color`, `Size`, `Gap`, `MarkColor`, `TextColor`, `BorderColor`, `BorderWidth`, `BorderStyle` and `Radius`; past those, set the `--veto-nav-bar-*` variables yourself. A `VetoNavEntry` can take its own `Color`, `BorderColor`, `BorderWidth`, `BorderStyle` and `Radius`, which win for that entry alone - in `VetoNavMenu` too, whose rows read them as the `--veto-nav-menu-*` variables.

`ItemTemplate` replaces what each entry shows - icon, label, badge - in both `VetoNavMenu` and `VetoNavBar`; the link around it, and its active state, stay the component's. A `VetoNavEntry`'s own `Content` does the same for that entry alone, ahead of the template.

Entries can also be written as `VetoNavItem` and `VetoNavGroup` children, after any `Items`: their labels can use the page's localizer or fields, an entry can sit behind an `@if` or come from a loop, and each keeps its place in the markup even when it appears later. An item's child content is its own `Content`. Groups nest in `VetoNavMenu`. `VetoBreadcrumb` children keep their markup place behind an `@if` too.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try them live in the docs site: [Link](https://veto.blackpanda.be/docs/components/link) · [Nav bar](https://veto.blackpanda.be/docs/components/nav-bar) · [Breadcrumbs](https://veto.blackpanda.be/docs/components/breadcrumbs)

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

@* The same list in an app bar: inline links, a menu below 960px. *@
<VetoNavBar Items="Nav" ScrollBehavior="VetoScrollBehavior.Smooth" ScrollDuration="1200">
    <ItemTemplate Context="entry">
        <strong>@entry.Label</strong>
    </ItemTemplate>
</VetoNavBar>

<VetoBreadcrumbs Items="Trail" />

@* The same navigation, written as children. *@
<VetoNavMenu>
    <VetoNavItem Href="/" Label="Home" Icon="@VetoIcons.Home" MatchExact="true" />
    @if (_isAdmin)
    {
        <VetoNavItem Href="/admin" Label="Admin" />   @* stays second, even when it appears later *@
    }
    <VetoNavGroup Label="Guides">
        <VetoNavItem Href="/guides/install" Label="Install" />
        <VetoNavItem Href="/status" Label="Status"><span class="dot"></span> Status</VetoNavItem>
    </VetoNavGroup>
</VetoNavMenu>

@code {
    private bool _isAdmin;

    private static readonly IReadOnlyList<VetoNavEntry> Nav =
    [
        new() { Label = "Home", Href = "/", Icon = VetoIcons.Home, MatchExact = true },
        new() { Label = "Services", Href = "/#services" },   // a section of the home page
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

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/link` and `/docs/components/nav-bar`. Source and issues: https://github.com/G-HK/Veto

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

### VetoNavBar

A horizontal navigation bar for an app bar: inline links on wide screens, folded into a menu below a breakpoint. Takes the same `VetoNavEntry` list as `VetoNavMenu`, so one list feeds the drawer, the bar and the footer - or the same `VetoNavItem` and `VetoNavGroup` children.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VetoNavEntry>` | `[]` | The entries to render. `VetoNavItem` and `VetoNavGroup` children follow them. |
| `ChildContent` | `RenderFragment?` |  | `VetoNavItem` and `VetoNavGroup` entries, drawn after `Items` in markup order, and any other content, rendered after the links. |
| `ItemTemplate` | `RenderFragment<VetoNavEntry>?` |  | Replaces each entry's contents - icon, label and badge - inline, in the dropdowns and in the collapsed menu. The link around it, its href, its active state and `aria-current` stay the component's. `Underline` applies only to the default contents. |
| `Label` | `string` | `"Main"` | The bar's accessible name, which distinguishes it from other nav landmarks. |
| `CollapseBelow` | `VetoBreakpoint` | `VetoBreakpoint.Medium` | Below this screen width the links fold into a menu. `ExtraSmall` never folds them. |
| `MenuLabel` | `string` | `"Menu"` | The accessible name of the menu button shown below the breakpoint. |
| `Variant` | `VetoVariant` | `VetoVariant.Text` | How the current page or section is marked: `Text` colours it (the default), `Underlined` adds a line under it, `Filled` and `Soft` put it on a solid or tinted pill, `Outlined` rings it. `Ghost` and `Elevated` draw as `Text`. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The colour of that mark, and of the badges. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The links' padding and text size. |
| `Gap` | `string?` |  | The space between the links: any CSS length. Defaults to the theme's smallest step. |
| `MarkColor` | `string?` |  | The mark's colour as any CSS colour, for a colour the theme does not have. Wins over `Color`. |
| `TextColor` | `string?` |  | The links' text colour, as any CSS colour - light text for a bar on a dark app bar, say. Defaults to the theme's muted text, darkening on hover. |
| `BorderColor` | `string?` |  | Every link's border colour, as any CSS colour. On its own it gives a 1px border. |
| `BorderWidth` | `string?` |  | Every link's border width, as any CSS length. On its own it draws the border in the text colour. No border by default. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | Every link's border style. |
| `Radius` | `string?` |  | Every link's corner radius, as any CSS length - `999px` for pills. Defaults to the theme's. |
| `Underline` | `VetoUnderline` | `VetoUnderline.Reveal` | The underline on each inline link: a thin line growing out from the middle of the label as it is hovered or focused, by default. |
| `UnderlineColor` | `string?` |  | The underline's colour. Defaults to the theme's accent. |
| `ScrollSpyOffset` | `int` | `96` | How far below the top of the viewport, in pixels, a section's top has to pass before the link to it counts as current - the height of a fixed app bar, plus a little. |
| `ScrollBehavior` | `VetoScrollBehavior` | `VetoScrollBehavior.Smooth` | How following a section link moves the page to that section. |
| `ScrollDuration` | `int` |  | With `Smooth`: how long the scroll to a section takes, in milliseconds - raise it for a slower scroll. 0, the default, uses the browser's own smooth scroll, whose speed cannot be set. |

### VetoNavGroup

A collapsible group of a `VetoNavMenu`, or a dropdown of a `VetoNavBar`, written as a child. Its own children are its entries.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Label` | `string` | `""` | **Required.** The text shown for the entry, and its accessible name. |
| `Icon` | `string?` |  | SVG markup for the entry's icon, normally a constant from `VetoIcons`. |
| `Color` | `string?` |  | This entry's colour, as any CSS colour: its text, and its mark while it is current. |
| `BorderColor` | `string?` |  | This entry's border colour, as any CSS colour. On its own it gives a 1px border. |
| `BorderWidth` | `string?` |  | This entry's border width, as any CSS length. On its own it draws the border in the text colour. |
| `BorderStyle` | `VetoBorderStyle?` |  | This entry's border style. |
| `Radius` | `string?` |  | This entry's corner radius, as any CSS length - `999px` for a pill. |
| `Collapsed` | `bool` |  | Starts the group closed. The reader can still open it, and a group holding the current page is always open. |
| `ChildContent` | `RenderFragment?` |  | The group's entries: `VetoNavItem` and nested `VetoNavGroup` children. |

### VetoNavItem

One link of a `VetoNavMenu` or `VetoNavBar`, written as a child rather than passed in `Items`.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Label` | `string` | `""` | **Required.** The text shown for the entry, and its accessible name. |
| `Icon` | `string?` |  | SVG markup for the entry's icon, normally a constant from `VetoIcons`. |
| `Color` | `string?` |  | This entry's colour, as any CSS colour: its text, and its mark while it is current. |
| `BorderColor` | `string?` |  | This entry's border colour, as any CSS colour. On its own it gives a 1px border. |
| `BorderWidth` | `string?` |  | This entry's border width, as any CSS length. On its own it draws the border in the text colour. |
| `BorderStyle` | `VetoBorderStyle?` |  | This entry's border style. |
| `Radius` | `string?` |  | This entry's corner radius, as any CSS length - `999px` for a pill. |
| `Href` | `string?` |  | Where the entry navigates. A fragment (`/#services`) links to a section of the page. |
| `Badge` | `string?` |  | Short trailing text - a count, a status, "new". |
| `MatchExact` | `bool` |  | Matches the current URL only exactly, rather than as a prefix. Set this on a root link such as "/", which would otherwise match every page. |
| `Disabled` | `bool` |  | Shows the entry but makes it not activatable. |
| `ChildContent` | `RenderFragment?` |  | Replaces this entry's icon, label and badge, ahead of the host's `ItemTemplate`. The link around it, its href and `aria-current` stay the host's. |

### VetoNavMenu

A vertical navigation list, normally the contents of a `VetoDrawer`. Takes its entries as data, so the same navigation can feed a drawer, a dock and a footer without being written out three times - or as `VetoNavItem` and `VetoNavGroup` children, when they need the page's members, an `@if` or markup of their own.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IReadOnlyList<VetoNavEntry>` | `[]` | The entries to render. `VetoNavItem` and `VetoNavGroup` children follow them. |
| `ItemTemplate` | `RenderFragment<VetoNavEntry>?` |  | Replaces each entry's contents - icon, label and badge; a group keeps its chevron. The link or button around it, its href, its active state and `aria-current` stay the component's. `Underline` and `IconsOnly` apply only to the default contents. |
| `ChildContent` | `RenderFragment?` |  | `VetoNavItem` and `VetoNavGroup` entries, drawn after `Items` in markup order, and any other content, rendered after the list. |
| `Label` | `string` | `"Main"` | The menu's accessible name, which distinguishes it from other nav landmarks. |
| `IconsOnly` | `bool` |  | Hides the labels and shows icons only, for when the drawer is collapsed to a rail. Labels remain in the markup as accessible names. |
| `Dense` | `bool` |  | Reduces the height of each row. |
| `Underline` | `VetoUnderline` | `VetoUnderline.None` | Gives each link the underline reveal - a thin neon line growing out from the middle of the label as the row is hovered or focused. Off by default, because a drawer already marks the current page and a menu full of moving lines is busy. |
| `UnderlineColor` | `string?` |  | The underline's colour. Defaults to the theme's accent. |
| `Accordion` | `bool` |  | When true, opening a group closes the other groups at the same level, so only one branch of the tree is open at a time. A group holding the current page stays open regardless. |
| `ScrollSpyOffset` | `int` | `96` | How far below the top of the viewport, in pixels, a section's top has to pass before an entry linking to it counts as current - the height of a fixed app bar, plus a little. |
| `ScrollBehavior` | `VetoScrollBehavior` | `VetoScrollBehavior.Smooth` | How following a section link moves the page to that section. |
| `ScrollDuration` | `int` |  | With `Smooth`: how long the scroll to a section takes, in milliseconds - raise it for a slower scroll. 0, the default, uses the browser's own smooth scroll, whose speed cannot be set. |
