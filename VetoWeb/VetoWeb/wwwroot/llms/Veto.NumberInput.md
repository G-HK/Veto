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

## API reference

### VetoNumberInput<TValue>

A number field with stepper buttons, `Min`/`Max`/`Step`, clamping and keyboard stepping, bound to any numeric type - `int`, `decimal`, `double` and the rest - or its nullable form, where an empty field is null.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Min` | `double?` |  | The smallest value. Null for no lower bound. |
| `Max` | `double?` |  | The largest value. Null for no upper bound. |
| `Step` | `double` | `1` | How far one step moves - a stepper click or Arrow Up/Down. |
| `LargeStep` | `double?` |  | How far Page Up/Down and Shift+arrows move. Defaults to ten steps. |
| `Clamp` | `bool` | `true` | Pull a typed value outside `Min`..`Max` back inside it. Off, an out-of-range value is rejected with a validation message instead. Steppers always stay inside the range. |
| `SnapToStep` | `bool` |  | Round every committed value to the nearest step, counted from `Min` (or zero). |
| `Format` | `string?` |  | A .NET numeric format for the shown value, e.g. `N2` or `0.0`. Typed text is read back in the same culture. |
| `Culture` | `CultureInfo?` |  | The culture to show and read numbers in. Defaults to the current culture. |
| `Steppers` | `VetoNumberSteppers` | `VetoNumberSteppers.Split` | Where the stepper buttons go: either side of the field, stacked at its end, or none. |
| `Prefix` | `string?` |  | Text inside the field before the number, such as a currency sign. |
| `Suffix` | `string?` |  | Text inside the field after the number, such as a unit. |
| `Bordered` | `bool` | `true` | Whether the field draws a border. Off, it keeps the border's space and paints it transparent; focus still shows as a ring, and an invalid field still turns red. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | The border's line: solid, dashed, dotted or double. |
| `BorderColor` | `string?` |  | The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win. |
| `BorderWidth` | `string?` |  | The border's width, as a CSS length such as `2px`. Null keeps the default. |
| `Background` | `string?` |  | The field's background, as any CSS background - a colour, a gradient. Null keeps the variant's. |
| `IncreaseLabel` | `string` | `"Increase"` | The increase button's accessible name. |
| `DecreaseLabel` | `string` | `"Decrease"` | The decrease button's accessible name. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. |
