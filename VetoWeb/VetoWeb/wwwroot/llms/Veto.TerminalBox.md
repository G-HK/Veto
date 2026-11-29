# Veto.TerminalBox

A terminal window for landing pages and installation guides, with an optional typing animation and a copy button that leaves out the prompt. It only displays text and runs nothing.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/terminal-box>


## Install

```powershell
dotnet add package Veto.TerminalBox
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.TerminalBox
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

The copy button confirms with a toast when `Veto.Toast` is registered (`builder.Services.AddVetoToast()` plus one `<VetoToastHost />` in the layout). Without it the copy still works, silently.

## Usage

```razor
<VetoTerminalBox Command="dotnet add package Veto" Typed="true" />

<VetoTerminalBox Title="bash">
    <VetoTerminalLine Command="dotnet run" />
    <VetoTerminalLine Prompt="@null" Output="Now listening on: http://localhost:5000" />
</VetoTerminalBox>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/terminal-box`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoTerminalBox

A terminal window: chrome, a title bar and a copy button around one or more `VetoTerminalLine`s. For the "here is the command to run" block on a landing page or an installation guide, where a plain code block would read as an afterthought.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Title` | `string?` | `"Terminal"` | The title shown in the bar. Null renders the bar without a title. |
| `Icon` | `string?` | `VetoIcons.Terminal` | The icon beside the title, normally a constant from `VetoIcons`. Null renders none. |
| `ShowHeader` | `bool` | `true` | Whether the title bar is rendered at all. False leaves the body on its own - a bare terminal, for a page that has already said what it is. |
| `Command` | `string?` |  | A single command, as a shorthand for one child `VetoTerminalLine`. The window's most common shape is one line long, and this saves nesting for it. |
| `Prompt` | `string?` | `"$"` | The prompt drawn before `Command`. Any sign you like - `$`, `>`, `PS>`. Null renders none. Applies to the shorthand line only; child lines carry their own. |
| `PromptChanged` | `EventCallback<string?>` |  | Raised when the shorthand line's prompt is edited, so `@bind-Prompt` works. |
| `PromptContent` | `RenderFragment?` |  | Content drawn in place of `Prompt` on the shorthand line - an icon, a coloured host name, a branch. |
| `PromptEditable` | `bool` |  | Whether the reader can type over the shorthand line's prompt. Off by default. |
| `PromptLabel` | `string` | `"Prompt"` | The editable prompt's accessible name. |
| `Typed` | `bool` |  | Whether `Command` types itself in rather than appearing at once. |
| `Loop` | `bool` | `true` | Whether a typed `Command` repeats, or types once and stays. |
| `TypingDuration` | `string` | `"8s"` | How long one cycle of the typing animation takes, as a CSS duration. |
| `ChildContent` | `RenderFragment?` |  | The window's lines - normally `VetoTerminalLine`s. |
| `Copyable` | `bool` | `true` | Whether to offer a copy button in the title bar. True by default. |
| `CopyText` | `string?` |  | What the copy button puts on the clipboard. Null - the default - copies the commands in the window, skipping prompts and output lines, which is what someone pressing copy on a terminal wants to paste into their own. |
| `NotifyOnCopy` | `bool` | `true` | Whether a copy raises a toast. Needs a `VetoToastHost` in the layout and `AddVetoToast()` registered; without either, copying still works and says nothing. |
| `CopyToastMessage` | `string` | `"Command copied to clipboard"` | What the toast says after a successful copy. |
| `CopyFailedToastMessage` | `string` | `"Could not copy to the clipboard"` | What the toast says when the browser refused the write - outside a secure context, or with the clipboard permission denied. |
| `CopyLabel` | `string` | `"Copy command"` | The copy button's accessible name and tooltip, before it has been used. |
| `CopiedLabel` | `string` | `"Copied"` | The copy button's accessible name and tooltip for the moment after a successful copy. |
| `OnCopied` | `EventCallback<bool>` |  | Raised after the copy button is used, with whether the browser accepted the write. It refuses outside a secure context, which is worth surfacing rather than swallowing. |
| `MaxHeight` | `string?` |  | Caps the height of the window's body, which then scrolls - for a long session or a log. Any CSS length. Null lets the window grow with its lines. |

### VetoTerminalLine

One line inside a `VetoTerminalBox`: a prompt, a command, and optionally the output it produced.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Prompt` | `string?` | `"$"` | The prompt drawn before the command. Any sign you like - `$`, `>`, `PS>`, `~/veto $`. Null renders none. |
| `PromptChanged` | `EventCallback<string?>` |  | Raised when the prompt is edited, so `@bind-Prompt` works. |
| `PromptContent` | `RenderFragment?` |  | Content drawn in place of `Prompt` - an icon, a coloured host name, a branch. For a prompt being used to say something rather than to mark a line. |
| `PromptEditable` | `bool` |  | Whether the reader can type over the prompt. Off by default. Turning it on is what makes `@bind-Prompt` mean anything, and what lets the prompt be used as a small input of its own - a host, a profile, a working directory. |
| `PromptLabel` | `string` | `"Prompt"` | The editable prompt's accessible name. It has no visible label, so without this a screen reader announces an unnamed text box. |
| `Command` | `string?` |  | The command. This is the part the window's copy button collects. |
| `Output` | `string?` |  | Output the command produced, drawn muted and never copied. A line with output and no command is one of the program's own, so give it no `Prompt`. |
| `Typed` | `bool` |  | Whether the command types itself in rather than appearing at once. |
| `Loop` | `bool` | `true` | Whether a typed command repeats, or types once and stays. Looping suits a landing page; a page the reader is working through wants it to settle. |
| `TypingDuration` | `string` | `"8s"` | How long one cycle of the typing animation takes, as a CSS duration. |
| `ChildContent` | `RenderFragment?` |  | The line's content, when the prompt/command/output shape does not fit. |
