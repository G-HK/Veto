# Veto.RadioGroup

One choice out of several, generic over the value type - an enum, a string, an id. Options are `VetoRadio` children, generated from `Items`, or both.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/radio-group>

## Install

```powershell
dotnet add package Veto.RadioGroup
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.RadioGroup
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoRadioGroup Label="Plan" @bind-Value="_plan">
    <VetoRadio Value="Plan.Free" Label="Free" />
    <VetoRadio Value="Plan.Pro" Label="Pro" />
    <VetoRadio Value="Plan.Enterprise" Label="Enterprise" Disabled="true" />
</VetoRadioGroup>

<VetoRadioGroup Label="Size" Orientation="VetoOrientation.Horizontal"
                Items="_sizes" ItemText="s => s.ToUpperInvariant()" @bind-Value="_size" />
```

The options are native radio inputs sharing one `name`, so the browser supplies the keyboard: one Tab stop for the group, arrow keys to move and select, disabled options skipped. A `VetoRadio` with child content can carry any markup as its label.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/radio-group`. Source and issues: https://github.com/G-HK/Veto
