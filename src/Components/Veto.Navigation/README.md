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