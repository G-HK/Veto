# Veto.Select

Pick one value from a list: a styled, keyboard-complete replacement for a native select, generic over the value type, with optional search.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/select>

## Install

```powershell
dotnet add package Veto.Select
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Select
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoSelect TValue="string" Label="Country" Placeholder="Choose a country"
            Items="_countries" Clearable="true" @bind-Value="_country" />

@* Searchable: typing filters the options. *@
<VetoSelect TValue="string" Label="Time zone" Searchable="true" Items="_zones" @bind-Value="_zone" />

@* Any type, with templates. *@
<VetoSelect TValue="Person" Label="Assignee" Items="_people" ItemText="p => p.Name" @bind-Value="_assignee">
    <ItemTemplate Context="person"><strong>@person.Name</strong> @person.Role</ItemTemplate>
</VetoSelect>
```

It follows the WAI-ARIA combobox pattern: Arrow Down, Enter or Space open the list; arrows, Home/End and Page Up/Down move the highlight (skipping disabled options); typing letters jumps to a match; Enter picks; Escape and Tab close. Focus stays on the field and the highlighted option is announced through `aria-activedescendant`.

The list is positioned in CSS under the field, so it does not yet flip above a field near the bottom of the screen, and an ancestor with `overflow: hidden` clips it.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/select`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoSelect<TValue>

Picks one value from a list - a styled, keyboard-complete replacement for a native select, generic over the value type, with optional search.

Inherits `VetoSelectBase<TValue, TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ValueTemplate` | `RenderFragment<TValue>?` |  | Markup for the chosen value in the closed field, in place of its text. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the open field and the highlighted option. |

### VetoSelectBase<TItem, TValue>

What `VetoSelect ` and `VetoMultiSelect` share: the options and how they are labelled, searching, the open list, the active (highlighted) option and the whole keyboard model of the WAI-ARIA combobox pattern. A derived control decides what picking an option means and draws its own trigger.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TItem>?` |  | The options. |
| `ItemText` | `Func<TItem, string>?` |  | An option's text: shown in the list, matched by search and type-ahead. Defaults to `ToString()`. |
| `ItemDisabled` | `Func<TItem, bool>?` |  | Whether an option is disabled: shown, but cannot be picked or highlighted. |
| `ItemTemplate` | `RenderFragment<TItem>?` |  | Markup for an option in the list, in place of its text. |
| `Searchable` | `bool` |  | A search box in the field that filters the options as the user types. |
| `Filter` | `Func<TItem, string, bool>?` |  | How search matches an option. Defaults to a case-insensitive "contains" on its text. |
| `NoResultsText` | `string` | `"No matches"` | Shown in the list when a search matches nothing. |
| `MaxListHeight` | `string` | `"16rem"` | The list's tallest height, as a CSS length, before it scrolls. |
| `Clearable` | `bool` |  | A button that clears the value while there is one. |
| `ClearLabel` | `string` | `"Clear"` | The clear button's accessible name. |
| `Bordered` | `bool` | `true` | Whether the field draws a border. Off, it keeps the border's space and paints it transparent; focus still shows as a ring, and an invalid field still turns red. |
| `BorderStyle` | `VetoBorderStyle` | `VetoBorderStyle.Solid` | The border's line: solid, dashed, dotted or double. |
| `BorderColor` | `string?` |  | The border's colour, as any CSS colour. Null keeps the variant's. Focus and invalid colours still win. |
| `BorderWidth` | `string?` |  | The border's width, as a CSS length such as `2px`. Null keeps the default. |
| `Background` | `string?` |  | The field's background, as any CSS background - a colour, a gradient. Null keeps the variant's. |
| `OnValueChanged` | `EventCallback<TValue?>` |  | Raised after the bound value changes, with the new value. |
