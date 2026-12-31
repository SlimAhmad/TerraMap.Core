// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Skia;

namespace TerraMap.Maui.Views.Bases
{
    public partial class MapBase
    {
        private ICanvasMapRenderer initializedRenderer;
        private MapViewport mapViewport;
        private SKImage frame;
        private bool isDrawing;
        private bool isFrameOutdated;

        /// <inheritdoc />
        protected override void OnPaintSurface(SKPaintSurfaceEventArgs eventArgs)
        {
            base.OnPaintSurface(eventArgs);
            eventArgs.Surface.Canvas.Clear(SKColors.Transparent);

            if (this.frame is not null)
            {
                eventArgs.Surface.Canvas.DrawImage(this.frame, SKRect.Create(eventArgs.Info.Size));
            }

            UpdateViewport(eventArgs.Info);
        }

        // The first drawing is the first moment that MAUI knows the size in pixels.
        private async void UpdateViewport(SKImageInfo imageInfo)
        {
            ICanvasMapRenderer canvasMapRenderer = Renderer;

            bool isSameSize = this.mapViewport?.Width == Width
                && this.mapViewport?.Height == Height
                && this.mapViewport?.PixelRatio == imageInfo.Width / Width;

            if (canvasMapRenderer is null || Width <= 0 || Height <= 0 || isSameSize)
            {
                return;
            }

            bool isFirstSize = this.mapViewport is null;

            this.mapViewport = new MapViewport
            {
                Width = Width,
                Height = Height,
                PixelRatio = imageInfo.Width / Width
            };

            MapViewport newMapViewport = this.mapViewport;

            await ReportFailureAsync(() => isFirstSize
                ? InitializeRendererAsync(canvasMapRenderer, newMapViewport)
                : canvasMapRenderer.ResizeAsync(newMapViewport));

            DrawFrames();
        }

        private async ValueTask InitializeRendererAsync(
            ICanvasMapRenderer canvasMapRenderer,
            MapViewport newMapViewport)
        {
            var mapState = new MapState
            {
                Camera = InitialCamera ?? new MapCamera { Center = new Coordinate() },
                Viewport = newMapViewport,
                Constraints = Constraints
            };

            await canvasMapRenderer.InitializeAsync(mapState);

            if (canvasMapRenderer == Renderer)
            {
                this.initializedRenderer = canvasMapRenderer;
                Ready?.Invoke(this, EventArgs.Empty);
            }
        }

        // A renderer can take longer than one frame of the screen, so it draws on another thread.
        // The control paints the last complete frame.
        private async void DrawFrames()
        {
            this.isFrameOutdated = true;

            if (this.isDrawing)
            {
                return;
            }

            this.isDrawing = true;

            while (this.isFrameOutdated && this.initializedRenderer is not null)
            {
                this.isFrameOutdated = false;
                await ReportFailureAsync(() => DrawFrameAsync(this.initializedRenderer, this.mapViewport));
            }

            this.isDrawing = false;
        }

        private async ValueTask DrawFrameAsync(
            ICanvasMapRenderer canvasMapRenderer,
            MapViewport frameViewport)
        {
            SKImage newFrame = await Task.Run(async () =>
                await CreateFrameAsync(canvasMapRenderer, frameViewport));

            if (canvasMapRenderer == Renderer)
            {
                ShowFrame(newFrame);
            }
            else
            {
                newFrame.Dispose();
            }
        }

        private static async ValueTask<SKImage> CreateFrameAsync(
            ICanvasMapRenderer canvasMapRenderer,
            MapViewport frameViewport)
        {
            float pixelRatio = (float)frameViewport.PixelRatio;

            var imageInfo = new SKImageInfo(
                width: (int)Math.Round(frameViewport.Width * pixelRatio),
                height: (int)Math.Round(frameViewport.Height * pixelRatio));

            using SKSurface surface = SKSurface.Create(imageInfo);
            surface.Canvas.Scale(pixelRatio);
            await canvasMapRenderer.DrawAsync(surface.Canvas);

            return surface.Snapshot();
        }

        private void ShowFrame(SKImage newFrame)
        {
            this.frame?.Dispose();
            this.frame = newFrame;
            InvalidateSurface();
        }
    }
}
