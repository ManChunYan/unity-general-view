# GeneralView

GeneralView is a lightweight Unity package for creating, opening, closing, and switching UI views through a small controller and view lifecycle.

## Installation

Install the package from Unity Package Manager with a Git URL:

```text
https://github.com/ManChunYan/unity-general-view.git
```

This repository is structured as a Unity Package Manager package at the repository root.

## Quick Start

Create a controller and provide an asset provider:

```csharp
using general.view;

var controller = GeneralViewManager.CreateGeneralView();
controller.Setup(assets, sound, language);
controller.CreateStaticView("MainMenu");
```

Views should inherit from `ViewBase`:

```csharp
using System.Collections;
using general.view;

public class MainMenuView : ViewBase
{
    protected override void OnOpenView(IViewData viewData)
    {
        // Read view data and refresh UI here.
    }

    protected override IEnumerator OnViewOpening(IViewData viewData)
    {
        yield return null;
    }
}
```

Your `IViewAssets` implementation must return a prefab named by the `ViewId` string. The prefab must contain a component that inherits from `ViewBase`.

## Samples

Import `General View Demo` from Package Manager to see a minimal open, close, and view switching example.

## Repository Structure

```text
Runtime/      Package runtime scripts
Samples~/    Importable Package Manager samples
package.json Unity package manifest
```

## Notes

- `IViewAssets` is required before creating views.
- `IViewSound` and `IViewLanguage` are optional. Helper methods now fail gracefully when optional services are not configured.
