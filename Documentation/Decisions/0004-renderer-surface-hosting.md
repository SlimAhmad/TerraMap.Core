# Decision 4: Draw into Avalonia where we can, host a native view where we must

- Status: accepted on 22 December 2026, when pull request 1 was merged
- Date: 22 December 2026

## Context

Avalonia's documentation says a hosted native view is always on top. Avalonia controls can't be drawn over it, and transforms don't apply to it. That's a problem for map overlays such as buttons, sheets and callouts. The MapLibre FFI can render either to a window or into textures that the host app draws.

## Decision

| Renderer | Avalonia | MAUI | Blazor |
| --- | --- | --- | --- |
| Raster | Drawn by an Avalonia control | Drawn by a MAUI control | MapLibre GL JS with a raster source |
| MapLibre | FFI frames copied to an Avalonia canvas, with shared textures as a later speed-up | FFI frames copied to a MAUI canvas | MapLibre GL JS |
| Mapbox | Native view on mobile, WebView on desktop | Native view in a handler | Mapbox GL JS |

- `MapBase` in each UI package owns the surface. Core never sees one.
- Several maps can run in one app. There is no static map.

## Consequences

- Raster and MapLibre maps allow normal Avalonia overlays.
- Mapbox on Avalonia keeps the overlay limit, and the capability matrix will say so.

## Update: what phase 3 found

The first version of this decision planned to share the FFI's textures with Avalonia, and to host a native view where that failed. Phase 3 tested this with `Maplibre.NativeFfi` 0.202612.5 and Avalonia 12.2.2.

| Way to show the map | Linux | Windows |
| --- | --- | --- |
| Share the texture | Works. Avalonia controls appear over the map, also when they are translucent or rotated. Tested only with a software Vulkan driver. | Not tested. Avalonia needs a keyed mutex on every shared Direct3D texture, and the FFI doesn't document one. We would probably need to copy each frame to a texture of our own. |
| Copy the pixels | Works with Vulkan and OpenGL. | Not tested, but it needs nothing from the graphics driver that Avalonia uses. |

Copying took 2 to 3 ms a frame at 800 x 600 and 8 to 12 ms at 1920 x 1080, on software drivers. A frame at 60 Hz lasts 16.7 ms.

Texture sharing also depends on the graphics driver. With Mesa's software drivers, for example, Avalonia and the FFI had no kind of texture in common.

So MapLibre maps start with copied pixels on every desktop. This keeps the overlays that a native view would lose, and the same Avalonia control can show raster and MapLibre maps. Shared textures can replace the copy later, where the driver allows it, without a change for apps.

## Update: what phase 5 found

- `TerraMap.Maui` needs no platform code for the raster renderer. It draws on the canvas control of SkiaSharp, which has a version for every MAUI platform. MapLibre can use the same control where the FFI runs, so it needs no native view of its own.
- Renderers with a view of their own implement `INativeMapRenderer`. `NativeMapBase` puts that view in the layout. The small packages `TerraMap.Maui.Android` and `TerraMap.Avalonia.Android` contain the platform code, so the main UI packages build without the Android SDK.
- `MapComponent` picks the right base for the renderer it gets.
- In Avalonia, a native map hides everything that lies over it. The component therefore hides a map that can't start, so that users can read the error.
- The Android sample apps build, but haven't run on a device yet.
