# Veto.Slider

A slider for any numeric type, with marks, snapping and an optional second thumb for ranges.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/slider>

## Install

```powershell
dotnet add package Veto.Slider
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Slider
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoSlider TValue="int"
            Label="Volume"
            ShowValue="true"
            Suffix="%"
            @bind-Value="_volume" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/slider`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoSlider<TValue>

A value picked by dragging along a rail. Bound to one number by default; set `Range` and it grows a second thumb and picks a span between two numbers.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Min` | `TValue` | `TValue.Zero` | The low end of the scale. |
| `Max` | `TValue` | `TValue.CreateSaturating(100)` | The high end of the scale. |
| `Step` | `TValue` | `TValue.One` | The smallest change a drag or an arrow key can make. |
| `Range` | `bool` |  | When true the slider has two thumbs and picks a span: `Value` is the low end and `UpperValue` the high end. |
| `UpperValue` | `TValue` | `TValue.CreateSaturating(100)` | The high end of the selected span. Use `@bind-UpperValue`. Ignored unless `Range` is set. |
| `UpperValueChanged` | `EventCallback<TValue>` |  | Raised when the high end changes, so `@bind-UpperValue` works. |
| `Marks` | `IReadOnlyList<VetoSliderMark>?` |  | The notches on the rail. Each carries a position on the slider's own scale and, optionally, a label - a number for a plain scale, a word where the number means nothing to the reader. Supplying this overrides `ShowMarks`. |
| `ShowMarks` | `bool` |  | When true and no `Marks` are supplied, lays out a labelled notch every `MarkEvery` - or every `Step` when that is not set. |
| `MarkEvery` | `double?` |  | The spacing of generated marks. Defaults to `Step`. |
| `ShowMarkLabels` | `bool` | `true` | When false the notches are drawn but their labels are not. |
| `SnapToMarks` | `bool` |  | When true a thumb settles on the nearest mark instead of anywhere on the scale, turning a continuous slider into a chooser between named stops. |
| `ShowValue` | `bool` |  | When true the current value is printed above the rail. |
| `Format` | `string?` |  | Standard or custom numeric format for every number the slider prints, e.g. `N0` or `0.##`. |
| `Prefix` | `string?` |  | Text put in front of a printed value, such as a currency symbol. |
| `Suffix` | `string?` |  | Text put after a printed value, such as `%` or `kg`. |
| `RangeSeparator` | `string` | `" – "` | What goes between the two numbers when a range prints its value. |
| `LowerThumbLabel` | `string` | `"Minimum"` | Accessible name for the low thumb of a range. |
| `UpperThumbLabel` | `string` | `"Maximum"` | Accessible name for the high thumb of a range. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent the filled part of the rail takes. |
| `Immediate` | `bool` | `true` | When true - the default - the bound value follows the thumb as it is dragged. Set it false to update only when the drag ends. |
| `ThumbValue` | `VetoSliderThumbValue` | `VetoSliderThumbValue.Never` | A bubble over each thumb carrying its value, formatted like `ShowValue`. `Active` shows it while the thumb is hovered, focused or dragged; `Always` keeps it up. |
| `OnValueChanged` | `EventCallback<TValue>` |  | Raised after the bound value changes, with the new value. |
