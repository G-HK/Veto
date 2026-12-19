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

Notches come from `Marks`, from `ShowMarks` / `MarkEvery`, or from `VetoSliderStop` children, which can follow the page's state, sit behind an `@if`, or carry markup of their own under the notch. `Color` tints a notch and its label, on a stop or a `VetoSliderMark`; `MarkTemplate` draws every label, and a stop's own content wins over it. `--veto-slider-mark-color` sets the colour for all of them.

```razor
<VetoSlider TValue="int" Label="Plan" SnapToMarks="true" @bind-Value="_plan">
    <VetoSliderStop Value="0" Label="Free" />
    <VetoSliderStop Value="@_teamAt" Label="Team" />
    <VetoSliderStop Value="100" Color="var(--veto-color-success)">
        <strong>★ Business</strong>
    </VetoSliderStop>
</VetoSlider>

@code { int _plan = 50; double _teamAt = 50; }
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/slider`. Source and issues: https://github.com/G-HK/Veto
