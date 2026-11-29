# Veto.Buttons

`VetoButton`, `VetoIconButton`, `VetoButtonGroup` and `VetoButtonReveal`: filled, outlined and text variants, icon-only buttons with an accessible label, grouped buttons and toolbars, and a button that reveals more actions.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try them live in the docs site: [Button](https://veto.blackpanda.be/docs/components/button) · [Icon button](https://veto.blackpanda.be/docs/components/icon-button) · [Button group](https://veto.blackpanda.be/docs/components/button-group) · [Button reveal](https://veto.blackpanda.be/docs/components/button-reveal)


## Install

```powershell
dotnet add package Veto.Buttons
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Buttons
@using Veto.Components.Icon
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoButton Variant="VetoVariant.Filled">Save changes</VetoButton>
<VetoButton Variant="VetoVariant.Outlined">Cancel</VetoButton>

<VetoIconButton Icon="@VetoIcons.Trash" Label="Delete" Color="VetoColor.Danger" />

<VetoButtonGroup Label="View mode">
    <VetoButton Variant="VetoVariant.Outlined">Day</VetoButton>
    <VetoButton Variant="VetoVariant.Outlined">Week</VetoButton>
</VetoButtonGroup>
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/button`. Source and issues: https://github.com/G-HK/Veto

## Right-click menu

```razor
<VetoButton ContextMenuLabel="Report actions" OnClick="Open">
    <ChildContent>Report.pdf</ChildContent>
    <ContextMenu>
        <VetoMenuItem Text="Rename" OnClick="Rename" />
        <VetoMenuItem Text="Delete" Destructive="true" OnClick="Delete" />
    </ContextMenu>
</VetoButton>
```

## API reference

### VetoButton

A button with a label, optional icons either side, and a loading state. Renders an anchor when `Href` is set, so navigation stays real navigation - middle-click, open in a new tab and the status bar all keep working.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The button's label. |
| `StartIcon` | `string?` |  | An icon before the label, normally a constant from `VetoIcons`. |
| `EndIcon` | `string?` |  | An icon after the label - a chevron on a disclosure, an arrow on a link. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The button's size. |
| `Variant` | `VetoVariant` | `VetoVariant.Filled` | The button's visual treatment. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The colour role. |
| `FullWidth` | `bool` |  | Stretches the button to the width of its container. |
| `Rounded` | `bool` |  | Rounds the ends fully, rather than to the usual corner radius. |
| `Loading` | `bool` |  | Swaps the leading icon for a spinner and disables the button. The label stays put, so the button does not change width and shift the layout around it. |
| `Disabled` | `bool` |  | Disables the button. A disabled button never renders as a link. |
| `Type` | `string` | `"button"` | The `type` attribute. Defaults to `button` so a button inside a form never submits it by accident. |
| `Href` | `string?` |  | Navigates here instead of raising `OnClick`, rendering an anchor. |
| `Target` | `string?` |  | The link target, when `Href` is set. |
| `Rel` | `string?` |  | The link's `rel`, when `Href` is set. |
| `OnClick` | `EventCallback<MouseEventArgs>` |  | Raised when the button is activated. |
| `ContextMenu` | `RenderFragment?` |  | A menu opened at the pointer on right-click. Fill it with `VetoMenuItem`s: each does what its `OnClick` says, and choosing one closes the menu. Null leaves right-click to the browser, as does a disabled or loading button. |
| `ContextMenuLabel` | `string?` |  | The accessible name of `ContextMenu`. |
| `LoadingOnClick` | `bool` |  | When true the button shows its loading state for as long as its `OnClick` handler runs, and ignores clicks until it finishes - no double submit, without the page keeping a flag for it. `Loading` still works alongside. |

### VetoButtonGroup

A cluster of related buttons that reads and behaves as one control.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The buttons, separators and labels in the group. |
| `Orientation` | `VetoOrientation` | `VetoOrientation.Horizontal` | Whether the group runs across or down. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The height every button in the group takes. Applied to the group rather than to each button, so the row cannot come out uneven. |
| `Attached` | `bool` | `true` | When true - the default - the buttons share their touching borders and only the group's outer corners are rounded. False leaves them as separate buttons with a gap. |
| `Separators` | `bool` |  | Draws a line between every child. For a line between only some of them, leave this off and place `VetoButtonGroupSeparator` by hand. |
| `FullWidth` | `bool` |  | When true the group stretches to fill its container and the buttons share the width evenly. |
| `Label` | `string?` |  | The group's accessible name. Give one whenever the buttons alone do not say what the cluster is for. |
| `IsToolbar` | `bool` |  | When true the group reports itself as an ARIA `toolbar` rather than a `group`. Use it for the outermost container of a real toolbar; a toolbar should not contain another toolbar. |

### VetoButtonGroupText

A non-interactive label sitting inside a `VetoButtonGroup`.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The label's content. |
| `Bordered` | `bool` | `true` | When false the label loses its border and its muted background, becoming plain text beside the buttons rather than a cap among them. |

### VetoButtonReveal

One button that unfolds into several when the pointer reaches it - the compact form of a toolbar that would otherwise take a whole row. The revealed actions are ordinary `VetoIconButton` children, so they behave exactly as they would anywhere else.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ChildContent` | `RenderFragment?` |  | The buttons the trigger unfolds into. Normally `VetoIconButton`s. |
| `TriggerContent` | `RenderFragment?` |  | Replaces the contents of the trigger button. The button element stays the component's, so `aria-expanded` and the keyboard handling cannot be lost with it. |
| `Icon` | `string?` |  | The trigger's icon, normally a constant from `VetoIcons`. |
| `Label` | `string?` |  | The trigger's accessible name, shown as text when `ShowLabel` is on and used as the cluster's group label. Always supply one. |
| `ShowLabel` | `bool` |  | Whether the trigger's label is drawn beside its icon. Off by default: the point of the component is a cluster that takes one button's worth of room until it is needed. |
| `Tooltip` | `string?` |  | The trigger's tooltip. Falls back to `Label`. |
| `ActionsLabel` | `string?` |  | The revealed group's accessible name, when it should differ from `Label` - "Export formats" under a trigger labelled "Export". |
| `Expanded` | `bool` |  | Whether the actions are showing. Supports `@bind-Expanded`. |
| `ExpandedChanged` | `EventCallback<bool>` |  | Raised when the cluster opens or closes. |
| `OpenOn` | `VetoRevealTrigger` | `VetoRevealTrigger.Hover` | What reveals the actions. Hover by default, with focus and touch alongside it. |
| `Direction` | `VetoRevealDirection` | `VetoRevealDirection.End` | Which way the actions unfold. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The trigger's size. The revealed buttons keep their own. |
| `Variant` | `VetoVariant` | `VetoVariant.Filled` | The trigger's visual treatment. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The trigger's colour role. |
| `Round` | `bool` |  | Draws the trigger as a circle. The speed-dial look. |
| `Gap` | `VetoSpacing` | `VetoSpacing.ExtraSmall` | The gap between the revealed buttons. |
| `Stagger` | `bool` | `true` | Whether each action arrives a moment after the one before it, so the cluster unrolls rather than appearing whole. Ignored by a reader who asked for reduced motion. |
| `OpenDelay` | `int` |  | How long the pointer must be on the cluster before it opens, in milliseconds. Zero by default: unlike a menu, the actions appear beside the trigger rather than over the page, so opening early costs the reader nothing. |
| `CloseDelay` | `int` | `240` | How long the cluster stays open after the pointer leaves, in milliseconds. Long enough that crossing the gap between the trigger and the last action does not close it. |
| `Disabled` | `bool` |  | Disables the trigger and closes the cluster. The actions keep their own state. |
| `OnClick` | `EventCallback<MouseEventArgs>` |  | Makes the trigger a real action rather than a disclosure. When set, a click runs this instead of toggling the cluster - see the remarks on `VetoButtonReveal`. |

### VetoIconButton

A button whose whole content is an icon - toolbar actions, drawer toggles, close buttons. Renders as an anchor when `Href` is set, so navigation stays real navigation.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Icon` | `string?` |  | The icon's SVG markup, normally a constant from `VetoIcons`. |
| `ChildContent` | `RenderFragment?` |  | SVG elements to render instead of `Icon`. |
| `Label` | `string?` |  | The accessible name, also used as the tooltip. Always supply one - an icon on its own is announced as nothing. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The button's size. The icon scales with it. |
| `Variant` | `VetoVariant` | `VetoVariant.Text` | The button's visual treatment. Transparent by default. |
| `Color` | `VetoColor` | `VetoColor.Neutral` | The colour role. |
| `Round` | `bool` |  | Renders the button as a circle rather than a rounded square. |
| `Disabled` | `bool` |  | Disables the button. Ignored when `Href` is set. |
| `Pressed` | `bool?` |  | Marks the button as a toggle and reports its state through `aria-pressed`. Leave null for an ordinary button. |
| `Type` | `string` | `"button"` | The `type` attribute. Defaults to `button` so it never submits a form by accident. |
| `Href` | `string?` |  | Navigates here instead of raising `OnClick`, rendering an anchor. |
| `Target` | `string?` |  | The link target, when `Href` is set. |
| `OnClick` | `EventCallback<MouseEventArgs>` |  | Raised when the button is activated. |
| `Rel` | `string?` |  | The link's `rel`. With `Target="_blank"` it defaults to `noopener noreferrer`. |
