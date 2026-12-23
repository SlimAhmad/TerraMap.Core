// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Markers.Clients.Markers;
using TerraMap.Markers.Models.Clients.Markers.Exceptions;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Rendering.Raster;
using TerraMap.Rendering.Raster.Models.Renderers;

namespace TerraMap.Markers.Tests.Acceptance
{
    /// <summary>
    /// Moves markers on a map that the raster renderer draws. The front of the marker is red and its
    /// back is blue. At this zoom, 10 degrees of longitude are about 114 pixels.
    /// </summary>
    public sealed class MarkerClientTests : IAsyncLifetime
    {
        private const string MarkerId = "car";
        private const string ImageId = "arrow";
        private const int Width = 400;
        private const int Height = 300;
        private const int CenterX = Width / 2;
        private const int CenterY = Height / 2;
        private const int EndX = CenterX + 114;
        private const int ImageSize = 20;
        private static readonly SKColor frontColor = SKColors.Red;
        private static readonly SKColor backColor = SKColors.Blue;
        private readonly RasterMapRenderer rasterMapRenderer;
        private readonly MarkerClient markerClient;

        public MarkerClientTests()
        {
            this.rasterMapRenderer = new RasterMapRenderer(new RasterMapRendererConfiguration());
            var markerConfiguration = new MarkerConfiguration();
            markerConfiguration.MovementDuration = TimeSpan.FromSeconds(1);
            this.markerClient = new MarkerClient(this.rasterMapRenderer, markerConfiguration);
        }

        public async ValueTask InitializeAsync()
        {
            await this.rasterMapRenderer.InitializeAsync(
                new MapState
                {
                    Camera = new MapCamera { Center = CreateCoordinate(longitude: 0), Zoom = 4 },
                    Viewport = new MapViewport { Width = Width, Height = Height, PixelRatio = 1 }
                },
                TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.AddOrUpdateImageAsync(
                CreateMapImage(),
                TestContext.Current.CancellationToken);
        }

        [Fact]
        public async Task ShouldMoveMarkerSmoothlyAndTurnItAsync()
        {
            // given
            await ShowMarkerAsync(longitude: 0);
            await WaitForMarkerAsync(frontX: CenterX, frontY: CenterY - 5, backX: CenterX, backY: CenterY + 5);

            // when
            await ShowMarkerAsync(longitude: 10);

            // then
            await WaitForColorAsync(x: CenterX + 57, y: CenterY);
            await WaitForMarkerAsync(frontX: EndX + 5, frontY: CenterY, backX: EndX - 5, backY: CenterY);
        }

        [Fact]
        public async Task ShouldTapAndRemoveMarkerAsync()
        {
            // given
            var tappedFeatures = new List<(string LayerId, string FeatureId)>();

            this.rasterMapRenderer.FeatureTapped += (_, arguments) =>
                tappedFeatures.Add((arguments.LayerId, arguments.FeatureId));

            var center = new ScreenPoint(X: CenterX, Y: CenterY);
            await ShowMarkerAsync(longitude: 0);

            // when
            await this.rasterMapRenderer.TapAsync(center, TestContext.Current.CancellationToken);
            await this.markerClient.RemoveMarkerByIdAsync(MarkerId, TestContext.Current.CancellationToken);
            await this.rasterMapRenderer.TapAsync(center, TestContext.Current.CancellationToken);

            // then
            tappedFeatures.Should().Equal(("markers", MarkerId));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfMarkerHasNoIdAsync()
        {
            // given
            var invalidMarker = new MarkerAnnotation
            {
                Coordinate = CreateCoordinate(longitude: 0),
                ImageId = ImageId
            };

            // when
            ValueTask addMarkerTask = this.markerClient.AddOrModifyMarkersAsync(
                [invalidMarker],
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MarkerClientValidationException>(addMarkerTask.AsTask);
        }

        public async ValueTask DisposeAsync()
        {
            await this.markerClient.DisposeAsync();
            await this.rasterMapRenderer.DisposeAsync();
        }

        private static Coordinate CreateCoordinate(double longitude) =>
            new Coordinate { Latitude = 0, Longitude = longitude };

        private static MapImage CreateMapImage()
        {
            using var bitmap = new SKBitmap(ImageSize, ImageSize);
            using var canvas = new SKCanvas(bitmap);
            using var frontPaint = new SKPaint();
            frontPaint.Color = frontColor;
            canvas.Clear(backColor);
            canvas.DrawRect(x: 0, y: 0, w: ImageSize, h: ImageSize / 2, frontPaint);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return new MapImage
            {
                Id = ImageId,
                Content = content.ToArray(),
                PixelRatio = 1
            };
        }

        private async ValueTask ShowMarkerAsync(double longitude)
        {
            var marker = new MarkerAnnotation
            {
                Id = MarkerId,
                Coordinate = CreateCoordinate(longitude),
                ImageId = ImageId
            };

            await this.markerClient.AddOrModifyMarkersAsync([marker], TestContext.Current.CancellationToken);
        }

        private async ValueTask WaitForColorAsync(int x, int y)
        {
            await WaitAsync(bitmap =>
                bitmap.GetPixel(x, y) == frontColor || bitmap.GetPixel(x, y) == backColor);
        }

        private async ValueTask WaitForMarkerAsync(int frontX, int frontY, int backX, int backY)
        {
            await WaitAsync(bitmap =>
                bitmap.GetPixel(frontX, frontY) == frontColor && bitmap.GetPixel(backX, backY) == backColor);
        }

        private async ValueTask WaitAsync(Func<SKBitmap, bool> isDrawn)
        {
            using var bitmap = new SKBitmap(Width, Height);
            using var canvas = new SKCanvas(bitmap);
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);
            bool isDrawnNow;

            do
            {
                await this.rasterMapRenderer.DrawAsync(canvas, TestContext.Current.CancellationToken);
                isDrawnNow = isDrawn(bitmap);
                await Task.Delay(millisecondsDelay: 5, TestContext.Current.CancellationToken);
            }
            while (isDrawnNow is false && DateTimeOffset.UtcNow < endDate);

            isDrawnNow.Should().BeTrue();
        }
    }
}
