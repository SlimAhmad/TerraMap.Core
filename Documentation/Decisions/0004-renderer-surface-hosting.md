# Decision 4: Draw into Avalonia where we can, host a native view where we must

- Status: accepted on 22 December 2026, when pull request 1 was merged
- Date: 22 December 2026

## Context

Avalonia's documentation says a hosted native view is always on top. Avalonia controls can't be drawn over it, and transforms don't apply to it. That's a problem for map overlays such as buttons, sheets and callouts. The MapLibre FFI can render either to a window or into textures that the host app draws.

## Decision

| Renderer | Avalonia | MAUI | Blazor |
| --- | --- | --- | --- |
| Raster | Drawn by an Avalonia control | Drawn by a MAUI control | MapLibre GL JS with a raster source |
| MapLibre | FFI texture, with a native view as the fallback | Native view in a handler | MapLibre GL JS |
| Mapbox | Native view on mobile, WebView on desktop | Native view in a handler | Mapbox GL JS |

- `MapBase` in each UI package owns the surface. Core never sees one.
- Several maps can run in one app. There is no static map.

## Consequences

- Raster and texture-based MapLibre maps allow normal Avalonia overlays.
- Mapbox on Avalonia keeps the overlay limit, and the capability matrix will say so.
- Sharing FFI textures with Avalonia's compositor is unproven. Phase 3 must prove it on Windows and Linux before other work relies on it.
