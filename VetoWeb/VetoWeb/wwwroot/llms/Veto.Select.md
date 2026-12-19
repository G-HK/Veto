# Veto.Select

Pick one value - or, with `VetoMultiSelect`, several - from a list: a styled, keyboard-complete replacement for a native select, generic over the value type, with optional search.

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

@* Model objects bound by key: the value is the chosen car's Id. ValueText sets the field's own text. *@
<VetoKeyedSelect TItem="Car" TKey="int?" Label="Car" Items="_cars" ItemKey="c => c.Id"
                 ItemText='c => $"{c.Make} {c.Model}"' ItemDisabled="c => c.Discontinued"
                 ValueText='c => $"{c.Make} {c.Model} · {c.Engine} · {c.Power} hp"'
                 @bind-Value="_carId" />
```

`VetoMultiSelect` picks any number, shown as removable chips, bound to an `IReadOnlyList<T>`:

```razor
<VetoMultiSelect TItem="string" Label="Tags" Items="_tags" ShowSelectAll="true" @bind-Value="_chosen" />

@code { IReadOnlyList<string> _chosen = []; }
```

Options can also be written as `VetoSelectOption` children, in all three, after any `Items`: for a short fixed list, labels from the page's localizer or fields, or an option behind an `@if`, which still lands where it is written. Its type comes from `Value`. Child content draws that option's row, ahead of `ItemTemplate`; the field and chips show its `Text`.

```razor
<VetoSelect TValue="string" Label="Priority" @bind-Value="_priority">
    <VetoSelectOption Value='"low"' Text="Low" />
    <VetoSelectOption Value='"high"' Text="High">High <span class="badge">recommended</span></VetoSelectOption>
    @if (_canEscalate)
    {
        <VetoSelectOption Value='"urgent"' Text="Urgent" Disabled="_frozen" />
    }
</VetoSelect>

@code { string? _priority = "low"; bool _canEscalate = true, _frozen; }
```

All three follow the WAI-ARIA combobox pattern: Arrow Down, Enter or Space open the list; arrows, Home/End and Page Up/Down move the highlight (skipping disabled options); typing letters jumps to a match; Enter picks; Escape and Tab close. Focus stays on the field and the highlighted option is announced through `aria-activedescendant`.

The list opens in the browser's top layer, so no ancestor with `overflow: hidden` or its own stacking context can clip or cover it. It does not yet flip above a field near the bottom of the screen.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/select` and `/docs/components/multi-select`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoKeyedSelect<TItem, TKey>

A `VetoSelect<TValue>` over model objects that binds one of their keys - an id - instead of the object: `Items` are cars, `@bind-Value` is the chosen car's id.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TItem>?` |  | The options. `VetoSelectOption<TItem>` children follow them. |
| `ChildContent` | `RenderFragment?` |  | `VetoSelectOption<TItem>` children: options written in markup, listed after `Items` in markup order. |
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
| `ValueTemplate` | `RenderFragment<TItem>?` |  | Markup for the chosen option in the closed field, in place of its text. |
| `ValueText` | `Func<TItem, string>?` |  | The chosen option's text in the field, when it should differ from its text in the list - say a car's engine and power after its name. Defaults to `ItemText`. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the open field and the highlighted option. |
| `ItemKey` | `Func<TItem, TKey>` | `default!` | **Required.** An option's key: what picking it writes to the value. |

### VetoMultiSelect<TItem>

Picks any number of values from a list, shown as removable chips in the field, with select-all and optional search. Bound to an `IReadOnlyList<T>` of the items.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TItem>?` |  | The options. `VetoSelectOption<TItem>` children follow them. |
| `ChildContent` | `RenderFragment?` |  | `VetoSelectOption<TItem>` children: options written in markup, listed after `Items` in markup order. |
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
| `ShowSelectAll` | `bool` |  | Shows a "Select all" row at the top of the list, acting on the options in view. |
| `SelectAllText` | `string` | `"Select all"` | The select-all row's text. |
| `MaxSelected` | `int?` |  | The most options that may be chosen. Null for no limit; further options are refused once it is reached. |
| `MaxChips` | `int?` |  | The most chips shown in the field; the rest collapse into a "+N" chip. Null shows them all. |
| `ChipTemplate` | `RenderFragment<TItem>?` |  | Markup for a chip, in place of its option's text. |
| `RemoveLabel` | `Func<string, string>` | `text => $"Remove {text}"` | A chip's remove button's accessible name, given the option's text. |
| `CountText` | `Func<int, string>` | `count => $"{count} selected"` | How the field announces the count, given it - e.g. "3 selected". |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the open field, the chips and the checks. |

### VetoSelect<TValue>

Picks one value from a list - a styled, keyboard-complete replacement for a native select, generic over the value type, with optional search.

Inherits `VetoInputBase<TValue>`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Items` | `IEnumerable<TItem>?` |  | The options. `VetoSelectOption<TItem>` children follow them. |
| `ChildContent` | `RenderFragment?` |  | `VetoSelectOption<TItem>` children: options written in markup, listed after `Items` in markup order. |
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
| `ValueTemplate` | `RenderFragment<TItem>?` |  | Markup for the chosen option in the closed field, in place of its text. |
| `ValueText` | `Func<TItem, string>?` |  | The chosen option's text in the field, when it should differ from its text in the list - say a car's engine and power after its name. Defaults to `ItemText`. |
| `Color` | `VetoColor` | `VetoColor.Primary` | The accent of the open field and the highlighted option. |

### VetoSelectOption<TItem>

One option of a `VetoSelect<TValue>`, `VetoMultiSelect` or `VetoKeyedSelect<TItem, TKey>`, written in markup instead of `Items`: for a short fixed list, a label from the page's localizer or fields, an option behind an `@if`, or one option drawn its own way.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Value` | `TItem` | `default!` | **Required.** The option: what picking it gives the select. |
| `Text` | `string?` |  | Shown in the list and the field, matched by search and type-ahead. Defaults to the select's `ItemText`, then `ToString()`. |
| `Disabled` | `bool` |  | Shown, but cannot be picked or highlighted. |
| `ChildContent` | `RenderFragment?` |  | This option's row in the list, ahead of the select's `ItemTemplate`. The field and chips still show `Text`. |
