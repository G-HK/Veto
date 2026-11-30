# Veto.CheckBox

A check box bound to a `bool`, or - bound to a `bool?` with `ThreeState` - a three-state one whose indeterminate value (`null`) means "some of these". It shares `VetoSwitch`'s state machine, in a square skin.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/check-box>

## Install

```powershell
dotnet add package Veto.CheckBox
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.CheckBox
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoCheckBox TValue="bool" Label="Remember me" @bind-Value="_remember" />

@* Three states: off, on, indeterminate (null). *@
<VetoCheckBox TValue="bool?" ThreeState="true" Label="Archived" @bind-Value="_archived" />
```

It is always an ARIA `checkbox`, so the indeterminate state is announced as `mixed`. Space toggles it. `Order`, the state texts, `BeforeChange`, `Loading`, `Color`, `Size` and `Variant` work exactly as on `VetoSwitch`.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/check-box`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoCheckBox<TValue>

A check box bound to `bool`, or to `bool`? with `ThreeState` for checked / unchecked / indeterminate (null) - the "some of these" state of a select-all box.

Inherits `VetoToggleBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `CheckedIcon` | `string?` | `VetoIcons.Check` | The mark shown when checked. |
| `IndeterminateIcon` | `string?` | `VetoIcons.Minus` | The mark shown when indeterminate. |
| `Bordered` | `bool` | `true` | Whether the box draws a border. Off, it keeps the border's space and paints it transparent; focus still shows as a ring, and an invalid field still turns red. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | The border's line: solid, dashed, dotted or double. |
| `BorderColor` | `string?` |  | The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win. |
| `BorderWidth` | `string?` |  | The border's width, as a CSS length such as `2px`. Null keeps the default. |
| `Background` | `string?` |  | The box's background, as any CSS background - a colour, a gradient. Null keeps the variant's. |
