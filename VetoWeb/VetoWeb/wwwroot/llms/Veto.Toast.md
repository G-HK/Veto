# Veto.Toast

Toast notifications. `VetoToastHost` renders them and `IVetoToastService` raises them from anywhere.

Part of [Veto](https://github.com/G-HK/Veto), a Blazor component library with no third-party dependencies. Install the `Veto` package instead to get every component at once.

Try it live in the docs site: <https://veto.blackpanda.be/docs/components/toast>

## Install

```powershell
dotnet add package Veto.Toast
```

## Setup

Add the namespaces to `_Imports.razor`:

```razor
@using Veto.Core
@using Veto.Components.Toast
```

Link the stylesheet once, inside `<head>` in `App.razor` or `index.html`:

```html
<link rel="stylesheet" href="_content/Veto.Core/VetoStyles.css" />
```

Register the service in `Program.cs`:

```csharp
builder.Services.AddVetoToast();
```

## Usage

```razor
@* Once, in the layout: *@
<VetoToastHost />

@* Anywhere else: *@
@inject IVetoToastService Toasts

<button @onclick="Save">Save</button>

@code {
    private void Save() => Toasts.Success("Saved");
}
```

## Following a task

```csharp
await Toasts.TrackAsync(SaveAsync(), "Saving…", "Saved", "Could not save");
```

## Documentation

Every parameter, with a live demo, is documented on the Veto docs site at `/docs/components/toast`. Source and issues: https://github.com/G-HK/Veto

## API reference

### VetoToastHost

Renders every toast `IVetoToastService` raises. Place one in the app's layout - once, near the root - and nothing else has to know toasts exist.

Inherits `VetoComponentBase`, so it also takes the shared parameters listed in https://veto.blackpanda.be/llms/Veto.Core.md.

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `Position` | `VetoToastPosition` | `VetoToastPosition.TopRight` | Where toasts go unless one asks for somewhere else. |
| `Animation` | `VetoToastAnimation` | `VetoToastAnimation.Fade` | How toasts arrive and leave unless one asks for something else. |
| `Duration` | `int` | `5000` | How long a toast stays, in milliseconds, unless it says otherwise. |
| `AnimationDuration` | `int` | `250` | How long the arrival and departure animations run, in milliseconds. Also how long a dismissed toast stays in the DOM, since removing it any sooner would cut its exit short. |
| `MaxToasts` | `int` | `5` | The most toasts on screen at once. Raising one beyond the limit retires the oldest that is not sticky. Zero means no limit. |
| `Duplicates` | `VetoToastDuplicates` | `VetoToastDuplicates.Allow` | What happens when a toast is raised whose message is already on screen: show it anyway, drop it, or fold it into the existing one and count the repeat. |
| `ShowProgress` | `bool` | `true` | Whether a bar counts each toast's remaining time down. Never drawn on a sticky toast. |
| `ShowCloseButton` | `bool` | `true` | Whether toasts carry a close button. |
| `CloseOnClick` | `bool` |  | Whether clicking anywhere on a toast dismisses it. |
| `PauseOnHover` | `bool` | `true` | Whether the countdown holds while the pointer is over a toast. On by default, so a toast is never snatched away mid-read. |
| `NewestOnTop` | `bool` | `true` | Whether the newest toast sits nearest the screen edge. On by default: the newest message is the one worth reading first. |
| `Size` | `VetoSize` | `VetoSize.Medium` | The size of a toast. |
| `Bordered` | `bool` | `true` | When false a toast drops its outline and its type stripe, leaning on the shadow alone to lift it off the page. The icon keeps the type's colour, so what kind of message it is survives losing the stripe. |
| `AriaLabel` | `string` | `"Notifications"` | The accessible name of each stack region. |
| `CloseLabel` | `string` | `"Dismiss"` | The accessible name of a toast's close button. |
