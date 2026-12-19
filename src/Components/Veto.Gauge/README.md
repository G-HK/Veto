# Veto.Gauge

A radial gauge with a label, a unit and coloured bands for ranges.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/gauge>

![Car dashboard built from two VetoGauges](https://raw.githubusercontent.com/G-HK/Veto/main/assets/screenshots/gauge-car.png)

## Install

```powershell
dotnet add package Veto.Gauge
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Gauge
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoGauge Value="_cpu" Label="CPU" Unit="%" />

@code {
    private double _cpu = 42;
}
```

Bands colour stretches of the dial, from `Bands` or as `VetoGaugeZone` children, which can follow the page's state or sit behind an `@if`. `Width` (a share of the track) and `Opacity` customize one band, on a zone or a `VetoGaugeBand`; `--veto-gauge-band-width` and `--veto-gauge-band-opacity` set them for all.

```razor
<VetoGauge Needle="true" Value="_rpm" Max="8000" FollowBands="true">
    <VetoGaugeZone From="6500" To="_redline" Color="var(--veto-color-warning)" Label="Approaching the line" />
    <VetoGaugeZone From="_redline" To="8000" Color="var(--veto-color-danger)" Label="Red line" Width="0.5" />
</VetoGauge>

@code {
    private double _rpm = 3200;
    private double _redline = 7200;
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/gauge`. Source and issues: https://github.com/G-HK/Veto
