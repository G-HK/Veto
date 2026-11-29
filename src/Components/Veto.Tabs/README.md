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