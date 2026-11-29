# Veto.BlinkText

Reveals text a character at a time behind a blinking caret. Changing `Text` restarts the reveal.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/blink-text>

## Install

```powershell
dotnet add package Veto.BlinkText
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.BlinkText
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoBlinkText Text="Initialising the component library."
               CharactersPerSecond="34"
               OnCompleted="OnDone" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/blink-text`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoBlinkText

Reveals text a character at a time, like a terminal printing it, with a blinking cursor and longer pauses at punctuation.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Text` | `string?` |  | The text to reveal. Changing it restarts the reveal. |
| `Stream` | `IAsyncEnumerable<string>?` |  | A stream of chunks appended as they arrive - the output of a model, a log tail, a slow endpoint. Drained at the reveal rate rather than dumped on arrival. |
| `CharactersPerSecond` | `double` | `45` | How fast the text appears, in characters per second. |
| `ByWord` | `bool` |  | Whether to reveal whole words rather than single characters. |
| `PauseOn` | `IReadOnlyDictionary<char, int>` | `DefaultPauses` | Extra pauses, in milliseconds, after particular characters. Defaults to a short beat at commas and a longer one at the end of a sentence, which is what makes the reveal read like speech rather than a ticker. |
| `StartDelay` | `int` |  | How long to wait before starting, in milliseconds. |
| `Cursor` | `bool` | `true` | Whether to show a blinking cursor. |
| `CursorWhenComplete` | `bool` |  | Whether the cursor stays once the text is complete. |
| `CursorCharacter` | `string` | `"▋"` | The cursor's character. |
| `Scramble` | `bool` |  | Flickers a few random glyphs ahead of the cursor before they settle - the effect the falling-code screens are known for. |
| `ScrambleLength` | `int` | `3` | How many glyphs flicker ahead of the cursor when `Scramble` is on. |
| `ScrambleCharacters` | `string` | `"アイウエオカキクケコサシスセソタチツテトナニヌネノ01"` | The glyphs drawn while scrambling. |
| `Loop` | `bool` |  | Starts again from the beginning once complete. |
| `LoopDelay` | `int` | `1600` | How long to hold the finished text before looping, in milliseconds. |
| `PreserveSpace` | `bool` | `true` | Reserves room for the finished text so the surrounding layout does not shift as the reveal grows. Only meaningful with `Text`, where the length is known. |
| `SkipOnClick` | `bool` |  | When true a click on the text finishes the reveal at once - for a reader who does not want to wait. The rest of a stream still arrives as it comes. |
| `OnCompleted` | `EventCallback` |  | Raised once the whole text has been revealed. |
| `Instant` | `bool` |  | Shows the text immediately, skipping the reveal. Also what `prefers-reduced-motion` produces, through CSS. |
