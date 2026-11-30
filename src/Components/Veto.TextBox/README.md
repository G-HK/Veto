# Veto.TextBox

A text input with a label, helper text and validation, bound to any type that can be parsed from text.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/text-box>

## Install

```powershell
dotnet add package Veto.TextBox
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.TextBox
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

## Usage

```razor
<VetoTextBox TValue="string"
             Label="Project name"
             Placeholder="e.g. Veto"
             HelperText="Shown until the field becomes invalid."
             @bind-Value="_name" />

<VetoTextBox TValue="string" Label="Title" Clearable="true"
             MaxLength="40" ShowCounter="true" @bind-Value="_title" />

<VetoTextBox TValue="decimal?" Label="Price" Prefix="$" Suffix="USD" @bind-Value="_price" />
```

`VetoTextArea` is the multiline version, bound to a string. It grows with its content from `Rows` to `MaxRows` lines, then scrolls:

```razor
<VetoTextArea Label="Description" Rows="3" MaxRows="8"
              MaxLength="500" ShowCounter="true" @bind-Value="_description" />

@* Copy and collapse buttons, top right by default; ActionsCorner="VetoTextCorner.TopStart" for top left. *@
<VetoTextArea Label="Notes" Copyable="true" Collapsible="true" @bind-Collapsed="_collapsed" @bind-Value="_notes" />
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/text-box` and `/docs/components/text-area`. Source and issues: https://github.com/G-HK/Veto
