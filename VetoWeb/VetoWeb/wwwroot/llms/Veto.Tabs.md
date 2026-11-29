# Veto.Tabs

`VetoTabs` and `VetoTab`: a tab list and its panels, with arrow-key navigation, lazy panels, and underlined, pill or folder styles, across the page or down its side.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/tabs>

## Install

```powershell
dotnet add package Veto.Tabs
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Tabs
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoTabs @bind-ActiveKey="_tab" Label="Account settings">
    <VetoTab Title="Profile" Icon="@VetoIcons.User">Your name and photo.</VetoTab>
    <VetoTab Title="Notifications" Icon="@VetoIcons.Bell">What we email you about.</VetoTab>
    <VetoTab Title="Billing" Disabled="true">Invoices and cards.</VetoTab>
</VetoTabs>

@code {
    private string? _tab = "Profile";
}
```

`ActiveKey` names a tab by its `Key`, or its `Title` when it has none, so it keeps pointing at
the same tab when tabs are added, removed or reordered.

- `Variant`: `Underlined` (default), `Filled` or `Soft` pills, or `Outlined` folder tabs.
- `Orientation="VetoOrientation.Vertical"` puts the tabs in a column beside the panel.
- `PanelRendering`: `Lazy` (default) renders a panel on its first visit and keeps it while
  hidden, `Active` keeps only the open one, `Eager` renders them all up front.
- `ActivateOnFocus="false"` makes the arrow keys move the focus only; Enter or Space opens the tab.
- `HeaderContent` gives a tab header markup of its own; `Badge` puts a count after the title
  (an error count from a form's `OnInvalidSubmit`, say) and `Dot` a small mark, both read out.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/tabs`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoTab

One tab of a `VetoTabs`: its title in the tab list, and its content as the panel.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Title` | `string?` |  | The text on the tab. |
| `Key` | `string?` |  | What `ActiveKey` names this tab by. Defaults to `Title`; set it when titles repeat or are translated, so a bound key keeps meaning the same tab. |
| `Icon` | `string?` |  | SVG markup drawn before the title, normally a constant from `VetoIcons`. |
| `Disabled` | `bool` |  | Greys the tab out and skips it, for the pointer and the arrow keys alike. |
| `HeaderContent` | `RenderFragment?` |  | The tab's own header markup, instead of `Title` and `Icon` - a second line, an avatar, anything. The tab around it - its role, its focus and its keys - stays the component's. Keep `Title` or `Key` set for ActiveKey. |
| `Badge` | `string?` |  | A count or short word after the title - unread messages, or a form's error count set from its OnInvalidSubmit. It is part of the tab's accessible name, so it is read out too. Null shows none. |
| `Dot` | `bool` |  | A small dot after the title, for "something here needs a look" without a number. |
| `DotLabel` | `string` | `"needs attention"` | What a screen reader hears for `Dot`, which is otherwise only seen. |
| `BadgeColor` | `VetoColor` | `VetoColor.Danger` | The colour of `Badge` and `Dot`. |
| `ChildContent` | `RenderFragment?` |  | The panel's content. |

### VetoTabs

A tab list and its panels. Each `VetoTab` child is a tab; the open one's content is the panel. Follows the WAI-ARIA tabs pattern: one Tab stop for the whole list, the arrow keys move between tabs, Home and End jump to the ends.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The `VetoTab` children. |
| `ActiveKey` | `string?` |  | The open tab's key - its `Key`, or its `Title` when it has none. Bind it with `@bind-ActiveKey`. Null, unknown or disabled opens the first tab that is enabled. |
| `ActiveKeyChanged` | `EventCallback<string?>` |  | Raised with the new key when the user opens another tab. |
| `Variant` | `VetoVariant` | `VetoVariant.Underlined` | How the tabs are drawn: `Underlined` (a line under the open tab), `Filled` or `Soft` (pills), or `Outlined` (folder tabs joined to the panel). Any other variant draws as Underlined. |
| `Orientation` | `VetoOrientation` | `VetoOrientation.Horizontal` | A row of tabs above the panel, or a column of them beside it. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The colour of the open tab's marker. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The size of the tabs. |
| `PanelRendering` | `VetoTabsPanelRendering` | `VetoTabsPanelRendering.Lazy` | Which panels exist: the visited ones (the default), only the open one, or all of them. |
| `ActivateOnFocus` | `bool` | `true` | When true an arrow key opens the tab it moves to. False only moves the focus, and Enter or Space opens it - better when opening a tab is slow, a fetch say. |
| `Label` | `string?` |  | The tab list's accessible name, when nothing on the page already names it. |
