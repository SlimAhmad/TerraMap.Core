// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using SkiaSharp;

namespace TerraMap.Rendering.Raster.Brokers.Surfaces
{
    internal partial interface ISurfaceBroker
    {
        ValueTask BeginDrawingAsync(SKCanvas canvas, SKRect bounds, SKColor backgroundColor);
        ValueTask EndDrawingAsync(SKCanvas canvas);
        ValueTask BeginTurningAsync(SKCanvas canvas, SKPoint center, double degrees);
        ValueTask EndTurningAsync(SKCanvas canvas);

        ValueTask DrawImageAsync(
            SKCanvas canvas,
            SKImage image,
            SKRect sourceBounds,
            SKRect targetBounds,
            double opacity);

        ValueTask DrawRotatedImageAsync(
            SKCanvas canvas,
            SKImage image,
            SKRect sourceBounds,
            SKRect targetBounds,
            SKPoint center,
            double rotation,
            double opacity);

        ValueTask DrawPolygonAsync(SKCanvas canvas, IEnumerable<SKPoint[]> rings, SKColor color);
        ValueTask DrawLineAsync(SKCanvas canvas, SKPoint[] points, SKColor color, double width);
        ValueTask DrawCircleAsync(SKCanvas canvas, SKPoint center, double radius, SKColor color);

        ValueTask DrawCircleOutlineAsync(
            SKCanvas canvas,
            SKPoint center,
            double radius,
            SKColor color,
            double width);
    }
}
