// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using SkiaSharp;

namespace TerraMap.Rendering.Raster.Brokers.Surfaces
{
    internal partial class SurfaceBroker
    {
        private static readonly SKSamplingOptions samplingOptions =
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None);

        public async ValueTask BeginDrawingAsync(SKCanvas canvas, SKRect bounds, SKColor backgroundColor)
        {
            using var paint = new SKPaint();
            paint.Color = backgroundColor;
            canvas.Save();
            canvas.ClipRect(bounds);
            canvas.DrawRect(bounds, paint);
        }

        public async ValueTask EndDrawingAsync(SKCanvas canvas) =>
            canvas.Restore();

        public async ValueTask BeginTurningAsync(SKCanvas canvas, SKPoint center, double degrees)
        {
            canvas.Save();
            canvas.RotateDegrees((float)degrees, center.X, center.Y);
        }

        public async ValueTask EndTurningAsync(SKCanvas canvas) =>
            canvas.Restore();

        public async ValueTask DrawImageAsync(
            SKCanvas canvas,
            SKImage image,
            SKRect sourceBounds,
            SKRect targetBounds,
            double opacity)
        {
            using var paint = new SKPaint();
            paint.Color = SKColors.White.WithAlpha((byte)(opacity * byte.MaxValue));
            canvas.DrawImage(image, sourceBounds, targetBounds, samplingOptions, paint);
        }

        public async ValueTask DrawRotatedImageAsync(
            SKCanvas canvas,
            SKImage image,
            SKRect sourceBounds,
            SKRect targetBounds,
            SKPoint center,
            double rotation,
            double opacity)
        {
            canvas.Save();
            canvas.RotateDegrees((float)rotation, center.X, center.Y);
            await DrawImageAsync(canvas, image, sourceBounds, targetBounds, opacity);
            canvas.Restore();
        }

        public async ValueTask DrawPolygonAsync(SKCanvas canvas, IEnumerable<SKPoint[]> rings, SKColor color)
        {
            using var path = new SKPath { FillType = SKPathFillType.EvenOdd };

            foreach (SKPoint[] ring in rings)
            {
                path.AddPoly(ring, close: true);
            }

            using var paint = new SKPaint { IsAntialias = true, Color = color };
            canvas.DrawPath(path, paint);
        }

        public async ValueTask DrawLineAsync(SKCanvas canvas, SKPoint[] points, SKColor color, double width)
        {
            using var path = new SKPath();
            path.AddPoly(points, close: false);
            using SKPaint paint = CreateOutlinePaint(color, width);
            canvas.DrawPath(path, paint);
        }

        public async ValueTask DrawCircleAsync(SKCanvas canvas, SKPoint center, double radius, SKColor color)
        {
            using var paint = new SKPaint { IsAntialias = true, Color = color };
            canvas.DrawCircle(center, (float)radius, paint);
        }

        public async ValueTask DrawCircleOutlineAsync(
            SKCanvas canvas,
            SKPoint center,
            double radius,
            SKColor color,
            double width)
        {
            using SKPaint paint = CreateOutlinePaint(color, width);
            canvas.DrawCircle(center, (float)radius, paint);
        }

        private static SKPaint CreateOutlinePaint(SKColor color, double width)
        {
            return new SKPaint
            {
                IsAntialias = true,
                IsStroke = true,
                Color = color,
                StrokeWidth = (float)width,
                StrokeCap = SKStrokeCap.Round,
                StrokeJoin = SKStrokeJoin.Round
            };
        }
    }
}
