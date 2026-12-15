---
name: add-veto-component
description: Use when adding a Veto component or package, or changing a component's parameters, README or docs page. 
Lists every file a component touches, the API conventions, and how to test it.
---

# Add or change a Veto component

For using Veto in an app, see `VetoWeb/VetoWeb/WellKnown/agent-skills/use-veto-components/SKILL.md`.
This skill is for building Veto itself. Model a new package on `Veto.NumberInput` (commit 2b01f03).

## Checklist for a new package `Veto.X` with `VetoX`

1. **Package**: `src/Components/Veto.X/`. Page frames go in `src/Layouts/Veto.Layouts.X/` instead.
   - `Veto.X.csproj`: `PackageId`, `Version`, `Description`, `RootNamespace` `Veto.Components.X`, and a
     reference to `Veto.Core`. Shared metadata (icon, license, readme, TFMs) comes from `src/Directory.Build.props`.
   - `VetoX.razor`, `VetoX.razor.cs`, `VetoX.razor.css`, `_Imports.razor`.
   - `README.md`: this becomes the nuget.org page and `llms/Veto.X.md`.
2. **Register it**: `Veto.slnx`, a reference in `src/Veto/Veto.csproj`, a `@using` in `src/Veto/_Imports.razor`,
   and the package list in `tools/CheckPackageContainsStaticAssets.ps1`.
3. **Docs page**: `VetoWeb/VetoWeb.Client/Pages/Docs/Components/XDocs.razor`
   (`@page "/docs/components/x"`, `@rendermode InteractiveWebAssembly`, `<DocsPage>` with one `<DemoBlock TestId Code>` per demo).
   Also add an entry in `VetoWeb/VetoWeb.Client/DocsNav.cs` and a `@using` in `VetoWeb/VetoWeb.Client/_Imports.razor`.
4. **Readme.md** package table row, and the component's row in `docs/Roadmap.md` set to **done**.
5. **Run `pwsh tools/GenerateLlmsTxt.ps1`**. It writes `llms.txt`, `llms/*.md` and `llms-full.txt` from the READMEs and
   `[Parameter]` summaries. Never hand-edit them. CI fails when they are stale.
6. **Specs**: `tests/Veto.Tests.E2E/VetoXTests.cs`, a `VetoPageTest` that uses `GotoComponentAsync(route)` and `Component(testId)`.

## Conventions

- Inherit `VetoComponentBase`, or `VetoInputBase<T>` for inputs. Nothing under `src/` takes a package dependency.
  Expose a delegate instead (see `VetoCron.Describer`).
- Box parameters are prefixed `Root` (`RootWidth`, `RootPadding`). A `[Parameter]` must not share a name with
  one on the base classes, case-insensitively: Blazor throws on first render.
- Ship every option as a parameter with a sensible default. Prefer nested children over named `RenderFragment` slots.
- Colours, sizes and variants are enums (`VetoColor`, `VetoSize`, `VetoVariant`). Icons are `VetoIcons` constants.
- Every docs `Code` snippet shows the lists and models it binds in its own `@code { }`.
- A demo's test ids must not reuse ids the component emits: `x` with `ShowValue` already renders `x-value`, so use `x-output`.
- Specs never assert a literal colour, because the docs site has its own theme. Compare against the resolved token.
- Anything a component sets up after its first render (JS handlers, stores) needs its own `data-*` signal for specs to wait on.

## Testing

- Run only the component's specs: `env -u BROWSER dotnet test tests/Veto.Tests.E2E -c Release --filter "FullyQualifiedName~VetoXTests"`.
  Keep the full suite for checkpoints, or for changes to `Veto.Core`, tokens or the shell.
- If a run was killed, stop any leftover `dotnet ... veto-e2e-publish\VetoWeb.dll` on port 5177 first.
  Otherwise later runs test that stale build.

## Never without being asked

Bump an existing package's `<Version>`, commit, push, or run CI/CD.