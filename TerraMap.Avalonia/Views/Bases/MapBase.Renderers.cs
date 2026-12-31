// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Avalonia.Threading;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Avalonia.Models.Bases;
using TerraMap.Rendering.Skia;

namespace TerraMap.Avalonia.Views.Bases
{
    public partial class MapBase
    {
        private async void UpdateViewport()
        {
            ICanvasMapRenderer canvasMapRenderer = Renderer;

            if (canvasMapRenderer is null || this.topLevel is null || Bounds.Width <= 0 || Bounds.Height <= 0)
            {
                return;
            }

            var mapViewport = new MapViewport
            {
                Width = Bounds.Width,
                Height = Bounds.Height,
                PixelRatio = this.topLevel.RenderScaling
            };

            if (this.initializedRenderer == canvasMapRenderer)
            {
                await ReportFailureAsync(() => canvasMapRenderer.ResizeAsync(mapViewport));
            }
            else
            {
                await ReportFailureAsync(() => InitializeRendererAsync(canvasMapRenderer, mapViewport));
            }
        }

        private async ValueTask InitializeRendererAsync(
            ICanvasMapRenderer canvasMapRenderer,
            MapViewport mapViewport)
        {
            var mapState = new MapState
            {
                Camera = InitialCamera ?? new MapCamera { Center = new Coordinate() },
                Viewport = mapViewport,
                Constraints = Constraints
            };

            await canvasMapRenderer.InitializeAsync(mapState);
            this.initializedRenderer = canvasMapRenderer;
            Ready?.Invoke(this, EventArgs.Empty);
            InvalidateVisual();
        }

        private async ValueTask ReportFailureAsync(Func<ValueTask> function)
        {
            try
            {
                await function();
            }
            catch (Exception exception)
            {
                ReportFailure(exception);
            }
        }

        private void ReportFailure(Exception exception) =>
            Dispatcher.UIThread.Post(() => Failed?.Invoke(this, new MapFailedEventArgs(exception)));
    }
}
