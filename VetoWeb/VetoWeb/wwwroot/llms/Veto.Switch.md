# Veto.Switch

A toggle switch. It is two-state on a `bool` and three-state on a `bool?`.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/switch>

## Install

```powershell
dotnet add package Veto.Switch
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Switch
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoSwitch TValue="bool"
            Label="Email notifications"
            HelperText="We will only mail you about things you asked for."
            @bind-Value="_notify" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/switch`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoSwitch<TValue>

A sliding on/off control, and - bound to a `bool`? with `VetoToggleBase .ThreeState` set - a three-state one that also carries an indeterminate value for "not answered yet".

Inherits `VetoToggleBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ShowIcons` | `bool` |  | When true the thumb carries an icon for the current state. |
| `OnIcon` | `string?` | `VetoIcons.Check` | Thumb icon shown in the on state when `ShowIcons` is set. |
| `OffIcon` | `string?` | `VetoIcons.Close` | Thumb icon shown in the off state when `ShowIcons` is set. |
| `IndeterminateIcon` | `string?` | `VetoIcons.Minus` | Thumb icon shown in the indeterminate state when `ShowIcons` is set. |

### VetoToggleBase<TValue>

The state machine `VetoSwitch ` and `VetoCheckBox` share: a control bound to `bool` for on/off, or to `bool`? with `ThreeState` for off/on/indeterminate (null). It owns the cycle order, the state texts, the `BeforeChange` veto and busy state, and the route through InputBase's change pipeline; a derived control supplies only its markup, role and keys.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ThreeState` | `bool` |  | When true the switch cycles through three states - off, on and indeterminate - instead of two. Requires `TValue` to be `bool`?; the indeterminate state is `null`. |
| `Order` | `VetoSwitchOrder` | `VetoSwitchOrder.OffOnIndeterminate` | The order a three-state switch walks its states in. Ignored when `ThreeState` is false. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent the control takes when it is on. |
| `LabelPlacement` | `VetoSwitchLabelPlacement` | `VetoSwitchLabelPlacement.End` | Which side of the control the label sits on. |
| `ShowStateText` | `bool` |  | When true the current state's text is rendered beside the control. |
| `OnText` | `string` | `"On"` | Text for the on state. Used by `ShowStateText`, and as the accessible name when no `Label` is supplied. |
| `OffText` | `string` | `"Off"` | Text for the off state. |
| `IndeterminateText` | `string` | `"Indeterminate"` | Text for the indeterminate state. |
| `BeforeChange` | `Func<bool?, Task<bool>>?` |  | Asked before every change, with the state the switch is about to take. Return false to keep the current state - after a confirmation the user declined, or a save that failed. While it runs the switch is busy: it ignores further input and shows a spinner in the thumb. |
| `Loading` | `bool` |  | Shows the busy state without a `BeforeChange` - for a switch whose value is being loaded or saved elsewhere. Input is ignored while it is set. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. |
