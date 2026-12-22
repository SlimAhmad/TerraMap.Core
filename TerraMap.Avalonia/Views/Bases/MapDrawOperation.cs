// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    internal sealed class MapDrawOperation : ICustomDrawOperation
    {
        private readonly ICanvasMapRenderer canvasMapRenderer;
        private readonly Action<Exception> reportFailure;

        public MapDrawOperation(
            Rect bounds,
            ICanvasMapRenderer canvasMapRenderer,
            Action<Exception> reportFailure)
        {
            Bounds = bounds;
            this.canvasMapRenderer = canvasMapRenderer;
            this.reportFailure = reportFailure;
        }

        public Rect Bounds { get; }

        public bool HitTest(Point point) =>
            Bounds.Contains(point);

        public bool Equals(ICustomDrawOperation other) =>
            ReferenceEquals(this, other);

        public void Render(ImmediateDrawingContext context)
        {
            ISkiaSharpApiLeaseFeature leaseFeature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();

            if (leaseFeature is null)
            {
                this.reportFailure(new NotSupportedException(
                    "TerraMap needs the Skia renderer of Avalonia, call UseSkia when the app is built."));

                return;
            }

            using ISkiaSharpApiLease lease = leaseFeature.Lease();

            try
            {
                // Avalonia needs the drawing to be complete when this method returns.
                this.canvasMapRenderer.DrawAsync(lease.SkCanvas).AsTask().GetAwaiter().GetResult();
            }
            catch (Exception exception)
            {
                this.reportFailure(exception);
            }
        }

        public void Dispose()
        { }
    }
}
