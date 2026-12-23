// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

namespace TerraMap.Avalonia.Views.Bases
{
    /// <summary>
    /// Removes what Avalonia has drawn in a place, so that a native view under Avalonia shows there.
    /// </summary>
    internal sealed class ClearWindowDrawOperation : ICustomDrawOperation
    {
        public ClearWindowDrawOperation(Rect bounds) =>
            Bounds = bounds;

        public Rect Bounds { get; }

        public bool HitTest(Point point) =>
            Bounds.Contains(point);

        public bool Equals(ICustomDrawOperation other) =>
            other is ClearWindowDrawOperation clearWindowDrawOperation
                && clearWindowDrawOperation.Bounds == Bounds;

        public void Render(ImmediateDrawingContext context)
        {
            using ISkiaSharpApiLease lease = context.TryGetFeature<ISkiaSharpApiLeaseFeature>()?.Lease();

            if (lease is not null)
            {
                using var paint = new SKPaint();
                paint.BlendMode = SKBlendMode.Clear;
                lease.SkCanvas.DrawRect(Bounds.ToSKRect(), paint);
            }
        }

        public void Dispose()
        { }
    }
}
