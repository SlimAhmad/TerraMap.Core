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
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Clients.Markers.Exceptions;
using TerraMap.Markers.Models.Configurations;
using TerraMap.Markers.Models.Routes;
using TerraMap.Rendering.Skia;

namespace TerraMap.Markers.Tests.Acceptance
{
    /// <summary>
    /// Moves markers on a map that a renderer of the desktop draws. The front of the marker is red and its
    /// back is blue. At this zoom, 10 degrees of longitude are about 114 pixels.
    /// </summary>
    public abstract class MarkerClientTests : IAsyncLifetime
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
        private readonly ICanvasMapRenderer mapRenderer;
        private readonly MarkerClient markerClient;

        protected MarkerClientTests(ICanvasMapRenderer mapRenderer)
        {
            this.mapRenderer = mapRenderer;
            var markerConfiguration = new MarkerConfiguration();
            markerConfiguration.MovementDuration = TimeSpan.FromSeconds(1);
            this.markerClient = new MarkerClient(this.mapRenderer, markerConfiguration);
        }

        public async ValueTask InitializeAsync()
        {
            await this.mapRenderer.InitializeAsync(
                new MapState
                {
                    Camera = new MapCamera { Center = CreateCoordinate(longitude: 0), Zoom = 4 },
                    Viewport = new MapViewport { Width = Width, Height = Height, PixelRatio = 1 }
                },
                TestContext.Current.CancellationToken);

            await this.mapRenderer.AddOrUpdateImageAsync(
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

            this.mapRenderer.FeatureTapped += (_, arguments) =>
                tappedFeatures.Add((arguments.LayerId, arguments.FeatureId));

            var center = new ScreenPoint(X: CenterX, Y: CenterY);
            await ShowMarkerAsync(longitude: 0);
            await WaitForMarkerAsync(frontX: CenterX, frontY: CenterY - 5, backX: CenterX, backY: CenterY + 5);

            // when
            await this.mapRenderer.TapAsync(center, TestContext.Current.CancellationToken);
            await this.markerClient.RemoveMarkerByIdAsync(MarkerId, TestContext.Current.CancellationToken);
            await WaitForNoMarkerAsync(x: CenterX, y: CenterY);
            await this.mapRenderer.TapAsync(center, TestContext.Current.CancellationToken);

            // then
            tappedFeatures.Should().Equal(("markers", MarkerId));
        }

        [Fact]
        public async Task ShouldFollowMarkerUntilUserMovesMapAsync()
        {
            // given
            MapCamera actualMapCamera = null;
            var longitudes = new List<double>();
            var stoppedSource = new TaskCompletionSource();
            var markerCamera = new MarkerCamera { MarkerId = MarkerId, Zoom = 5, IsHeadingUp = true };
            this.markerClient.FollowingStopped += (_, _) => stoppedSource.TrySetResult();

            this.mapRenderer.CameraChanged += (_, arguments) =>
            {
                actualMapCamera = arguments.Camera;
                longitudes.Add(arguments.Camera.Center.Longitude);
            };

            // when
            await this.markerClient.FollowMarkerAsync(markerCamera, TestContext.Current.CancellationToken);
            await ShowMarkerAsync(longitude: 0);
            await ShowMarkerAsync(longitude: 10);

            // then
            await WaitForMarkerAsync(frontX: CenterX, frontY: CenterY - 5, backX: CenterX, backY: CenterY + 5);
            await WaitUntilAsync(() => actualMapCamera.Center.Longitude > 9.999);
            actualMapCamera.Zoom.Should().Be(5);
            actualMapCamera.Bearing.Should().BeApproximately(expectedValue: 90, precision: 0.001);
            longitudes.Should().Contain(longitude => longitude > 2 && longitude < 8);

            await this.mapRenderer.PanAsync(deltaX: 50, deltaY: 0, TestContext.Current.CancellationToken);
            await stoppedSource.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
            Coordinate expectedCenter = actualMapCamera.Center;
            await ShowMarkerAsync(longitude: 20);
            await Task.Delay(millisecondsDelay: 300, TestContext.Current.CancellationToken);
            actualMapCamera.Center.Should().BeEquivalentTo(expectedCenter);
        }

        [Fact]
        public async Task ShouldDrawTravelledPartOfRouteAsync()
        {
            // given
            var markerRoute = new MarkerRoute
            {
                MarkerId = MarkerId,
                Coordinates = [CreateCoordinate(longitude: -15), CreateCoordinate(longitude: 15)],
                RemainingColor = "#00FF00",
                TravelledColor = "#FFFF00",
                Width = 10
            };

            var remainingColor = new SKColor(red: 0, green: 255, blue: 0);
            var travelledColor = new SKColor(red: 255, green: 255, blue: 0);
            await ShowMarkerAsync(longitude: -10);

            // when
            await this.markerClient.AddOrModifyRouteAsync(markerRoute, TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(leftColor: remainingColor, rightColor: remainingColor);
            await ShowMarkerAsync(longitude: 0);
            await WaitForColorsAsync(leftColor: travelledColor, rightColor: remainingColor);
            await ShowMarkerAsync(longitude: 14);
            await WaitForColorsAsync(leftColor: travelledColor, rightColor: travelledColor);
            await this.markerClient.RemoveRouteByMarkerIdAsync(MarkerId, TestContext.Current.CancellationToken);
            await WaitForNoMarkerAsync(x: CenterX - 57, y: CenterY);
            await WaitForNoMarkerAsync(x: CenterX + 57, y: CenterY);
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
            await this.mapRenderer.DisposeAsync();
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

        /// <summary>
        /// Waits for the colors 5 degrees to the left and to the right of the center.
        /// </summary>
        private async ValueTask WaitForColorsAsync(SKColor leftColor, SKColor rightColor)
        {
            await WaitAsync(bitmap =>
                bitmap.GetPixel(CenterX - 57, CenterY) == leftColor
                    && bitmap.GetPixel(CenterX + 57, CenterY) == rightColor);
        }

        private async ValueTask WaitForColorAsync(int x, int y)
        {
            await WaitAsync(bitmap =>
                bitmap.GetPixel(x, y) == frontColor || bitmap.GetPixel(x, y) == backColor);
        }

        // MapLibre reports taps on a removed marker until it has drawn the map without it.
        private async ValueTask WaitForNoMarkerAsync(int x, int y)
        {
            await WaitAsync(bitmap =>
                bitmap.GetPixel(x, y) == bitmap.GetPixel(x: 0, y: 0));
        }

        private async ValueTask WaitForMarkerAsync(int frontX, int frontY, int backX, int backY)
        {
            await WaitAsync(bitmap =>
                bitmap.GetPixel(frontX, frontY) == frontColor && bitmap.GetPixel(backX, backY) == backColor);
        }

        private static async ValueTask WaitUntilAsync(Func<bool> condition)
        {
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);

            while (condition() is false && DateTimeOffset.UtcNow < endDate)
            {
                await Task.Delay(millisecondsDelay: 5, TestContext.Current.CancellationToken);
            }

            condition().Should().BeTrue();
        }

        private async ValueTask WaitAsync(Func<SKBitmap, bool> isDrawn)
        {
            using var bitmap = new SKBitmap(Width, Height);
            using var canvas = new SKCanvas(bitmap);
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);
            bool isDrawnNow;

            do
            {
                canvas.Clear();
                await this.mapRenderer.DrawAsync(canvas, TestContext.Current.CancellationToken);
                isDrawnNow = isDrawn(bitmap);
                await Task.Delay(millisecondsDelay: 5, TestContext.Current.CancellationToken);
            }
            while (isDrawnNow is false && DateTimeOffset.UtcNow < endDate);

            isDrawnNow.Should().BeTrue();
        }
    }
}
