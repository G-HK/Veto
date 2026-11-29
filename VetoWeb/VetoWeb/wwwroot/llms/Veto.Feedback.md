# Veto.Feedback

Loading and progress feedback: `VetoSpinner`, `VetoProgress` (bar or ring, determinate or not), `VetoSkeleton` placeholders and `VetoLoadingOverlay`.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/loading>

## Install

```powershell
dotnet add package Veto.Feedback
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Feedback
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoSpinner Label="Checking availability" />

<VetoProgress Value="_done" Max="100" ShowValue="true" />

<VetoSkeleton Lines="3" />

<VetoLoadingOverlay Loading="_saving" Label="Saving">
    The content being covered.
</VetoLoadingOverlay>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/loading`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoLoadingOverlay

Veils its content while something is refreshing, keeping what is already there visible underneath.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The content being veiled. |
| `Loading` | `bool` |  | Whether the veil is showing. |
| `Label` | `string` | `"Loading"` | What is being waited for. Announced, and shown beside the spinner. |
| `Indicator` | `RenderFragment?` |  | Replaces the default spinner and label. |
| `ShowDelay` | `int` |  | How long, in milliseconds, the veil waits before it fades in. A refresh that finishes sooner never shows it, so a fast response does not flash. The content is inert from the start either way. 0, the default, shows it at once. |
| `Dim` | `bool` | `true` | Whether the content is dimmed as well as veiled. |

### VetoProgress

A horizontal progress bar. Determinate when you can say how far along the work is, indeterminate when you cannot.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Value` | `double` |  | How far along the work is, from 0 to `Max`. |
| `Max` | `double` | `100` | The value that counts as finished. |
| `Indeterminate` | `bool` |  | Animates continuously instead of filling, for work with no known total. |
| `Label` | `string?` |  | Text above the bar saying what is happening. |
| `ShowValue` | `bool` |  | Shows the percentage beside the label. Ignored when indeterminate. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The bar's thickness. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The colour role. |
| `Rounded` | `bool` | `true` | Rounds the ends of the bar. True by default. |
| `AccessibleLabel` | `string` | `"Progress"` | The accessible name used when no `Label` is given. A progress bar with no name is announced as a bare number. |
| `Shape` | `VetoProgressShape` | `VetoProgressShape.Linear` | Whether the progress is drawn as a bar or a ring. |
| `Thickness` | `double` | `10` | The ring's stroke width, in the drawing's own units where the ring is 100 across. Ignored by the linear shape, whose thickness comes from `Size`. |
| `Trail` | `double?` |  | A second value drawn behind the fill and left behind when `Value` drops - the damage bar of a health meter. Null draws none. |
| `Segments` | `int` | `1` | Divides the bar into notched segments - the pip-by-pip look of a game's health or experience meter. 1, the default, leaves it continuous. |
| `Runner` | `RenderFragment<VetoProgress>?` |  | Content ridden along the leading edge of the fill - a car on a road, a jet climbing. Null rides nothing. The linear shape only. |
| `ValueContent` | `RenderFragment<VetoProgress>?` |  | The printed reading, when a percentage is not what the number means. Given the component, so it can print bytes, items, or a time remaining from `Value` and `Max`. |
| `ValueFormat` | `string` | `"0"` | A .NET format string for the printed reading, applied to the percentage. Ignored when `ValueContent` is given. |
| `ValueSuffix` | `string` | `"%"` | What follows the printed reading. Set it to an empty string for a bare number. |

### VetoSkeleton

A placeholder in the shape of the content that is coming, for the wait before anything has arrived.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Variant` | `VetoSkeletonVariant` | `VetoSkeletonVariant.Text` | The shape being stood in for. |
| `Lines` | `int` | `1` | How many lines to draw. Only applies to `Text`. |
| `Width` | `string?` |  | The placeholder's width, as a CSS length. |
| `Height` | `string?` |  | The placeholder's height, as a CSS length. Text and circles size themselves. |
| `Animated` | `bool` | `true` | Whether the shimmer runs. Ignored under reduced motion, which always stills it. |

### VetoSpinner

A spinner for work whose duration is unknown. Use `VetoProgress` instead when you can say how far along it is - a spinner tells someone to wait, a bar tells them how long.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Size` | `VetoSize` | `VetoSize.Medium` | The spinner's size. |
| `Color` | `VetoColor?` |  | The colour role. Inherits the surrounding text colour by default. |
| `Label` | `string?` |  | What is being waited for, announced to assistive technology. Leaving it null keeps the spinner decorative and silent. |
| `Thickness` | `string` | `"2px"` | The stroke's thickness, as a CSS length. |
