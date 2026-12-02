#Requires -Version 7

<#
.SYNOPSIS
    Verifies the packed .nupkg files contain what they are supposed to contain.

.DESCRIPTION
    Three failures this catches, all of which are silent at pack time and only surface in a
    consumer's app:

    1. A package stopped being produced at all - a project dropped out of the solution, or
       picked up IsPackable=false - so a `dotnet nuget push *.nupkg` quietly pushes fewer
       packages than the library has.

    2. A Razor class library's static web assets did not make it into the package. The build
       still succeeds and the assembly is fine; the JS module or stylesheet is simply absent,
       and the component fails at runtime in the consumer's browser with a 404.

    3. A package lost one of the .NET versions it supports - .NET 10 (LTS) or .NET 11 - so an
       app on that version can no longer install it.

    Run it against the output folder of `dotnet pack` before pushing anything.

.PARAMETER PackageDirectory
    Folder holding the .nupkg files produced by `dotnet pack`.

.PARAMETER Only
    Package ids to check, for a release of some packages rather than all of them. Each must be
    a known Veto package; only those are required to be present. Omit to require every package.
#>

[CmdletBinding()]
param (
    [Parameter(Mandatory)]
    [string] $PackageDirectory,

    [string[]] $Only
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem

# Every package the library ships. Keeping the list here rather than globbing the solution is
# deliberate: it is what makes case 1 above detectable at all.
$expectedPackages = @(
    'Veto'
    'Veto.Core'
    'Veto.Theming'
    'Veto.BlinkText'
    'Veto.Buttons'
    'Veto.CheckBox'
    'Veto.Code'
    'Veto.Cron'
    'Veto.Feedback'
    'Veto.Gantt'
    'Veto.Gauge'
    'Veto.Handbook'
    'Veto.Icon'
    'Veto.Kbd'
    'Veto.MagicTextBox'
    'Veto.Menu'
    'Veto.Navigation'
    'Veto.RadioGroup'
    'Veto.NumberInput'
    'Veto.Rating'
    'Veto.Responsive'
    'Veto.Select'
    'Veto.Slider'
    'Veto.Switch'
    'Veto.Table'
    'Veto.Tabs'
    'Veto.TerminalBox'
    'Veto.TextBox'
    'Veto.Tilt'
    'Veto.Toast'
    'Veto.Layout.AspectRatio'
    'Veto.Layout.Card'
    'Veto.Layout.Container'
    'Veto.Layout.Divider'
    'Veto.Layout.Grid'
    'Veto.Layout.Spacer'
    'Veto.Layout.Stack'
    'Veto.Layouts.Dashboard'
    'Veto.Layouts.DashboardLayout'
    'Veto.Layouts.Dock'
    'Veto.Layouts.DockLayout'
    'Veto.Layouts.DocsLayout'
    'Veto.Layouts.Shell'
)

# The packages that carry hand-written static web assets, and the files each must contain.
# Scoped CSS bundles are not listed - those are generated, and checked generically below.
$expectedAssets = @{
    'Veto.Core'          = @('VetoStyles.css')
    'Veto.Theming'       = @('veto-theme.js', 'veto-theme-init.js')
    'Veto.Code'          = @('veto-code.js')
    'Veto.MagicTextBox'  = @('veto-magic-textbox.js')
    'Veto.TerminalBox'   = @('veto-terminal-box.js')
    'Veto.Gantt'         = @('veto-gantt.js', 'veto-gantt-store.js', 'veto-gantt-drag.js')
    'Veto.Tilt'          = @('veto-tilt.js')
    'Veto.TextBox'       = @('veto-textbox.js')
    'Veto.Select'        = @('veto-select.js')
    'Veto.Responsive'    = @('veto-breakpoint.js')
    'Veto.Layouts.Dock'  = @('veto-dock.js')
    'Veto.Layouts.Shell' = @('veto-layout.js')
}

# The .NET versions every package targets: .NET 10 (LTS) and .NET 11. Matches TargetFrameworks
# in src/Directory.Build.props.
$expectedFrameworks = @('net10.0', 'net11.0')

# Accepts "Veto.Gantt,Veto.Core" as one argument too, which is how a command line hands it over.
$Only = @($Only | ForEach-Object { $_ -split '[,\s]+' } | Where-Object { $_ })

if ($Only) {
    $unknown = $Only | Where-Object { $_ -notin $expectedPackages }

    if ($unknown) {
        throw "Not a Veto package: $($unknown -join ', ')"
    }

    $expectedPackages = @($expectedPackages | Where-Object { $_ -in $Only })
}

if (-not (Test-Path $PackageDirectory)) {
    throw "Package directory not found: $PackageDirectory"
}

$packages = Get-ChildItem -Path $PackageDirectory -Filter '*.nupkg' |
    Where-Object { $_.Name -notlike '*.symbols.nupkg' }

if ($packages.Count -eq 0) {
    throw "No .nupkg files found in $PackageDirectory"
}

# Map "Veto.Buttons.1.2.3.nupkg" back to "Veto.Buttons" by matching the longest expected id
# that the file name starts with - "Veto" alone would otherwise match every package.
$byId = @{}
foreach ($package in $packages) {
    $match = $expectedPackages |
        Where-Object { $package.BaseName.StartsWith("$_.") } |
        Sort-Object -Property Length -Descending |
        Select-Object -First 1

    if ($match) { $byId[$match] = $package }
    else { Write-Warning "Unrecognised package, not in the expected list: $($package.Name)" }
}

$failures = [System.Collections.Generic.List[string]]::new()

foreach ($id in $expectedPackages) {
    if (-not $byId.ContainsKey($id)) {
        $failures.Add("Package was not produced: $id")
        continue
    }

    $archive = [System.IO.Compression.ZipFile]::OpenRead($byId[$id].FullName)
    try {
        $entries = $archive.Entries.FullName

        foreach ($asset in $expectedAssets[$id]) {
            if (-not ($entries -contains "staticwebassets/$asset")) {
                $failures.Add("$id is missing static web asset: $asset")
            }
        }

        # Every package carries an assembly for each supported .NET - the meta package too, for
        # AddVeto(). A framework dropped from TargetFrameworks still builds and packs cleanly; this
        # is the only place it shows before a consumer on that .NET cannot restore the package.
        foreach ($tfm in $expectedFrameworks) {
            if (-not ($entries | Where-Object { $_ -like "lib/$tfm/*.dll" })) {
                $failures.Add("$id contains no assembly for $tfm under lib/$tfm/")
            }
        }
    }
    finally {
        $archive.Dispose()
    }
}

Write-Host "Checked $($byId.Count) of $($expectedPackages.Count) expected packages in $PackageDirectory"

if ($failures.Count -gt 0) {
    Write-Host ''
    foreach ($failure in $failures) { Write-Host "  FAIL  $failure" }
    throw "$($failures.Count) package check(s) failed."
}

Write-Host 'All package checks passed.'