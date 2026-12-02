# Veto.NumberInput

A number field with stepper buttons, `Min`/`Max`/`Step`, clamping and keyboard stepping, bound to any numeric type - or its nullable form, where an empty field is null.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/number-input>

## Install

```powershell
dotnet add package Veto.NumberInput
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.NumberInput
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoNumberInput TValue="int" Label="Quantity" Min="1" Max="10" @bind-Value="_quantity" />

<VetoNumberInput TValue="decimal" Label="Price" Min="0" Step="0.5" Format="0.00" Prefix="$"
                 Steppers="VetoNumberSteppers.Stacked" @bind-Value="_price" />

@* Optional: empty is null. Clamp off rejects out-of-range values with a validation message. *@
<VetoNumberInput TValue="int?" Label="Age" Min="0" Max="130" Clamp="false" @bind-Value="_age" />
```

It is an ARIA `spinbutton` on a text input, not a native number input, so it behaves the same in every browser and reads numbers in the current (or given) `Culture`. Arrow Up/Down step by `Step`; Page Up/Down and Shift+arrows by `LargeStep` (ten steps by default). Typed text is committed on Enter or blur.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/number-input`. Source and issues: https://github.com/G-HK/Veto
