# Veto.TextBox

A text input with a label, helper text and validation, bound to any type that can be parsed from text.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/text-box>

## Install

```powershell
dotnet add package Veto.TextBox
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.TextBox
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoTextBox TValue="string"
             Label="Project name"
             Placeholder="e.g. Veto"
             HelperText="Shown until the field becomes invalid."
             @bind-Value="_name" />

<VetoTextBox TValue="string" Label="Title" Clearable="true"
             MaxLength="40" ShowCounter="true" @bind-Value="_title" />

<VetoTextBox TValue="decimal?" Label="Price" Prefix="$" Suffix="USD" @bind-Value="_price" />
```

`VetoTextArea` is the multiline version, bound to a string. It grows with its content from `Rows` to `MaxRows` lines, then scrolls:

```razor
<VetoTextArea Label="Description" Rows="3" MaxRows="8"
              MaxLength="500" ShowCounter="true" @bind-Value="_description" />

@* Copy and collapse buttons, top right by default; ActionsCorner="VetoTextCorner.TopStart" for top left. *@
<VetoTextArea Label="Notes" Copyable="true" Collapsible="true" @bind-Collapsed="_collapsed" @bind-Value="_notes" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/text-box` and `/docs/components/text-area`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoTextArea

A multiline text field bound to a string: `VetoTextBox<TValue>` with `VetoTextBox<TValue>.Multiline` always on and `VetoTextBox<TValue>.AutoGrow` on by default, so it grows with its content from `Rows` to `MaxRows` lines. Label, helper text, counter, clear button, variants, sizes and validation are the text box's own.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Type` | `string` | `"text"` | The input's `type` attribute: `text`, `email`, `password`, `search`, `tel`, `url`, or `number`. |
| `Multiline` | `bool` |  | Renders a `<textarea>` instead of an `<input>`. `Type` is ignored. |
| `Rows` | `int` | `3` | The textarea's visible line count when `Multiline` is on - with `AutoGrow`, the height it starts at and never shrinks below. |
| `AutoGrow` | `bool` |  | With `Multiline`, the textarea grows with its content from `Rows` lines up to `MaxRows`, then scrolls. Uses CSS `field-sizing` where the browser has it, and measures on input where it does not. |
| `MaxRows` | `int?` |  | With `AutoGrow`, the most lines it grows to before scrolling. Null grows without limit. |
| `Resize` | `VetoTextResize` | `VetoTextResize.Vertical` | Which way the user may drag-resize a multiline field. An auto-growing one has no handle. |
| `Collapsible` | `bool` |  | With `Multiline`, a button that collapses the field to `CollapsedRows` lines and expands it again. While collapsed the text scrolls and the field cannot grow. |
| `Collapsed` | `bool` |  | Whether the field is collapsed. Two-way bindable with `@bind-Collapsed`. |
| `CollapsedChanged` | `EventCallback<bool>` |  | Raised when the collapse button changes `Collapsed`. |
| `CollapsedRows` | `int` | `2` | How many lines a collapsed field shows. |
| `CollapseLabel` | `string` | `"Collapse"` | The collapse button's accessible name while the field is expanded. |
| `ExpandLabel` | `string` | `"Expand"` | The collapse button's accessible name while the field is collapsed. |
| `Copyable` | `bool` |  | With `Multiline`, a button that copies the text to the clipboard. |
| `CopyLabel` | `string` | `"Copy to clipboard"` | The copy button's accessible name. |
| `CopiedLabel` | `string` | `"Copied"` | The copy button's accessible name for a moment after a successful copy. |
| `OnCopied` | `EventCallback<bool>` |  | Raised after a copy, with whether the browser allowed it. |
| `ActionsCorner` | `VetoTextCorner` | `VetoTextCorner.TopEnd` | Which top corner the copy and collapse buttons sit in. |
| `Bordered` | `bool` | `true` | Whether the field draws a border. Off, it keeps its padding and the border's space, and focus still shows as a ring; an invalid field still turns its border red. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | The border's line: solid, dashed, dotted or double. |
| `BorderColor` | `string?` |  | The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win. |
| `BorderWidth` | `string?` |  | The border's width, as a CSS length such as `2px`. Null keeps 1px. |
| `Background` | `string?` |  | The field's background, as any CSS background - a colour, a gradient. Null keeps the variant's. |
| `ActionsReveal` | `VetoTextActionsReveal` | `VetoTextActionsReveal.Always` | Whether the copy and collapse buttons are always shown, or only on hover and focus. |
| `CollapseDuration` | `int` | `250` | How long collapsing and expanding slide, in milliseconds. 0 switches at once; reduced motion always does. |
| `Immediate` | `bool` |  | When true the bound value updates on every keystroke; when false (the default) it updates when the field loses focus, matching plain `@bind-Value`. |
| `Format` | `string?` |  | The format passed to `BindConverter` when converting the value to and from its string form, e.g. `yyyy-MM-dd` for a date. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. |
| `MaxLength` | `int?` |  | The input's `maxlength`: the most characters the browser lets the user type. |
| `ShowCounter` | `bool` |  | Shows a character counter under the field: "length / MaxLength", or just the length without a `MaxLength`. |
| `Clearable` | `bool` |  | Shows a button that clears the field while it has a value and can be edited. |
| `ClearLabel` | `string` | `"Clear"` | The clear button's accessible name. |
| `Prefix` | `string?` |  | Text shown inside the field before the value, e.g. `$` or `https://`. |
| `Suffix` | `string?` |  | Text shown inside the field after the value, e.g. `kg` or `.com`. |

### VetoTextBox<TValue>

A single-line text input with a label, helper text, and validation message. This is the reference implementation of the Veto component contract - new components should follow its shape (see `docs/Contributing.md`).

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Type` | `string` | `"text"` | The input's `type` attribute: `text`, `email`, `password`, `search`, `tel`, `url`, or `number`. |
| `Multiline` | `bool` |  | Renders a `<textarea>` instead of an `<input>`. `Type` is ignored. |
| `Rows` | `int` | `3` | The textarea's visible line count when `Multiline` is on - with `AutoGrow`, the height it starts at and never shrinks below. |
| `AutoGrow` | `bool` |  | With `Multiline`, the textarea grows with its content from `Rows` lines up to `MaxRows`, then scrolls. Uses CSS `field-sizing` where the browser has it, and measures on input where it does not. |
| `MaxRows` | `int?` |  | With `AutoGrow`, the most lines it grows to before scrolling. Null grows without limit. |
| `Resize` | `VetoTextResize` | `VetoTextResize.Vertical` | Which way the user may drag-resize a multiline field. An auto-growing one has no handle. |
| `Collapsible` | `bool` |  | With `Multiline`, a button that collapses the field to `CollapsedRows` lines and expands it again. While collapsed the text scrolls and the field cannot grow. |
| `Collapsed` | `bool` |  | Whether the field is collapsed. Two-way bindable with `@bind-Collapsed`. |
| `CollapsedChanged` | `EventCallback<bool>` |  | Raised when the collapse button changes `Collapsed`. |
| `CollapsedRows` | `int` | `2` | How many lines a collapsed field shows. |
| `CollapseLabel` | `string` | `"Collapse"` | The collapse button's accessible name while the field is expanded. |
| `ExpandLabel` | `string` | `"Expand"` | The collapse button's accessible name while the field is collapsed. |
| `Copyable` | `bool` |  | With `Multiline`, a button that copies the text to the clipboard. |
| `CopyLabel` | `string` | `"Copy to clipboard"` | The copy button's accessible name. |
| `CopiedLabel` | `string` | `"Copied"` | The copy button's accessible name for a moment after a successful copy. |
| `OnCopied` | `EventCallback<bool>` |  | Raised after a copy, with whether the browser allowed it. |
| `ActionsCorner` | `VetoTextCorner` | `VetoTextCorner.TopEnd` | Which top corner the copy and collapse buttons sit in. |
| `Bordered` | `bool` | `true` | Whether the field draws a border. Off, it keeps its padding and the border's space, and focus still shows as a ring; an invalid field still turns its border red. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | The border's line: solid, dashed, dotted or double. |
| `BorderColor` | `string?` |  | The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win. |
| `BorderWidth` | `string?` |  | The border's width, as a CSS length such as `2px`. Null keeps 1px. |
| `Background` | `string?` |  | The field's background, as any CSS background - a colour, a gradient. Null keeps the variant's. |
| `ActionsReveal` | `VetoTextActionsReveal` | `VetoTextActionsReveal.Always` | Whether the copy and collapse buttons are always shown, or only on hover and focus. |
| `CollapseDuration` | `int` | `250` | How long collapsing and expanding slide, in milliseconds. 0 switches at once; reduced motion always does. |
| `Immediate` | `bool` |  | When true the bound value updates on every keystroke; when false (the default) it updates when the field loses focus, matching plain `@bind-Value`. |
| `Format` | `string?` |  | The format passed to `BindConverter` when converting the value to and from its string form, e.g. `yyyy-MM-dd` for a date. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. |
| `MaxLength` | `int?` |  | The input's `maxlength`: the most characters the browser lets the user type. |
| `ShowCounter` | `bool` |  | Shows a character counter under the field: "length / MaxLength", or just the length without a `MaxLength`. |
| `Clearable` | `bool` |  | Shows a button that clears the field while it has a value and can be edited. |
| `ClearLabel` | `string` | `"Clear"` | The clear button's accessible name. |
| `Prefix` | `string?` |  | Text shown inside the field before the value, e.g. `$` or `https://`. |
| `Suffix` | `string?` |  | Text shown inside the field after the value, e.g. `kg` or `.com`. |
