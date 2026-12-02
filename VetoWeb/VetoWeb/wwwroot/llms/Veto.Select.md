# Veto.Select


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

```



## Documentation


## API reference

### VetoKeyedSelect<TItem, TKey>

A `VetoSelect ` over model objects that binds one of their keys - an id - instead of the object: `Items` are cars, `@bind-Value` is the chosen car's id.

Inherits `VetoSingleSelectBase<TItem, TKey>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ItemKey` | `Func<TItem, TKey>` | `default!` | **Required.** An option's key: what picking it writes to the value. |

### VetoMultiSelect<TItem>

Picks any number of values from a list, shown as removable chips in the field, with select-all and optional search. Bound to an `IReadOnlyList ` of the items.

Inherits `VetoSelectBase<TItem, IReadOnlyList<TItem>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ShowSelectAll` | `bool` |  | Shows a "Select all" row at the top of the list, acting on the options in view. |
| `SelectAllText` | `string` | `"Select all"` | The select-all row's text. |
| `MaxSelected` | `int?` |  | The most options that may be chosen. Null for no limit; further options are refused once it is reached. |
| `MaxChips` | `int?` |  | The most chips shown in the field; the rest collapse into a "+N" chip. Null shows them all. |
| `ChipTemplate` | `RenderFragment<TItem>?` |  | Markup for a chip, in place of its option's text. |
| `RemoveLabel` | `Func<string, string>` | `text => $"Remove {text}"` | A chip's remove button's accessible name, given the option's text. |
| `CountText` | `Func<int, string>` | `count => $"{count} selected"` | How the field announces the count, given it - e.g. "3 selected". |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the open field, the chips and the checks. |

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

### VetoSingleSelectBase<TItem, TValue>

The field and list of a single-choice select, shared by `VetoSelect ` (the value is the item) and `VetoKeyedSelect ` (the value is the item's key). A derived control only says how an item maps to the value.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `ValueTemplate` | `RenderFragment<TItem>?` |  | Markup for the chosen option in the closed field, in place of its text. |
| `ValueText` | `Func<TItem, string>?` |  | The chosen option's text in the field, when it should differ from its text in the list - say a car's engine and power after its name. Defaults to `ItemText`. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the open field and the highlighted option. |
