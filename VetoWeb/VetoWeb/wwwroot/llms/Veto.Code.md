# Veto.Code

A syntax-highlighted code block with a copy button.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/code>

## Install

```powershell
dotnet add package Veto.Code
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Code
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

The copy button confirms with a toast when `Veto.Toast` is registered (`builder.Services.AddVetoToast()` plus one `<VetoToastHost />` in the layout). Without it the copy still works, silently.

## Usage

```razor
<VetoCode Language="csharp" Code="@Sample" />

@code {
    private const string Sample = "builder.Services.AddVeto();";
}
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoCode

A block of source code, monospaced and horizontally scrollable, with an optional copy button and language label.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Code` | `string?` |  | The code to display. |
| `ChildContent` | `RenderFragment?` |  | Code supplied as content instead of through `Code`. |
| `Language` | `string?` |  | The language label shown in the bar, e.g. `razor`. Null hides the label. |
| `Copyable` | `bool` | `true` | Whether to show a copy button. True by default. |
| `NotifyOnCopy` | `bool` | `true` | Whether a copy raises a toast. Needs a `VetoToastHost` in the layout and `AddVetoToast()` registered; without either, copying still works and says nothing. |
| `CopyToastMessage` | `string` | `"Code copied to clipboard"` | What the toast says after a successful copy. |
| `CopyFailedToastMessage` | `string` | `"Could not copy to the clipboard"` | What the toast says when the browser refused the write - outside a secure context, or with the clipboard permission denied. |
| `MaxHeight` | `string?` |  | Caps the height and scrolls, for long listings. Null means no cap. |
| `ShowLineNumbers` | `bool` |  | Numbers each line in a gutter. Needs `Code`: content supplied through `ChildContent` is markup, not lines, and is shown as it is. |
| `FirstLineNumber` | `int` | `1` | The number given to the first line, for an excerpt from the middle of a file. |
| `HighlightLines` | `string?` |  | Lines to highlight, as a comma-separated list of numbers and ranges - `"2, 5-7"`. Numbers are the displayed ones, so they follow `FirstLineNumber`. Needs `Code`. |
| `Wrap` | `bool` |  | When true long lines wrap instead of scrolling sideways. |
