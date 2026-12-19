# Veto.Gauge

A radial gauge with a label, a unit and coloured bands for ranges.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/gauge>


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

## API reference

### VetoGauge

A dial that reads one number against a range - a speedometer, a tachometer, a CPU meter.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Value` | `double` |  | The number the dial is showing. |
| `Min` | `double` |  | The low end of the scale. |
| `Max` | `double` | `100` | The high end of the scale. |
| `StartAngle` | `double` | `-135` | Where the dial starts, in degrees clockwise from the top. The default pair leaves the bottom of the dial open, the way a car's instruments do. |
| `EndAngle` | `double` | `135` | Where the dial ends, in degrees clockwise from the top. |
| `Thickness` | `double` | `14` | How thick the dial is drawn, in the SVG's own 200-unit box. |
| `Needle` | `bool` |  | When true the reading is a swinging needle rather than a filled arc. |
| `RoundCaps` | `bool` | `true` | When true the arc's ends are rounded. Ignored for a needle. |
| `Bands` | `IReadOnlyList<VetoGaugeBand>?` |  | Coloured stretches of the dial, such as a tachometer's red line. `VetoGaugeZone` children follow them. |
| `ChildContent` | `RenderFragment?` |  | `VetoGaugeZone` children: bands written in markup, drawn after `Bands`, so over them. |
| `Target` | `double?` |  | A goal or limit marked across the track - the target a sales dial is chasing, the redline on a rev counter. Null draws none. |
| `TargetColor` | `string?` |  | The target marker's colour. Defaults to the text colour. |
| `FollowBands` | `bool` |  | When true the reading takes the colour of the band it currently falls in, so the gauge turns red by itself. Falls back to `Color` outside every band. |
| `FlickerFrom` | `double?` |  | The reading at or above which the dial flickers like a neon tube - the needle, the hub and the printed figure all pulsing on an irregular beat. Null never flickers. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The colour of the reading when no band applies. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The gauge's size. |
| `Label` | `string?` |  | The name under the reading, and the dial's accessible name. |
| `Background` | `string?` |  | The dial's face, as any CSS `background` value - a URL, a data URI, a gradient. It is clipped to the dial's circle and sits under everything the gauge draws, so the ticks and the needle sweep over it the way they do on a real instrument. |
| `FaceContent` | `RenderFragment?` |  | Content placed in the middle of the dial, under the needle - a maker's badge, a model name, a warning symbol. Purely decorative as far as assistive technology is concerned: it sits in an `aria-hidden` layer, because the reading is what a gauge is for. |
| `Unit` | `string?` |  | What the number is measured in - `%`, `rpm`, `km/h`. Printed straight after it. |
| `Format` | `string?` |  | Numeric format for every number the gauge prints, e.g. `N0` or `0.0`. |
| `ShowValue` | `bool` | `true` | Whether the reading is printed in the middle of the dial. |
| `ShowTicks` | `bool` |  | Whether tick marks are drawn around the dial. |
| `TickEvery` | `double` | `10` | The spacing of minor ticks, on the gauge's own scale. |
| `MajorTickEvery` | `int` | `5` | How many minor ticks there are between major ones. |
| `ShowTickLabels` | `bool` |  | Whether major ticks carry their number. |
| `TickLabelSize` | `double` | `11` | The size of a tick's number, in the SVG's own 200-unit box. |
| `TickLabelOffset` | `double` | `15` | How far a tick's number sits in from the dial, in the SVG's own 200-unit box. Raise it on a crowded scale to move the numbers clear of the ticks. |
| `NeedleLength` | `double?` |  | How long the needle is, in the SVG's own 200-unit box. Null works one out that stops short of the numbers. |
| `NeedleWidth` | `double` | `3` | How thick the needle is drawn. |
| `NeedleColor` | `string?` |  | The needle's colour. Null follows the reading, so a needle in a red band turns red with everything else. |
| `HubRadius` | `double` | `7` | The radius of the hub the needle turns on. Zero draws no hub at all. |
| `HubColor` | `string?` |  | The hub's colour. Null follows the reading, like the needle. |
| `ValueFontSize` | `string?` |  | The size of the printed reading, as any CSS length. Null uses the size modifier's own. Worth setting when a long unit - `km/h` - makes the default too wide for the dial. |
| `LabelFontSize` | `string?` |  | The size of the name under the reading, as any CSS length. |
| `TransitionDuration` | `int?` |  | How long the needle or arc takes to reach a new reading, in milliseconds. Null uses the theme's own motion. The default is right for a gauge that updates now and then - a CPU meter should glide rather than snap. It is wrong for one driven continuously: every new value restarts the ease from wherever the needle currently is, so a dragged or animated dial trails its input by the whole duration and only settles when the input stops. Set it to roughly the interval between updates - or to zero - and the needle tracks exactly. |
| `ValueProvider` | `Func<Task<double>>?` |  | A function the gauge calls every `PollInterval` for the current value. The general way in: call a hub, a counter, or an endpoint needing your own headers. |
| `PollUrl` | `string?` |  | A URL the gauge GETs every `PollInterval`. The shortcut for the common case; needs an `HttpClient` registered in the app. Ignored when `ValueProvider` is given, which is the more capable of the two. |
| `PollJsonPath` | `string?` |  | Dotted path to the number inside the polled JSON, e.g. `cpu.percent`. Leave it null when the response is a bare number. |
| `PollInterval` | `int` |  | How often to poll, in milliseconds. Zero - the default - means the gauge never polls and simply shows `Value`. |
| `OnValueChanged` | `EventCallback<double>` |  | Raised after a poll changes the reading. |
| `OnPollError` | `EventCallback<Exception>` |  | Raised when a poll fails, with the exception. The gauge keeps polling. |

### VetoGaugeZone

A coloured stretch of a `VetoGauge`'s dial, written in markup instead of `Bands`: for a band that follows the page's state - a red line bound to a setting - or one behind an `@if`. It draws nothing itself; the gauge treats it as a `VetoGaugeBand`, drawn after `Bands`, so `FollowBands` and the accessible description work as they do for those.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `From` | `double` |  | **Required.** Where the band starts, on the gauge's own scale. |
| `To` | `double` |  | **Required.** Where it ends. |
| `Color` | `string` | `default!` | **Required.** Any CSS colour. Prefer a Veto token, such as `var(--veto-color-danger)`. |
| `Label` | `string?` |  | A name for the band, used in the gauge's accessible description and its `data-band`. |
| `Width` | `double?` |  | The band's thickness as a share of the track, centred on it: `0.3` for a thin line. Null keeps `--veto-gauge-band-width`, or the full track. |
| `Opacity` | `double?` |  | How strongly the band is painted, from 0 to 1. Null keeps `--veto-gauge-band-opacity`, or 0.45. |
