// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Renderers.Exceptions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Rendering.Raster.Tests.Acceptance
{
    public sealed partial class RasterMapRendererTests : IAsyncLifetime
    {
        private const string FirstSourceId = "first";
        private const string SecondSourceId = "second";
        private const string FeatureSourceId = "features";
        private const int Width = 400;
        private const int Height = 300;
        private static readonly SKColor firstColor = SKColors.Green;
        private static readonly SKColor secondColor = SKColors.Blue;
        private static readonly ScreenPoint center = new ScreenPoint(X: Width / 2, Y: Height / 2);
        private readonly WireMockServer wireMockServer;
        private readonly TerraMapClient firstTerraMapClient;
        private readonly TerraMapClient secondTerraMapClient;
        private readonly RasterMapRenderer rasterMapRenderer;

        public RasterMapRendererTests()
        {
            this.wireMockServer = WireMockServer.Start();
            this.firstTerraMapClient = CreateTerraMapClient(FirstSourceId);
            this.secondTerraMapClient = CreateTerraMapClient(SecondSourceId);
            var rasterMapRendererConfiguration = new RasterMapRendererConfiguration();
            rasterMapRendererConfiguration.TerraMapClients[FirstSourceId] = this.firstTerraMapClient;
            rasterMapRendererConfiguration.TerraMapClients[SecondSourceId] = this.secondTerraMapClient;
            this.rasterMapRenderer = new RasterMapRenderer(rasterMapRendererConfiguration);
        }

        public async ValueTask InitializeAsync()
        {
            SetupTiles(FirstSourceId, CreateTileResponse(firstColor));
            SetupTiles(SecondSourceId, CreateTileResponse(secondColor));

            await this.rasterMapRenderer.InitializeAsync(
                new MapState
                {
                    Camera = CreateMapCamera(longitude: 0),
                    Viewport = new MapViewport { Width = Width, Height = Height, PixelRatio = 1 }
                },
                TestContext.Current.CancellationToken);
        }

        [Fact]
        public async Task ShouldDrawTilesOfServerAsync()
        {
            // when
            await AddRasterLayerAsync(FirstSourceId);

            // then
            await WaitForColorsAsync(firstColor, center, new ScreenPoint(X: 0, Y: 0), new ScreenPoint(X: 399, Y: 299));

            List<string> attributions =
                await this.rasterMapRenderer.RetrieveAttributionsAsync(TestContext.Current.CancellationToken);

            attributions.Should().Equal("© OpenStreetMap contributors");
        }

        [Fact]
        public async Task ShouldSwitchRasterSourceAsync()
        {
            // given
            await AddRasterLayerAsync(FirstSourceId);
            await WaitForColorsAsync(firstColor, center);

            // when
            await this.rasterMapRenderer.RemoveLayerByIdAsync(FirstSourceId, TestContext.Current.CancellationToken);
            await this.rasterMapRenderer.RemoveSourceByIdAsync(FirstSourceId, TestContext.Current.CancellationToken);
            await AddRasterLayerAsync(SecondSourceId);

            // then
            await WaitForColorsAsync(secondColor, center);
        }

        [Fact]
        public async Task ShouldRequestEveryTileOnlyOnceWhenCameraReturnsAsync()
        {
            // given
            await AddRasterLayerAsync(FirstSourceId);
            await WaitForColorsAsync(firstColor, center);

            // when
            await SetCameraAsync(longitude: 120);
            await WaitForColorsAsync(firstColor, center);
            await SetCameraAsync(longitude: 0);
            await WaitForColorsAsync(firstColor, center);

            // then
            string[] requestedPaths = this.wireMockServer.LogEntries
                .Select(logEntry => logEntry.RequestMessage.Path)
                    .ToArray();

            requestedPaths.Should().OnlyHaveUniqueItems();
        }

        [Fact]
        public async Task ShouldDrawAndTapFeaturesOverTilesAsync()
        {
            // given
            var tappedFeatureIds = new List<string>();
            this.rasterMapRenderer.FeatureTapped += (_, arguments) => tappedFeatureIds.Add(arguments.FeatureId);
            await AddRasterLayerAsync(FirstSourceId);

            // when
            await AddFeaturesAsync();

            // then
            await WaitForColorsAsync(SKColors.White, center);
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 220, Y: 150));
            await WaitForColorsAsync(firstColor, new ScreenPoint(X: 5, Y: 5));
            await this.rasterMapRenderer.TapAsync(center, TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.TapAsync(
                new ScreenPoint(X: 220, Y: 150),
                TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.TapAsync(
                new ScreenPoint(X: 5, Y: 5),
                TestContext.Current.CancellationToken);

            tappedFeatureIds.Should().Equal("marker", "zone");
        }

        [Fact]
        public async Task ShouldDrawAndTapTurnedMapAsync()
        {
            // given
            var turnedCornerPoint = new ScreenPoint(X: 270, Y: 150);
            var northUpCornerPoint = new ScreenPoint(X: 250, Y: 200);
            var tappedFeatureIds = new List<string>();
            this.rasterMapRenderer.FeatureTapped += (_, arguments) => tappedFeatureIds.Add(arguments.FeatureId);
            await AddRasterLayerAsync(FirstSourceId);
            await AddFeaturesAsync();
            await WaitForColorsAsync(SKColors.Red, northUpCornerPoint);
            MapCamera turnedMapCamera = CreateMapCamera(longitude: 0);
            turnedMapCamera.Bearing = 45;

            // when
            await this.rasterMapRenderer.SetCameraAsync(
                turnedMapCamera,
                cancellationToken: TestContext.Current.CancellationToken);

            // then
            this.rasterMapRenderer.Capabilities.IsBearingSupported.Should().BeTrue();
            await WaitForColorsAsync(SKColors.Red, turnedCornerPoint);

            await WaitForColorsAsync(
                firstColor,
                northUpCornerPoint,
                new ScreenPoint(X: 0, Y: 0),
                new ScreenPoint(X: 399, Y: 0),
                new ScreenPoint(X: 0, Y: 299),
                new ScreenPoint(X: 399, Y: 299));

            await this.rasterMapRenderer.TapAsync(turnedCornerPoint, TestContext.Current.CancellationToken);
            await this.rasterMapRenderer.TapAsync(northUpCornerPoint, TestContext.Current.CancellationToken);
            tappedFeatureIds.Should().Equal("zone");
        }

        [Fact]
        public async Task ShouldKeepCoordinateUnderPointWhenMapIsRotatedAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: 300, Y: 60);
            MapCamera actualMapCamera = null;
            this.rasterMapRenderer.CameraChanged += (_, arguments) => actualMapCamera = arguments.Camera;

            Coordinate expectedCoordinate = await this.rasterMapRenderer.RetrieveCoordinateAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            // when
            await this.rasterMapRenderer.RotateAsync(
                inputPoint,
                bearingDelta: 30,
                TestContext.Current.CancellationToken);

            // then
            Coordinate actualCoordinate = await this.rasterMapRenderer.RetrieveCoordinateAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            actualMapCamera.Bearing.Should().BeApproximately(30, 0.001);
            actualMapCamera.Center.Longitude.Should().NotBeApproximately(0, 0.1);
            actualCoordinate.Latitude.Should().BeApproximately(expectedCoordinate.Latitude, 0.001);
            actualCoordinate.Longitude.Should().BeApproximately(expectedCoordinate.Longitude, 0.001);
        }

        [Fact]
        public async Task ShouldRetrieveScreenPointThatShowsCoordinateAsync()
        {
            // given
            var expectedPoint = new ScreenPoint(X: 300, Y: 60);

            await this.rasterMapRenderer.RotateAsync(
                center,
                bearingDelta: 30,
                TestContext.Current.CancellationToken);

            var mapAnchor = new MapAnchor();

            mapAnchor.Coordinate = await this.rasterMapRenderer.RetrieveCoordinateAsync(
                expectedPoint,
                TestContext.Current.CancellationToken);

            // when
            ScreenPoint? actualPoint = await this.rasterMapRenderer.RetrieveScreenPointAsync(
                mapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualPoint.Value.X.Should().BeApproximately(expectedPoint.X, 0.01);
            actualPoint.Value.Y.Should().BeApproximately(expectedPoint.Y, 0.01);
        }

        [Fact]
        public async Task ShouldRetrieveScreenPointInNearestWorldAsync()
        {
            // given
            await SetCameraAsync(longitude: 179.9);
            var westernAnchor = new MapAnchor();
            var easternAnchor = new MapAnchor();
            westernAnchor.Coordinate = CreateCoordinate(latitude: 0, longitude: 179.8);
            easternAnchor.Coordinate = CreateCoordinate(latitude: 0, longitude: -180);

            // when
            ScreenPoint? westernPoint = await this.rasterMapRenderer.RetrieveScreenPointAsync(
                westernAnchor,
                TestContext.Current.CancellationToken);

            ScreenPoint? easternPoint = await this.rasterMapRenderer.RetrieveScreenPointAsync(
                easternAnchor,
                TestContext.Current.CancellationToken);

            // then
            westernPoint.Value.X.Should().BeLessThan(center.X);
            easternPoint.Value.X.Should().BeApproximately(2 * center.X - westernPoint.Value.X, 0.01);
        }

        [Fact]
        public async Task ShouldDrawFeaturesWhenServerFailsAsync()
        {
            // given
            SetupTiles(FirstSourceId, Response.Create().WithStatusCode(HttpStatusCode.InternalServerError));
            await AddRasterLayerAsync(FirstSourceId);

            // when
            await AddFeaturesAsync();

            // then
            await WaitForColorsAsync(SKColors.White, center);
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfCameraIsTiltedAsync()
        {
            // given
            MapCamera tiltedMapCamera = CreateMapCamera(longitude: 0);
            tiltedMapCamera.Pitch = 45;

            // when
            ValueTask setCameraTask = this.rasterMapRenderer.SetCameraAsync(
                tiltedMapCamera,
                cancellationToken: TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<RasterMapRendererValidationException>(setCameraTask.AsTask);
        }

        public async ValueTask DisposeAsync()
        {
            await this.rasterMapRenderer.DisposeAsync();
            await this.firstTerraMapClient.DisposeAsync();
            await this.secondTerraMapClient.DisposeAsync();
            this.wireMockServer.Dispose();
        }

        private TerraMapClient CreateTerraMapClient(string mapSourceId)
        {
            var openStreetMapConfiguration = new OpenStreetMapConfiguration
            {
                Name = mapSourceId,
                UserAgent = "TerraMapTests/1.0",
                TileUrlTemplate = this.wireMockServer.Url + "/" + mapSourceId + "/{z}/{x}/{y}.png"
            };

            var terraMapConfiguration = new TerraMapConfiguration();
            terraMapConfiguration.TileProvider = new OpenStreetMapTileProvider(openStreetMapConfiguration);

            return new TerraMapClient(terraMapConfiguration);
        }

        private void SetupTiles(string mapSourceId, IResponseBuilder responseBuilder)
        {
            this.wireMockServer.Given(Request.Create().WithPath($"/{mapSourceId}/*").UsingGet())
                .RespondWith(responseBuilder);
        }

        private static IResponseBuilder CreateTileResponse(SKColor color)
        {
            using var bitmap = new SKBitmap(width: 256, height: 256);
            bitmap.Erase(color);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return Response.Create()
                .WithHeader("Content-Type", "image/png")
                .WithHeader("Cache-Control", "max-age=3600")
                .WithBody(content.ToArray());
        }

        private static MapCamera CreateMapCamera(double longitude)
        {
            return new MapCamera
            {
                Center = CreateCoordinate(latitude: 0, longitude),
                Zoom = 4
            };
        }

        private static Coordinate CreateCoordinate(double latitude, double longitude) =>
            new Coordinate { Latitude = latitude, Longitude = longitude };

        private static MapLayer CreateMapLayer(
            string id,
            string mapSourceId,
            MapLayerType mapLayerType,
            int order,
            params (string Name, object Value)[] styles)
        {
            return new MapLayer
            {
                Id = id,
                SourceId = mapSourceId,
                Type = mapLayerType,
                Order = order,
                IsVisible = true,
                MaximumZoom = 22,
                IsHitTestable = true,
                StyleProperties = styles.ToDictionary(style => style.Name, style => style.Value)
            };
        }

        private async ValueTask SetCameraAsync(double longitude)
        {
            await this.rasterMapRenderer.SetCameraAsync(
                CreateMapCamera(longitude),
                cancellationToken: TestContext.Current.CancellationToken);
        }

        private async ValueTask AddRasterLayerAsync(string mapSourceId)
        {
            await this.rasterMapRenderer.AddOrUpdateSourceAsync(
                new MapSource { Id = mapSourceId, Type = MapSourceType.RasterTiles },
                TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(mapSourceId, mapSourceId, MapLayerType.Raster, order: 0),
                TestContext.Current.CancellationToken);
        }

        private async ValueTask AddFeaturesAsync()
        {
            var zone = new Polygon
            {
                OuterRing =
                [
                    CreateCoordinate(latitude: -5, longitude: -5),
                    CreateCoordinate(latitude: -5, longitude: 5),
                    CreateCoordinate(latitude: 5, longitude: 5),
                    CreateCoordinate(latitude: 5, longitude: -5)
                ]
            };

            var mapSource = new MapSource
            {
                Id = FeatureSourceId,
                Type = MapSourceType.Features,
                Features =
                [
                    new MapFeature { Id = "zone", Geometry = zone },
                    new MapFeature { Id = "marker", Geometry = CreateCoordinate(latitude: 0, longitude: 0) }
                ]
            };

            await this.rasterMapRenderer.AddOrUpdateSourceAsync(mapSource, TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "zones",
                    FeatureSourceId,
                    MapLayerType.Fill,
                    order: 1,
                    (MapStyleProperties.FillColor, "#FF0000")),
                TestContext.Current.CancellationToken);

            await this.rasterMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "markers",
                    FeatureSourceId,
                    MapLayerType.Circle,
                    order: 2,
                    (MapStyleProperties.CircleColor, "#FFFFFF"),
                    (MapStyleProperties.CircleRadius, 8)),
                TestContext.Current.CancellationToken);
        }

        private async ValueTask WaitForColorsAsync(SKColor expectedColor, params ScreenPoint[] screenPoints)
        {
            using var bitmap = new SKBitmap(Width, Height);
            using var canvas = new SKCanvas(bitmap);
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);
            SKColor[] expectedColors = screenPoints.Select(_ => expectedColor).ToArray();
            SKColor[] actualColors;

            do
            {
                await this.rasterMapRenderer.DrawAsync(canvas, TestContext.Current.CancellationToken);

                actualColors = screenPoints.Select(screenPoint =>
                    bitmap.GetPixel((int)screenPoint.X, (int)screenPoint.Y))
                        .ToArray();

                await Task.Delay(millisecondsDelay: 20, TestContext.Current.CancellationToken);
            }
            while (actualColors.SequenceEqual(expectedColors) is false && DateTimeOffset.UtcNow < endDate);

            actualColors.Should().Equal(expectedColors);
        }
    }
}
