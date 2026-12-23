// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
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
using TerraMap.Rendering.MapLibre.Models.Renderers;
using TerraMap.Rendering.MapLibre.Models.Renderers.Exceptions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Rendering.MapLibre.Tests.Acceptance
{
    public sealed partial class MapLibreMapRendererTests : IAsyncLifetime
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
        private readonly MapLibreMapRenderer mapLibreMapRenderer;

        public MapLibreMapRendererTests()
        {
            this.wireMockServer = WireMockServer.Start();
            this.firstTerraMapClient = CreateTerraMapClient(FirstSourceId);
            this.secondTerraMapClient = CreateTerraMapClient(SecondSourceId);
            var mapLibreMapRendererConfiguration = new MapLibreMapRendererConfiguration();
            mapLibreMapRendererConfiguration.TerraMapClients[FirstSourceId] = this.firstTerraMapClient;
            mapLibreMapRendererConfiguration.TerraMapClients[SecondSourceId] = this.secondTerraMapClient;
            this.mapLibreMapRenderer = new MapLibreMapRenderer(mapLibreMapRendererConfiguration);
        }

        public async ValueTask InitializeAsync()
        {
            SetupTiles(FirstSourceId, CreateTileResponse(firstColor));
            SetupTiles(SecondSourceId, CreateTileResponse(secondColor));

            await this.mapLibreMapRenderer.InitializeAsync(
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
                await this.mapLibreMapRenderer.RetrieveAttributionsAsync(TestContext.Current.CancellationToken);

            attributions.Should().Equal("© OpenStreetMap contributors");
        }

        [Fact]
        public async Task ShouldSwitchRasterSourceAsync()
        {
            // given
            await AddRasterLayerAsync(FirstSourceId);
            await WaitForColorsAsync(firstColor, center);

            // when
            await this.mapLibreMapRenderer.RemoveLayerByIdAsync(FirstSourceId, TestContext.Current.CancellationToken);
            await this.mapLibreMapRenderer.RemoveSourceByIdAsync(FirstSourceId, TestContext.Current.CancellationToken);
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
            this.mapLibreMapRenderer.FeatureTapped += (_, arguments) => tappedFeatureIds.Add(arguments.FeatureId);
            await AddRasterLayerAsync(FirstSourceId);

            // when
            await AddFeaturesAsync();

            // then
            await WaitForColorsAsync(SKColors.White, center);
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 220, Y: 150));
            await WaitForColorsAsync(firstColor, new ScreenPoint(X: 5, Y: 5));
            await this.mapLibreMapRenderer.TapAsync(center, TestContext.Current.CancellationToken);

            await this.mapLibreMapRenderer.TapAsync(
                new ScreenPoint(X: 220, Y: 150),
                TestContext.Current.CancellationToken);

            await this.mapLibreMapRenderer.TapAsync(
                new ScreenPoint(X: 5, Y: 5),
                TestContext.Current.CancellationToken);

            tappedFeatureIds.Should().Equal("marker", "zone");
        }

        [Fact]
        public async Task ShouldKeepCoordinateUnderPointWhenMapIsRotatedAsync()
        {
            // given
            var inputPoint = new ScreenPoint(X: 300, Y: 60);
            MapCamera actualMapCamera = null;
            this.mapLibreMapRenderer.CameraChanged += (_, arguments) => actualMapCamera = arguments.Camera;

            Coordinate expectedCoordinate = await this.mapLibreMapRenderer.RetrieveCoordinateAsync(
                inputPoint,
                TestContext.Current.CancellationToken);

            // when
            await this.mapLibreMapRenderer.RotateAsync(
                inputPoint,
                bearingDelta: 30,
                TestContext.Current.CancellationToken);

            // then
            Coordinate actualCoordinate = await this.mapLibreMapRenderer.RetrieveCoordinateAsync(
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

            await this.mapLibreMapRenderer.RotateAsync(
                center,
                bearingDelta: 30,
                TestContext.Current.CancellationToken);

            var mapAnchor = new MapAnchor();

            mapAnchor.Coordinate = await this.mapLibreMapRenderer.RetrieveCoordinateAsync(
                expectedPoint,
                TestContext.Current.CancellationToken);

            // when
            ScreenPoint? actualPoint = await this.mapLibreMapRenderer.RetrieveScreenPointAsync(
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
            ScreenPoint? westernPoint = await this.mapLibreMapRenderer.RetrieveScreenPointAsync(
                westernAnchor,
                TestContext.Current.CancellationToken);

            ScreenPoint? easternPoint = await this.mapLibreMapRenderer.RetrieveScreenPointAsync(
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
        public async Task ShouldTurnMapAsync()
        {
            // given
            await AddFeaturesAsync();
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 250, Y: 150));
            MapCamera turnedMapCamera = CreateMapCamera(longitude: 0);
            turnedMapCamera.Bearing = 45;

            // when
            await this.mapLibreMapRenderer.SetCameraAsync(
                turnedMapCamera,
                cancellationToken: TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 270, Y: 150));
        }

        [Fact]
        public async Task ShouldReportCameraWhileItMovesAsync()
        {
            // given
            var longitudes = new ConcurrentQueue<double>();

            // MapLibre can report -0.00000000000002 instead of 0 for the first frame.
            this.mapLibreMapRenderer.CameraChanged += (_, arguments) =>
                longitudes.Enqueue(Math.Round(arguments.Camera.Center.Longitude, digits: 9));

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Ease,
                Duration = TimeSpan.FromMilliseconds(500)
            };

            // when
            await this.mapLibreMapRenderer.SetCameraAsync(
                CreateMapCamera(longitude: 30),
                cameraTransition,
                TestContext.Current.CancellationToken);

            // then
            await WaitUntilAsync(() => longitudes.Any(longitude => Math.Abs(longitude - 30) < 0.001));
            longitudes.Should().Contain(longitude => longitude > 1 && longitude < 29);
            longitudes.Should().BeInAscendingOrder();
        }

        [Fact]
        public async Task ShouldMoveCameraAtEvenSpeedAsync()
        {
            // given
            var positions = new ConcurrentQueue<(TimeSpan Time, double Longitude)>();
            var stopwatch = Stopwatch.StartNew();

            this.mapLibreMapRenderer.CameraChanged += (_, arguments) =>
                positions.Enqueue((stopwatch.Elapsed, arguments.Camera.Center.Longitude));

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Linear,
                Duration = TimeSpan.FromSeconds(1)
            };

            // when
            await this.mapLibreMapRenderer.SetCameraAsync(
                CreateMapCamera(longitude: 30),
                cameraTransition,
                TestContext.Current.CancellationToken);

            // then
            await WaitUntilAsync(() => positions.Any(position => Math.Abs(position.Longitude - 30) < 0.001));
            TimeSpan startTime = positions.First(position => position.Longitude > 0.001).Time;
            TimeSpan middleTime = positions.First(position => position.Longitude >= 15).Time;
            TimeSpan endTime = positions.First(position => Math.Abs(position.Longitude - 30) < 0.001).Time;
            double middleFraction = (middleTime - startTime) / (endTime - startTime);
            middleFraction.Should().BeInRange(0.35, 0.65);
        }

        [Fact]
        public async Task ShouldDrawImageAsync()
        {
            // given
            await AddFeaturesAsync();

            await this.mapLibreMapRenderer.AddOrUpdateImageAsync(
                new MapImage { Id = "pin", Content = CreateImage(secondColor, size: 32), PixelRatio = 1 },
                TestContext.Current.CancellationToken);

            // when
            await this.mapLibreMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "pins",
                    FeatureSourceId,
                    MapLayerType.Symbol,
                    order: 3,
                    (MapStyleProperties.IconImage, "pin")),
                TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(secondColor, center);
        }

        [Fact]
        public async Task ShouldDrawAndTapVectorTilesAsync()
        {
            // given
            var tappedFeatureIds = new List<string>();
            this.mapLibreMapRenderer.FeatureTapped += (_, arguments) => tappedFeatureIds.Add(arguments.FeatureId);

            SetupTiles(
                FirstSourceId,
                Response.Create()
                    .WithHeader("Content-Type", "application/vnd.mapbox-vector-tile")
                    .WithBody(CreateVectorTile()));

            await this.mapLibreMapRenderer.AddOrUpdateSourceAsync(
                new MapSource { Id = FirstSourceId, Type = MapSourceType.VectorTiles },
                TestContext.Current.CancellationToken);

            MapLayer mapLayer = CreateMapLayer(
                id: "land",
                FirstSourceId,
                MapLayerType.Fill,
                order: 0,
                (MapStyleProperties.FillColor, "#0000FF"));

            mapLayer.SourceLayer = "land";

            // when
            await this.mapLibreMapRenderer.AddOrUpdateLayerAsync(mapLayer, TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(secondColor, center, new ScreenPoint(X: 20, Y: 20));
            await this.mapLibreMapRenderer.TapAsync(center, TestContext.Current.CancellationToken);
            tappedFeatureIds.Should().Equal("7");
        }

        [Fact]
        public async Task ShouldKeepLayerIfItsNewStyleIsRejectedAsync()
        {
            // given
            await AddFeaturesAsync();
            await WaitForColorsAsync(SKColors.White, center);

            MapLayer invalidMapLayer = CreateMapLayer(
                id: "markers",
                FeatureSourceId,
                MapLayerType.Circle,
                order: 2,
                (MapStyleProperties.CircleRadius, "large"));

            // when
            ValueTask addOrUpdateLayerTask = this.mapLibreMapRenderer.AddOrUpdateLayerAsync(
                invalidMapLayer,
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<MapLibreMapRendererValidationException>(addOrUpdateLayerTask.AsTask);
            await WaitForColorsAsync(SKColors.White, center);
        }

        public async ValueTask DisposeAsync()
        {
            await this.mapLibreMapRenderer.DisposeAsync();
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
            return Response.Create()
                .WithHeader("Content-Type", "image/png")
                .WithHeader("Cache-Control", "max-age=3600")
                .WithBody(CreateImage(color, size: 256));
        }

        private static byte[] CreateImage(SKColor color, int size)
        {
            using var bitmap = new SKBitmap(width: size, height: size);
            bitmap.Erase(color);
            using SKData content = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return content.ToArray();
        }

        /// <summary>
        /// Creates a tile with the layer "land". Its only feature has id 7 and covers the tile.
        /// </summary>
        private static byte[] CreateVectorTile()
        {
            byte[] geometry = [9, 0, 0, 26, 128, 64, 0, 0, 128, 64, 255, 63, 0, 15];
            byte[] feature = [8, 7, 24, 3, 34, (byte)geometry.Length, .. geometry];
            byte[] name = Encoding.UTF8.GetBytes("land");

            byte[] layer =
            [
                120, 2,
                10, (byte)name.Length, .. name,
                18, (byte)feature.Length, .. feature,
                40, 128, 32
            ];

            return [26, (byte)layer.Length, .. layer];
        }

        private static async ValueTask WaitUntilAsync(Func<bool> condition)
        {
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);

            while (condition() is false && DateTimeOffset.UtcNow < endDate)
            {
                await Task.Delay(millisecondsDelay: 20, TestContext.Current.CancellationToken);
            }

            condition().Should().BeTrue();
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
            await this.mapLibreMapRenderer.SetCameraAsync(
                CreateMapCamera(longitude),
                cancellationToken: TestContext.Current.CancellationToken);
        }

        private async ValueTask AddRasterLayerAsync(string mapSourceId)
        {
            await this.mapLibreMapRenderer.AddOrUpdateSourceAsync(
                new MapSource { Id = mapSourceId, Type = MapSourceType.RasterTiles },
                TestContext.Current.CancellationToken);

            await this.mapLibreMapRenderer.AddOrUpdateLayerAsync(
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

            await this.mapLibreMapRenderer.AddOrUpdateSourceAsync(mapSource, TestContext.Current.CancellationToken);

            await this.mapLibreMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "zones",
                    FeatureSourceId,
                    MapLayerType.Fill,
                    order: 1,
                    (MapStyleProperties.FillColor, "#FF0000")),
                TestContext.Current.CancellationToken);

            await this.mapLibreMapRenderer.AddOrUpdateLayerAsync(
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
                await this.mapLibreMapRenderer.DrawAsync(canvas, TestContext.Current.CancellationToken);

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
