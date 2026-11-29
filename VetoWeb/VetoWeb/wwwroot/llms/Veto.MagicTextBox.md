# Veto.MagicTextBox

A multi-line text box that holds a fixed height and offers to expand when the text outruns it. It has corner slots and a copy button.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/magic-text-box>

## Install

```powershell
dotnet add package Veto.MagicTextBox
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.MagicTextBox
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

The copy button confirms with a toast when `Veto.Toast` is registered (`builder.Services.AddVetoToast()` plus one `<VetoToastHost />` in the layout). Without it the copy still works, silently.

## Usage

```razor
<VetoMagicTextBox TValue="string"
                  Label="Release notes"
                  CollapsedLines="3"
                  ExpandedLines="10"
                  @bind-Value="_notes" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/magic-text-box`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoMagicTextBox<TValue>

A multi-line text box that keeps its place in the page when the text outgrows it: it holds itself to a few lines, and offers to open when - and only when - there is more text than fits. Carries corner slots for the consumer's own buttons and a copy-to-clipboard button.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `CollapsedLines` | `int` | `3` | How many lines the field shows while closed. The measurement that decides whether a toggle is needed is taken against this height. |
| `ExpandedLines` | `int?` |  | How many lines the field grows to when opened. Null - the default - lets it grow to fit the whole value, however long that is. |
| `Expandable` | `bool` | `true` | Whether the field may be opened at all. False keeps it permanently at `CollapsedLines` and renders no toggle; the text still scrolls. |
| `Expanded` | `bool` |  | Whether the field is currently open. Two-way bindable with `@bind-Expanded`. |
| `ExpandedChanged` | `EventCallback<bool>` |  | Raised when the field opens or closes, with the new state. |
| `Copyable` | `bool` | `true` | Whether to offer a copy-to-clipboard button. True by default. |
| `CopyReveal` | `VetoCopyReveal` | `VetoCopyReveal.Hover` | When the copy button is shown. On hover and focus by default. |
| `Bordered` | `bool` |  | Whether the field draws a border. False by default: the field is usually one of several in a form that already groups them, and a border around a box that changes height draws the eye to the change rather than to the text. Turn it on for a field standing alone. |
| `ExpandDuration` | `string` | `"320ms"` | How long the field takes to open or close, as a CSS duration. Long enough to be followed by eye - the movement is what tells the reader the text was not cut off but folded, and an instant jump reads as the page breaking. |
| `NotifyOnCopy` | `bool` | `true` | Whether a copy raises a toast. Needs a `VetoToastHost` in the layout and `AddVetoToast()` registered; without either, copying still works and simply says nothing. |
| `CopyToastMessage` | `string` | `"Copied to clipboard"` | What the toast says after a successful copy. |
| `CopyFailedToastMessage` | `string` | `"Could not copy to the clipboard"` | What the toast says when the browser refused the write - outside a secure context, or with the clipboard permission denied. |
| `CopyLabel` | `string` | `"Copy text"` | The copy button's accessible name and tooltip, before it has been used. |
| `CopiedLabel` | `string` | `"Copied"` | The copy button's accessible name and tooltip for the moment after a successful copy. |
| `ExpandLabel` | `string` | `"Show more"` | The toggle's text while the field is closed. |
| `CollapseLabel` | `string` | `"Show less"` | The toggle's text while the field is open. |
| `LeadingContent` | `RenderFragment?` |  | Content pinned to the field's leading corner - the consumer's own buttons. It sits over the text, and the field reserves a gutter for it so no line ever runs underneath. |
| `TrailingContent` | `RenderFragment?` |  | Content pinned to the field's trailing corner, before the copy button. Same reasoning as `LeadingContent`. |
| `Immediate` | `bool` |  | When true the bound value updates on every keystroke; when false (the default) it updates when the field loses focus, matching plain `@bind-Value`. |
| `Format` | `string?` |  | The format passed to `BindConverter` when converting the value to and from its string form. |
| `MaxLength` | `int?` |  | The textarea's `maxlength`: the most characters the browser lets the user type. |
| `ShowCounter` | `bool` |  | Shows a "length / MaxLength" counter under the field. Needs `MaxLength`. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. |
| `OnCopied` | `EventCallback<bool>` |  | Raised after the copy button is used, with whether the browser accepted the write. It refuses outside a secure context, which is worth surfacing rather than swallowing. |
