# Veto.Responsive

`VetoBreakpointProvider` measures the viewport and cascades the current `VetoBreakpoint` to every component inside it, so markup - not just styling - can change with the screen size.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/breakpoint-provider>

## Install

```powershell
dotnet add package Veto.Responsive
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Responsive
```

Wrap the app once, for example in `MainLayout.razor`:

```razor
<VetoBreakpointProvider>
    @Body
</VetoBreakpointProvider>
```

## Usage

Any component inside reads it as a cascading parameter. It is `null` until the browser has been measured (while prerendering), so treat null as unknown:

```razor
@if (Breakpoint is >= VetoBreakpoint.Medium)
{
    <FullTable Rows="Rows" />
}
else
{
    <CompactList Rows="Rows" />
}

@code {
    [CascadingParameter]
    public VetoBreakpoint? Breakpoint { get; set; }
}
```

| Breakpoint | From |
| --- | --- |
| `ExtraSmall` | 0px |
| `Small` | 640px |
| `Medium` | 960px |
| `Large` | 1280px |

The enum is ordered, so `>=` and `<` compare widths. Components re-render only when a breakpoint is crossed, never once per pixel of a resize. `BreakpointChanged` reports the same value to the provider's own parent.

Prefer CSS media queries for purely visual changes; use this when the markup itself has to differ.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/breakpoint-provider`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoBreakpointProvider

Measures the viewport and cascades the current `VetoBreakpoint` to everything inside it, read with `[CascadingParameter] public VetoBreakpoint? Breakpoint { get; set; }`. The value is null until measured (while prerendering). Renders no element of its own.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The components that read the breakpoint. |
| `BreakpointChanged` | `EventCallback<VetoBreakpoint>` |  | Raised when the breakpoint is first measured and whenever it changes after that. |
