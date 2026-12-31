# Decision 6: Start with few packages

- Status: accepted on 22 December 2026, when pull request 1 was merged. [Decision 7](0007-eight-packages.md) changes which projects become packages
- Date: 22 December 2026

## Context

The brief lists about 25 projects and warns against creating too many too early.

## Decision

Phase 0 creates only these:

| Project | Role |
| --- | --- |
| `TerraMap.Abstractions` | Renderer, provider and exception contracts |
| `TerraMap.Core` | Brokers, services, clients and models |
| `TerraMap.Core.Tests.Unit` | Unit tests and the architecture test |
| `TerraMap.Core.Tests.Acceptance` | Client tests against WireMock.Net |
| `TerraMap.Infrastructure` | Generates the GitHub workflows with ADotNet |

Each later project arrives with the phase that needs it:

| Phase | Projects |
| --- | --- |
| 2 | `TerraMap.Rendering.Raster`, `TerraMap.Providers.OpenStreetMap`, the first `TerraMap.Avalonia` control and sample, `TerraMap.Tests.Integration` and its Aspire AppHost |
| 3 | `TerraMap.Rendering.Skia` (the contract of renderers that draw on a SkiaSharp canvas), `TerraMap.Rendering.MapLibre`, `TerraMap.Rendering.MapLibre.Styles` (the style documents that the native and the web renderer share), `TerraMap.Blazor` with the first map component, and `TerraMap.Bindings.MapLibre.*` if decision 2 falls back to them |
| 4 | `TerraMap.Rendering.Mapbox`, `TerraMap.Providers.Mapbox`, `TerraMap.Bindings.Mapbox.*` |
| 5 | `TerraMap.Views`, `TerraMap.Maui`, `TerraMap.Maui.Android`, `TerraMap.Avalonia.Android`, and the full `TerraMap.Avalonia` and `TerraMap.Blazor` |
| 6 | `TerraMap.Navigation` and the routing and geocoding providers |
| After 7 | `TerraMap.Markers`, which works with every renderer, so that no renderer has to know about vehicles |

A folder becomes its own package only when a second package needs it.

Core and Abstractions never reference Avalonia, MAUI, Blazor, MapLibre or Mapbox. `ServiceDependencyTests` checks this on every build.

## Consequences

- Geometry, tiles, caching and location stay as folders in `TerraMap.Core` for now.
- Splitting one out later is a breaking change for anyone who references its types by assembly.
