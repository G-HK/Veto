---
name: use-veto-components
description: Install and use Veto Blazor components correctly: packages, stylesheet, namespaces and Root* parameters.
---

# Use Veto components

Veto is a Blazor component library (WebAssembly, Server or Blazor Web App) with no third-party dependencies.

## Steps

1. Read the overview: https://veto.blackpanda.be/llms.txt (or the MCP tool `get_overview`).
2. Install: `dotnet add package Veto` for everything, or one package such as `Veto.Buttons`.
3. Link the stylesheet once in `<head>`: `<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />`.
4. Copy the namespaces from the package's Setup section into `_Imports.razor`. Namespaces do not follow the package id.
5. Before writing markup, read the package page: `https://veto.blackpanda.be/llms/<PackageId>.md` (or MCP `get_package_docs`).

## Rules

- Sizing, spacing and position parameters are prefixed `Root` (`RootWidth`, `RootPadding`). Do not invent plain `Width`/`Padding`.
- Colours, sizes and variants are enums: `VetoColor`, `VetoSize`, `VetoVariant`. Icons are constants on `VetoIcons`.
- Only use parameters that the package page lists.
