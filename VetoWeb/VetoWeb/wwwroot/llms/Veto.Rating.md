# Veto.Rating

A star rating input that works with any icon, supports half values and binds to any numeric type.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/rating>

## Install

```powershell
dotnet add package Veto.Rating
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Rating
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoRating TValue="int"
            Label="How was it?"
            ShowValue="true"
            @bind-Value="_score" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/rating`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoRating<TValue>

A row of icons the user picks a score from - stars out of the box, or any other icon.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Max` | `int` | `6` | How many icons the row holds, and so the highest score. Six by default. |
| `Icon` | `string` | `VetoIcons.Star` | The icon the row is drawn from, normally a constant from `VetoIcons`. Defaults to a star. |
| `EmptyIcon` | `string?` |  | The icon drawn for the unearned part of the row. Defaults to `Icon`, which is what you want when the same shape reads as full or empty by colour alone; set it to draw a different outline for the empty slots. |
| `AllowHalf` | `bool` |  | When true a score may land on a half - 3.5 out of 6. Requires a fractional `TValue`. |
| `Clearable` | `bool` | `true` | When true - the default - picking the score the rating already holds clears it back to zero, which is the only way to undo a rating with the pointer alone. |
| `HoverPreview` | `bool` | `true` | When true - the default - the row previews the score under the pointer before it is picked. |
| `ShowValue` | `bool` |  | When true the score is printed after the row. |
| `ItemLabels` | `IReadOnlyList<string>?` |  | A name per score, from one upwards - `["Terrible", "Poor", ..]`. Used for each icon's tooltip and accessible name, and for the announced value. Shorter than `Max` is fine; the rest fall back to the number. |
| `ShowItemLabel` | `bool` |  | When true the name from `ItemLabels` for the score is printed after the row, and follows the pointer while it previews - "Poor", "Good", "Excellent". |
| `Color` | `VetoColor` | `VetoColor.Warning` | The colour the earned icons take. |
| `OnValueChanged` | `EventCallback<TValue>` |  | Raised after the score changes, with the new value. |
