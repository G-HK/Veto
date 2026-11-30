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
```

`VetoMultiSelect` picks any number, shown as removable chips, bound to an `IReadOnlyList<T>`:

```razor
<VetoMultiSelect TItem="string" Label="Tags" Items="_tags" ShowSelectAll="true" @bind-Value="_chosen" />

@code { IReadOnlyList<string> _chosen = []; }
```

Both follow the WAI-ARIA combobox pattern: Arrow Down, Enter or Space open the list; arrows, Home/End and Page Up/Down move the highlight (skipping disabled options); typing letters jumps to a match; Enter picks; Escape and Tab close. Focus stays on the field and the highlighted option is announced through `aria-activedescendant`.

The list is positioned in CSS under the field, so it does not yet flip above a field near the bottom of the screen, and an ancestor with `overflow: hidden` clips it.

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/select` and `/docs/components/multi-select`. Source and issues: https://github.com/G-HK/Veto
