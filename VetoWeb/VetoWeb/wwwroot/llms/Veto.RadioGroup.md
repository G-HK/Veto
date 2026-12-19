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

@* Several choices: check boxes in the group's style, bound to a list. *@
<VetoRadioGroup Label="Toppings" Multiple="true" MaxSelected="3" Items="_toppings" @bind-Values="_chosen" />

@code { IReadOnlyList<string> _chosen = []; }
```

The options are native radio inputs sharing one `name`, so the browser supplies the keyboard: one Tab stop for the group, arrow keys to move and select, disabled options skipped. A `VetoRadio` with child content can carry any markup as its label.

With `Multiple` they are native check boxes instead, in an ARIA `group`: Tab reaches each one and Space toggles it. The choice binds through `@bind-Values` (an `IReadOnlyList<TValue>` in pick order), validation follows that list, and `MaxSelected` disables the rest once the limit is reached.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/radio-group`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoRadio<TValue>

One option of a `VetoRadioGroup<TValue>`. Renders nothing outside a group.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Value` | `TValue` | `default!` | **Required.** The value the group takes when this option is chosen. |
| `Label` | `string?` |  | The option's text. |
| `ChildContent` | `RenderFragment?` |  | Markup for the option's label, in place of `Label`. |
| `Disabled` | `bool` |  | Disables this option alone. A disabled group disables them all. |

### VetoRadioGroup<TValue>

One choice out of several, generic over the value type. Options are `VetoRadio<TValue>` children - each can carry markup of its own - or generated from `Items`, or both.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The options, as `VetoRadio<TValue>` children. Rendered after any `Items`. |
| `Items` | `IEnumerable<TValue>?` |  | Options generated from data, one radio per item. |
| `ItemText` | `Func<TValue, string>?` |  | The label of an `Items` option. Defaults to its `ToString()`. |
| `ItemDisabled` | `Func<TValue, bool>?` |  | Whether an `Items` option is disabled. |
| `Orientation` | `VetoOrientation` | `VetoOrientation.Vertical` | Options in a column (the default) or a wrapping row. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the selected option. |
| `Bordered` | `bool` | `true` | Whether the radio circles draw a border. Off, it keeps the border's space and paints it transparent; focus still shows as a ring, and an invalid field still turns red. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | The border's line: solid, dashed, dotted or double. |
| `BorderColor` | `string?` |  | The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win. |
| `BorderWidth` | `string?` |  | The border's width, as a CSS length such as `2px`. Null keeps the default. |
| `Background` | `string?` |  | The radio circles's background, as any CSS background - a colour, a gradient. Null keeps the variant's. |
| `AriaLabel` | `string?` |  | The accessible name when there is no `Label`. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. Single choice only; see `ValuesChanged`. |
| `Multiple` | `bool` |  | Any number of options can be chosen: they render as check boxes in the group's style, the group becomes an ARIA `group`, and the choice binds through `@bind-Values` instead of `@bind-Value`. |
| `Values` | `IReadOnlyList<TValue>?` |  | The chosen options with `Multiple`, in the order they were chosen. Use `@bind-Values`. |
| `ValuesChanged` | `EventCallback<IReadOnlyList<TValue>>` |  | Raised with the new list when `Values` changes. |
| `ValuesExpression` | `Expression<Func<IReadOnlyList<TValue>>>?` |  | Identifies the bound list for validation. Set by `@bind-Values`. |
| `MaxSelected` | `int?` |  | With `Multiple`, the most options that can be chosen; the rest disable once it is reached. Null for no limit. |
