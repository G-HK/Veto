# Veto.Cron

A visual cron expression builder, bound to a cron string, together with the parser, the plain-English describer and the next-run scheduler behind it.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/cron>

## Install

```powershell
dotnet add package Veto.Cron
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Cron
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

Descriptions are English by default. Pass your own `Describer` delegate to use another describer, such as `CronExpressionDescriptor` for other languages.

## Usage

```razor
<VetoCron @bind-Value="_schedule" />

@code {
    private string _schedule = "0 9 * * 1-5";
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/cron`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoCron

A visual builder for a cron expression, with the expression read back in plain language and the next few runs worked out.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Value` | `string` | `"0 9 * * *"` | The cron expression. Use `@bind-Value`. |
| `ValueChanged` | `EventCallback<string>` |  | Raised when the expression changes, so `@bind-Value` works. |
| `OnValidChanged` | `EventCallback<VetoCronExpression>` |  | Raised when the expression changes and is valid, with the parsed form. |
| `Describer` | `Func<string, string?>?` |  | Turns an expression into a sentence. Null uses `VetoCronDescriber`, which is English only; return null from your own describer to fall back to it. |
| `AllowedModes` | `IReadOnlyList<VetoCronMode>?` |  | Which tabs are offered, in order. Null offers all of them. |
| `InitialMode` | `VetoCronMode` | `VetoCronMode.Daily` | The tab shown first. Ignored once the user picks one. |
| `ShowModes` | `bool` | `true` | Whether the tabs are shown at all. False leaves the raw expression and its description. |
| `ShowExpression` | `bool` | `true` | Whether the raw expression is shown and editable. |
| `ShowDescription` | `bool` | `true` | Whether the expression is read back in words. |
| `ShowNextRuns` | `bool` | `true` | Whether the next few runs are listed. |
| `NextRunCount` | `int` | `5` | How many upcoming runs to list. |
| `NextRunFormat` | `string` | `"ddd dd MMM yyyy, HH:mm"` | How each upcoming run is formatted. |
| `NextRunsLabel` | `string` | `"Next runs"` | The heading above the list of upcoming runs. |
| `Now` | `DateTime?` |  | The moment the upcoming runs are counted from. Null uses `Now` - set it to pin the list, which is what makes a screenshot or a test reproducible. |
| `Culture` | `CultureInfo?` |  | The culture the runs are formatted in. Null uses the current culture. |
| `IncludeSeconds` | `bool` |  | Whether the expression carries a leading seconds field. Only affects what the raw expression is parsed as; the tabs always build five-field expressions. |
| `Label` | `string?` |  | Text above the builder. |
| `HelperText` | `string?` |  | Guidance under the builder. |
| `Disabled` | `bool` |  | When true nothing can be changed and the controls cannot be focused. |
| `ReadOnly` | `bool` |  | When true the builder can be read and focused but not changed. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The builder's size. |
| `Bordered` | `bool` | `true` | When false every border is dropped - the box around the builder and the box around each control inside it - leaving the schedule reading as a sentence on the page rather than as a form. The focus ring stays: the borders are decoration, but the ring is how a keyboard user knows where they are. |
