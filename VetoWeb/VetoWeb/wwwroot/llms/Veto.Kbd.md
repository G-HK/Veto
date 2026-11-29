# Veto.Kbd

Keyboard keys and shortcuts in text: `VetoKbd`, `VetoShortcut` and `VetoShortcutList`.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/kbd>

## Install

```powershell
dotnet add package Veto.Kbd
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Kbd
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
Press <VetoKbd Keys="Esc" /> to close, or
<VetoKbd Keys="Ctrl+Shift+P" /> to open the command palette.
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/kbd`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoKbd

A keyboard key, or a combination of them, drawn as physical key caps.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Keys` | `string?` |  | The key, or the combination, as one string - `Ctrl+Shift+P`. Split on `Separator`. Leave it null and use `ChildContent` for a single key whose text needs markup. |
| `ChildContent` | `RenderFragment?` |  | A single key's content, when `Keys` is not used. |
| `Separator` | `string` | `"+"` | What `Keys` is split on, and what is drawn between the caps. |
| `ShowSeparator` | `bool` | `true` | When false the keys sit side by side with no character between them. |
| `Symbols` | `bool` |  | When true the modifiers with a conventional glyph are drawn as that glyph. Off by default: a screen reader makes a poor job of reading ⌘ aloud. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The size of the key caps. Small is the one for running inline inside body text. |
| `Bordered` | `bool` | `true` | When false the cap loses its border and its raised edge, leaving the key as tinted text. For dense hints - a menu, a tooltip - where a row of little 3D caps is more furniture than the hint is worth. |
| `Mac` | `bool` |  | Whether the keys are for a Mac. Decides what the platform-neutral `Mod` key is drawn as: `Cmd` on a Mac, `Ctrl` everywhere else - so one string, `Mod+S`, documents both. |

### VetoShortcut

One row of a `VetoShortcutList`: what the shortcut does on the left, the keys that do it on the right.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Description` | `string?` |  | What the shortcut does. Ignored when `ChildContent` is given. |
| `ChildContent` | `RenderFragment?` |  | The description, when it needs markup rather than plain text. |
| `Keys` | `string?` |  | The keys, as one string - `Ctrl+Shift+P`. |
| `KeysContent` | `RenderFragment?` |  | The keys, when the row needs something other than a plain combination. |
| `Separator` | `string` | `"+"` | What `Keys` is split on. |
| `Symbols` | `bool` |  | Whether the modifiers are drawn as their conventional glyphs. |
| `ShowSeparator` | `bool` | `true` | When false the keys sit side by side with no character between them. |
| `Mac` | `bool` |  | Whether `Mod` is drawn as Cmd (true) or Ctrl (false). |
| `Bordered` | `bool` | `true` | When false the key caps lose their border and raised edge. |
| `Size` | `VetoSize` | `VetoSize.Small` | The size of the key caps in this row. |

### VetoShortcutList

A reference list of keyboard shortcuts - descriptions on the left, keys aligned down the right.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The `VetoShortcut` rows. |
| `Divided` | `bool` |  | When true a hairline runs between the rows. |
| `Size` | `VetoSize` | `VetoSize.Medium` | How much room each row takes. |
