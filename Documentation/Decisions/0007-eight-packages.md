# Decision 7: Publish eight packages

- Status: accepted on 31 December 2026
- Date: 31 December 2026
- Replaces: the rule in [decision 6](0006-package-boundaries.md) that each project is a package

## Context

Version `0.1.0-preview.1` had 25 packages, one for each project. A basic Avalonia map needed three, and the Avalonia sample with navigation used nine.

## Decision

The projects stay as they are, but only eight become packages:

| Package | Projects in it |
| --- | --- |
| `TerraMap.Core` | Core, Abstractions, Markers, Navigation, Setups, Views, Rendering.MapLibre.Styles, and the providers for the location feed, Nominatim, OpenStreetMap, OSRM, Valhalla and VROOM |
| `TerraMap.Rendering.Raster` | Rendering.Raster, Rendering.Skia |
| `TerraMap.Rendering.MapLibre` | Itself |
| `TerraMap.Avalonia` | Avalonia, Avalonia.Android |
| `TerraMap.Maui` | Maui, Maui.Android |
| `TerraMap.Blazor` | Itself |
| `TerraMap.Providers.Mapbox` | Providers.Mapbox, Providers.Mapbox.Android, Rendering.Mapbox, Rendering.Mapbox.Android |
| `TerraMap.Bindings.Mapbox.Android` | Itself |

A project gets a package of its own only if it adds a large or commercial dependency that many apps don't want. MapLibre Native is about 150 MB, and Mapbox has its own terms and SDKs.

`BundledProject` in `Directory.Build.targets` says which project goes into which package. `TerraMap.Packages.Tests.Acceptance` checks the list.

## Consequences

- Most apps install one or two packages.
- `TerraMap.Core` contains providers that an app may not use. They are small and add no dependency that `TerraMap.Core` does not have already.
- `TerraMap.Core` contains the settings of MapLibre styles, but still references no renderer. `ServiceDependencyTests` checks this.
- Publishing needs the Android workloads, because three packages have an Android part.
- Users of `0.1.0-preview.1` have to change their package references.
