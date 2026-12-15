# Veto

Veto is an open source component library for Blazor projects, with no third-party package
dependencies. Developed by G-HK.

Works in any Blazor project - WebAssembly, Server, or a Blazor Web App.

Docs and live demos of every component: **<https://veto.blackpanda.be/>**

Built to be used by AI coding agents too: the docs site serves `llms.txt`, a read-only MCP server
and an agent skill (see [Using Veto with AI agents](#using-veto-with-ai-agents)).

## The Meaning of the Name

A **veto** is an official power or right to reject, block, or forbid a decision, law, or
proposal and also the act of using that power.

![The Veto docs site](assets/screenshots/home.png)

## A look at the components

|                                                                                                                            |                                                                                                                                        |
| -------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| **Gauge** - a car dashboard built from two `VetoGauge`s ([demo](https://veto.blackpanda.be/docs/components/gauge))         | **Gauge** - bands that colour the reading as it moves                                                                                  |
| ![Car dashboard gauges](assets/screenshots/gauge-car.png)                                                                  | ![Gauge with coloured bands](assets/screenshots/gauge-bands.png)                                                                       |
| **Gantt** - grouped tasks, dependencies, zoom and filters ([demo](https://veto.blackpanda.be/docs/components/gantt))       | **Table** - caption, footer and striped rows ([demo](https://veto.blackpanda.be/docs/components/table))                                |
| ![Gantt chart](assets/screenshots/gantt.png)                                                                               | ![Table](assets/screenshots/table.png)                                                                                                 |
| **Terminal box** - typed-out commands with a copy button ([demo](https://veto.blackpanda.be/docs/components/terminal-box)) | **Buttons** - filled, outlined, text, soft, underlined, ghost and elevated ([demo](https://veto.blackpanda.be/docs/components/button)) |
| ![Terminal box](assets/screenshots/terminal-box.png) | ![Button variants](assets/screenshots/buttons.png) |

## Install

Take the whole library:

```powershell
dotnet add package Veto
```

`Veto` is a meta package - it has no components of its own, it just depends on every component
package below. Take individual packages instead if you only want a few, each pulls in
`Veto.Core` and whatever else it genuinely uses, and nothing more:

```powershell
dotnet add package Veto.Buttons
dotnet add package Veto.Layout.Card
```

Then register the services and link the stylesheet:

```csharp
// Program.cs - from the meta package
builder.Services.AddVeto();

// or, with individual packages, the two that register anything:
builder.Services.AddVetoTheming();
builder.Services.AddVetoToast();
```

```html
<!-- App.razor or index.html, inside <head> -->
<script src="_content/Veto.Theming/veto-theme-init.js"></script>
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Theming

Every component styles itself from `--veto-*` CSS custom properties, so one theme changes all of
them, in light and dark. Override only the tokens you care about:

```razor
@* Once, in the layout *@
<VetoThemeProvider Theme="AppTheme" />
```

```csharp
public static readonly VetoTheme AppTheme = new()
{
    Light = new VetoPalette { Primary = "#1D4ED8", PrimaryHover = "#1E40AF" },
    Dark  = new VetoPalette { Primary = "#60A5FA", PrimaryHover = "#93C5FD", PrimaryContrast = "#0B1220" }
};
```

Themes can also change at runtime from anywhere through `IVetoThemeService.SetThemeAsync`. It all
runs in the browser, with no request to the server. The docs site's
[theme provider page](https://veto.blackpanda.be/docs/theming/provider) lets you try four custom
themes on the whole site.

Focus rings are built from the palette - a gap in the surface colour, then a solid ring in the
accent - so they follow your theme and stay at 3:1 or better. Set `BorderStrong` for the edges
of text fields and switches, and keep it at 3:1 against the surface too.

## Using Veto with AI agents

Agents get Veto's API wrong when they guess at it, so the docs site serves it in forms an agent
can read:

| What | Where |
| ---- | ----- |
| Index: setup facts and one line per package | <https://veto.blackpanda.be/llms.txt> |
| One package: its readme plus every parameter | `https://veto.blackpanda.be/llms/<PackageId>.md` |
| Everything in one file | <https://veto.blackpanda.be/llms-full.txt> |
| MCP server (read-only): `get_overview`, `get_package_docs`, `search_site` | `https://veto.blackpanda.be/mcp` |
| Agent skill `use-veto-components`: install, stylesheet, namespaces and the `Root*` rule | <https://veto.blackpanda.be/.well-known/agent-skills/index.json> |

To add the MCP server to Claude Code:

```powershell
claude mcp add --transport http veto https://veto.blackpanda.be/mcp
```

The `llms` files are generated from each package's README and its `[Parameter]` summaries by
`tools/GenerateLlmsTxt.ps1`, and CI fails when the committed copy is stale.

Contributors using Claude Code get a second skill, `add-veto-component` in
[`.claude/skills/`](https://github.com/G-HK/Veto/blob/main/.claude/skills/add-veto-component/SKILL.md).
It lists every file a new component touches, the API conventions and how to run its specs.
Other agents (Codex, Copilot and the like) are pointed to it by `AGENTS.md`.

## Packages

Each package has its own README - follow the name for what it does, how to install it
and how to use it.

| Package | Contains |
| --- | --- |
| `Veto` | Meta package: depends on everything below |
| [`Veto.Core`](https://github.com/G-HK/Veto/blob/main/src/Veto.Core/README.md) | Base classes, builders, shared enums, design tokens |
| [`Veto.Theming`](https://github.com/G-HK/Veto/blob/main/src/Veto.Theming/README.md) | `VetoThemeProvider`, `VetoThemeToggle`, `IVetoThemeService` |
| [`Veto.BlinkText`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.BlinkText/README.md) | `VetoBlinkText` |
| [`Veto.Buttons`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Buttons/README.md) | `VetoButton`, `VetoIconButton`, `VetoButtonGroup` (with `VetoButtonGroupSeparator`, `VetoButtonGroupText`), `VetoButtonReveal` |
| [`Veto.CheckBox`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.CheckBox/README.md) | `VetoCheckBox` |
| [`Veto.Code`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Code/README.md) | `VetoCode` |
| [`Veto.Cron`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Cron/README.md) | `VetoCron` and its parser, describer and scheduler |
| [`Veto.Feedback`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Feedback/README.md) | `VetoSpinner`, `VetoProgress`, `VetoSkeleton`, `VetoLoadingOverlay` |
| [`Veto.Gantt`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Gantt/README.md) | `VetoGantt` |
| [`Veto.Gauge`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Gauge/README.md) | `VetoGauge` |
| [`Veto.Handbook`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Handbook/README.md) | `VetoHandbookPage`, `VetoHandbookToc` |
| [`Veto.Icon`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Icon/README.md) | `VetoIcon` and the built-in icon set |
| [`Veto.Kbd`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Kbd/README.md) | `VetoKbd`, `VetoShortcut`, `VetoShortcutList` |
| [`Veto.MagicTextBox`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.MagicTextBox/README.md) | `VetoMagicTextBox` - collapses when the text outruns its space |
| [`Veto.Menu`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Menu/README.md) | `VetoMenu`, `VetoMenuItem`, `VetoMenuLabel`, `VetoMenuDivider`, `VetoAppBarMenu`, `VetoAppBarMenuSpacer`, `VetoContextMenu` |
| [`Veto.Navigation`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Navigation/README.md) | `VetoLink`, `VetoNavMenu`, `VetoNavBar`, `VetoBreadcrumbs`, `VetoBreadcrumb` |
| [`Veto.RadioGroup`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.RadioGroup/README.md) | `VetoRadioGroup`, `VetoRadio` |
| [`Veto.NumberInput`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.NumberInput/README.md) | `VetoNumberInput` |
| [`Veto.Rating`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Rating/README.md) | `VetoRating` |
| [`Veto.Responsive`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Responsive/README.md) | `VetoBreakpointProvider` |
| [`Veto.Select`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Select/README.md) | `VetoSelect`, `VetoKeyedSelect`, `VetoMultiSelect` |
| [`Veto.Slider`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Slider/README.md) | `VetoSlider` |
| [`Veto.Switch`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Switch/README.md) | `VetoSwitch` |
| [`Veto.Table`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Table/README.md) | `VetoTable`, `VetoTableSortHeader` |
| [`Veto.Tabs`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Tabs/README.md) | `VetoTabs`, `VetoTab` |
| [`Veto.TerminalBox`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.TerminalBox/README.md) | `VetoTerminalBox`, `VetoTerminalLine` |
| [`Veto.TextBox`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.TextBox/README.md) | `VetoTextBox`, `VetoTextArea` |
| [`Veto.Tilt`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Tilt/README.md) | `VetoTilt3D` |
| [`Veto.Toast`](https://github.com/G-HK/Veto/blob/main/src/Components/Veto.Toast/README.md) | `VetoToastHost`, `IVetoToastService` |
| [`Veto.Layout.AspectRatio`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.AspectRatio/README.md) | `VetoAspectRatio` |
| [`Veto.Layout.Card`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.Card/README.md) | `VetoCard` and its composed sections |
| [`Veto.Layout.Container`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.Container/README.md) | `VetoContainer` |
| [`Veto.Layout.Divider`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.Divider/README.md) | `VetoDivider` |
| [`Veto.Layout.Grid`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.Grid/README.md) | `VetoGrid`, `VetoGridItem` |
| [`Veto.Layout.Spacer`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.Spacer/README.md) | `VetoSpacer` |
| [`Veto.Layout.Stack`](https://github.com/G-HK/Veto/blob/main/src/Components/Layout/Veto.Layout.Stack/README.md) | `VetoStack` |
| [`Veto.Layouts.Shell`](https://github.com/G-HK/Veto/blob/main/src/Layouts/Veto.Layouts.Shell/README.md) | `VetoLayout`, `VetoAppBar`, `VetoDrawer`, `VetoMainContent`, `VetoFooter` |
| [`Veto.Layouts.Dashboard`](https://github.com/G-HK/Veto/blob/main/src/Layouts/Veto.Layouts.Dashboard/README.md) | `VetoDashboard`, `VetoDashboardTile` |
| [`Veto.Layouts.DashboardLayout`](https://github.com/G-HK/Veto/blob/main/src/Layouts/Veto.Layouts.DashboardLayout/README.md) | `VetoDashboardLayout`: a ready-made dashboard page layout |
| [`Veto.Layouts.Dock`](https://github.com/G-HK/Veto/blob/main/src/Layouts/Veto.Layouts.Dock/README.md) | `VetoDock`, `VetoDockItem` |
| [`Veto.Layouts.DockLayout`](https://github.com/G-HK/Veto/blob/main/src/Layouts/Veto.Layouts.DockLayout/README.md) | `VetoDockLayout`: a ready-made dock page layout |
| [`Veto.Layouts.DocsLayout`](https://github.com/G-HK/Veto/blob/main/src/Layouts/Veto.Layouts.DocsLayout/README.md) | `VetoDocsLayout`: a ready-made documentation page layout |

Each package has its own version and is released on its own (see [Releasing](#releasing)).

## Repository layout

```
src/
  Veto/                     meta package
  Veto.Core/
  Veto.Theming/
  Components/
    Veto.Buttons/  Veto.Icon/  Veto.Gantt/  ...
    Layout/
      Veto.Layout.Card/  Veto.Layout.Grid/  ...
  Layouts/
    Veto.Layouts.Shell/  Veto.Layouts.DocsLayout/  ...
VetoWeb/                    the docs and demo site, live at https://veto.blackpanda.be/
tests/Veto.Tests.E2E/       Playwright specs
docs/                       concept, contributing, roadmap
tools/                      package checks and the llms.txt generator
.claude/skills/             the contributor skill for Claude Code
```

One project per package - that is the only way NuGet packs, so the folder name and the package
id are deliberately kept identical.

## Releasing

Every package carries its own `<Version>` in its `.csproj` and is released on its own:

1. Bump `<Version>` in the `.csproj` of each package that changed, and commit it to `main`.
2. Move `Production` to that commit: `git push origin main:Production`.
3. In GitHub Actions, run the **release** workflow on `Production` and type the packages to
   release - `Veto.Gantt`, several separated by commas, or `all`. Tick "Run the E2E tests" if
   the release should prove itself first.

Only the packages named are built and packed. The workflow stops before building if a name is
wrong or a version is already on nuget.org, and before publishing if a package depends on a Veto
package version that is neither on nuget.org nor in the same release. It then pushes to
nuget.org via Trusted Publishing and tags each package, e.g. `Veto.Gantt-v2.0.2`.

A package's dependencies on other Veto packages are "this version or newer", so one package can
move ahead of the rest. Release `Veto` as well when everyone installing the whole library
should get the new version by default.
