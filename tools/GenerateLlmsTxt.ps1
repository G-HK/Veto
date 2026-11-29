#Requires -Version 7

<#
.SYNOPSIS
    Generates the llms.txt files the docs site serves for AI coding agents.

.DESCRIPTION
    Writes into VetoWeb/VetoWeb/wwwroot:

      llms.txt            the index (https://llmstxt.org): setup facts and one line per package
      llms/<Package>.md   that package's README plus a parameter table for every component
      llms-full.txt       every package file concatenated, for agents that take one file

    Everything comes from source - each package's README.md and the /// <summary> on every
    [Parameter] - so no build is needed. Re-run it after changing a README or a parameter, and
    commit the output; CI regenerates it and fails when the committed copy is stale.
#>

[CmdletBinding()]
param (
    [string] $SiteUrl = 'https://veto.blackpanda.be'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$src = Join-Path $root 'src'
$out = Join-Path $root 'VetoWeb/VetoWeb/wwwroot'

function Get-SourceFiles([string] $dir, [string] $filter) {
    Get-ChildItem $dir -Recurse -Filter $filter |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' }
}

# XML doc text -> one line of Markdown.
function ConvertFrom-XmlDoc([string] $xml) {
    # Only a cref names a type: cref="Veto.Core.VetoInputBase{TValue}" -> `VetoInputBase<TValue>`.
    # <c> text is code and stays verbatim (`cpu.percent`, `window.opener`).
    $t = [regex]::Replace($xml, '<see\s+cref="(?:\w:)?(?:[\w.]+\.)?([^"]+)"\s*/>',
        { '`' + ($args[0].Groups[1].Value -replace '\{', '<' -replace '\}', '>') + '`' })
    $t = $t -replace '<see\s+(?:langword|href)="([^"]+)"\s*/>', '`$1`' `
            -replace '<(?:paramref|typeparamref)\s+name="([^"]+)"\s*/>', '`$1`' `
            -replace '<c>(.*?)</c>', '`$1`' `
            -replace '<[^>]+>', ' '
    ([System.Net.WebUtility]::HtmlDecode($t) -replace '\s+', ' ').Trim()
}

# Every class with [Parameter]s, merged across partial files: name -> { Base, Summary, Params }.
$classes = [ordered]@{}
$interfaceDocs = @{}   # property name -> summary, for resolving <inheritdoc/>

# Sorted, so the output is identical on Windows and on Linux CI, which list directories differently.
foreach ($file in Get-SourceFiles $src '*.cs' | Sort-Object FullName) {
    $doc = [System.Collections.Generic.List[string]]::new()
    $isParam = $false; $required = $false; $current = $null; $isInterface = $false

    foreach ($line in [IO.File]::ReadAllLines($file.FullName)) {
        $trim = $line.Trim()
        if ($trim.StartsWith('///')) { $doc.Add($trim.Substring(3)); continue }
        if ($trim -match '^\[') {
            if ($trim -match '^\[Parameter\b') { $isParam = $true }
            if ($trim -match '\bEditorRequired\b') { $required = $true }
            continue
        }

        # An <inheritdoc/> leaves this empty; the table falls back to the interface's summary.
        $summary = ''
        if ($doc.Count -and ($doc -join ' ') -match '(?s)<summary>(.*?)</summary>') { $summary = ConvertFrom-XmlDoc $Matches[1] }

        if ($trim -match '^public\s+(?:(?:abstract|sealed|static|partial)\s+)*(class|interface)\s+(\w+(?:<[^>]+>)?)\s*(?::\s*([\w.]+(?:<[^>]+>)?))?') {
            $isInterface = $Matches[1] -eq 'interface'
            $current = $Matches[2]
            if (-not $classes.Contains($current)) {
                $classes[$current] = [pscustomobject]@{ Base = $Matches[3]; Summary = ''; Params = [ordered]@{}; File = $file.FullName }
            }
            if ($summary) { $classes[$current].Summary = $summary }
        }
        # Interface members carry no modifier, so `public` is only required on a class.
        elseif ($current -and ($isInterface -or $trim -match '^public\s') -and
                $trim -match '^(?:public\s+)?(?:(?:virtual|override|required)\s+)?(.+?)\s+(\w+)\s*\{\s*get;[^}]*\}\s*(?:=\s*(.+?);)?\s*$') {
            $type, $name, $default = $Matches[1], $Matches[2], $Matches[3]
            if ($isInterface -and $summary) { $interfaceDocs[$name] = $summary }
            if ($isParam) {
                $classes[$current].Params[$name] = [pscustomobject]@{
                    Type = $type; Default = $default; Summary = $summary; Required = $required
                }
            }
        }

        if ($trim -ne '') { $doc.Clear(); $isParam = $false; $required = $false }
    }
}

function Format-ParamTable($cls) {
    $rows = foreach ($p in $cls.Params.GetEnumerator()) {
        $v = $p.Value
        $text = $v.Summary ? $v.Summary : $interfaceDocs[$p.Key]
        if ($v.Required) { $text = "**Required.** $text" }
        $default = if ($v.Default) { "``$($v.Default)``" } else { '' }
        "| ``$($p.Key)`` | ``$($v.Type)`` | $default | $($text -replace '\|', '\|') |"
    }
    @('| Parameter | Type | Default | Description |', '| --- | --- | --- | --- |') + $rows
}

# One entry per package, Core and Theming first, then layouts and components by name.
$packages = Get-SourceFiles $src '*.csproj' |
    Where-Object { Test-Path (Join-Path $_.DirectoryName 'README.md') } |
    Sort-Object @{ Expression = { $_.BaseName -notin 'Veto.Core', 'Veto.Theming' } }, BaseName

$llmsDir = Join-Path $out 'llms'
Remove-Item $llmsDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item $llmsDir -ItemType Directory | Out-Null

$index = [System.Collections.Generic.List[string]]::new()
$full = [System.Collections.Generic.List[string]]::new()

foreach ($pkg in $packages) {
    $readme = Get-Content (Join-Path $pkg.DirectoryName 'README.md')
    # The first paragraph after the heading, which READMEs wrap over several lines.
    $blurb = (($readme | Select-Object -Skip 1) -join "`n").Trim() -split '\n\s*\n' | Select-Object -First 1
    $blurb = $blurb -replace '\s+', ' '
    $index.Add("- [$($pkg.BaseName)]($SiteUrl/llms/$($pkg.BaseName).md): $blurb")

    # Screenshots are noise to an agent.
    $body = [System.Collections.Generic.List[string]]($readme | Where-Object { $_ -notmatch '^\s*!\[' })
    $components = $classes.GetEnumerator() |
        Where-Object { $_.Value.File.StartsWith($pkg.DirectoryName + [IO.Path]::DirectorySeparatorChar) -and $_.Value.Params.Count } |
        Sort-Object Key

    if ($components) {
        $body.AddRange([string[]]('', '## API reference'))
        foreach ($c in $components) {
            $body.AddRange([string[]]('', "### $($c.Key)", ''))
            if ($c.Value.Summary) { $body.AddRange([string[]]($c.Value.Summary, '')) }
            if ($c.Value.Base -match '^Veto\w*Base') {
                $body.AddRange([string[]]("Inherits ``$($c.Value.Base)``, so it also takes the shared parameters listed in $SiteUrl/llms/Veto.Core.md.", ''))
            }
            $body.AddRange([string[]](Format-ParamTable $c.Value))
        }
    }

    $body | Set-Content (Join-Path $llmsDir "$($pkg.BaseName).md") -Encoding utf8NoBOM
    $full.AddRange($body); $full.Add(''); $full.Add('---'); $full.Add('')
}

@"
# Veto

> Veto is a Blazor component library (WebAssembly, Server, or Blazor Web App) with no third-party
> dependencies. Every component ships as its own NuGet package; the ``Veto`` package references them all.

Facts an agent gets wrong without being told:

- Install everything with ``dotnet add package Veto``, or one component's package (for example ``Veto.Buttons``).
- Link the stylesheet once in ``<head>``: ``<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />``.
- Add ``@using Veto.Core`` plus the package's own namespaces to ``_Imports.razor``. Namespaces do not follow the package id (all ``Veto.Layout.*`` packages share ``Veto.Components.Layout``), so copy them from the Setup section of each package page below.
- Sizing, spacing and position parameters shared by every component are prefixed ``Root`` (``RootWidth``, ``RootPadding``, ``RootZIndex``, ...). There is no plain ``Width``/``Padding`` on most components; those names belong to specific components only.
- Components that inherit ``VetoComponentBase`` or ``VetoInputBase`` (nearly all; each package page says so) accept ``Class``, ``Style``, ``Id``, ``TestId``, ``Visible`` and arbitrary extra HTML attributes.
- Colours, sizes and variants are enums: ``VetoColor``, ``VetoSize``, ``VetoVariant``. Icons are string constants on ``VetoIcons``.

## Packages

$($index -join "`n")

## Optional

- [Everything in one file]($SiteUrl/llms-full.txt): every package page above, concatenated.
- [Docs site with live demos]($SiteUrl/)
- [Source](https://github.com/G-HK/Veto)
"@ | Set-Content (Join-Path $out 'llms.txt') -Encoding utf8NoBOM

$full | Set-Content (Join-Path $out 'llms-full.txt') -Encoding utf8NoBOM

Write-Host "Wrote llms.txt, llms-full.txt and $($packages.Count) package files to $out"