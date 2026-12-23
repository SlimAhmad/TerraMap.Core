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
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Microsoft.Playwright;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers.Exceptions;
using TerraMap.Blazor.Tests.Acceptance.Brokers.Browsers;
using TerraMap.Blazor.Tests.Acceptance.Models.MapTestSessions;
using TerraMap.Blazor.Tests.Acceptance.Views.Pages;
using TerraMap.Core.Clients.TerraMaps;
using TerraMap.Core.Models.Configurations;
using TerraMap.Providers.OpenStreetMap;
using TerraMap.Providers.OpenStreetMap.Models.Configurations;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TerraMap.Blazor.Tests.Acceptance
{
    public abstract partial class WebMapRendererTests : IClassFixture<BrowserBroker>, IAsyncLifetime
    {
        private const string FirstSourceId = "first";
        private const string SecondSourceId = "second";
        private const string FeatureSourceId = "features";
        private const int Width = 400;
        private const int Height = 300;
        private static readonly SKColor firstColor = SKColors.Green;
        private static readonly SKColor secondColor = SKColors.Blue;
        protected static readonly ScreenPoint center = new ScreenPoint(X: Width / 2, Y: Height / 2);
        private readonly WireMockServer wireMockServer;
        private readonly TerraMapClient firstTerraMapClient;
        private readonly TerraMapClient secondTerraMapClient;
        private readonly BrowserBroker browserBroker;
        protected readonly MapTestSession mapTestSession;
        private readonly WebApplication webApplication;
        private IWebMapRenderer webMapRenderer;
        protected IPage page;

        protected WebMapRendererTests(BrowserBroker browserBroker)
        {
            this.browserBroker = browserBroker;
            this.wireMockServer = WireMockServer.Start();
            this.firstTerraMapClient = CreateTerraMapClient(FirstSourceId);
            this.secondTerraMapClient = CreateTerraMapClient(SecondSourceId);

            var terraMapClients = new Dictionary<string, ITerraMapClient>
            {
                [FirstSourceId] = this.firstTerraMapClient,
                [SecondSourceId] = this.secondTerraMapClient
            };

            this.mapTestSession = new MapTestSession
            {
                CreateRenderer = jsRuntime => CreateRenderer(terraMapClients, jsRuntime),
                InitialCamera = CreateMapCamera(longitude: 0)
            };

            this.webApplication = CreateWebApplication(this.mapTestSession);
        }

        protected abstract string AttributionSelector { get; }

        public async ValueTask InitializeAsync()
        {
            SetupTiles(FirstSourceId, CreateTileResponse(firstColor));
            SetupTiles(SecondSourceId, CreateTileResponse(secondColor));
            await this.webApplication.StartAsync(TestContext.Current.CancellationToken);
            this.page = await this.browserBroker.OpenPageAsync(this.webApplication.Urls.First(), Width, Height);

            this.webMapRenderer = await this.mapTestSession.Start.Task.WaitAsync(
                TimeSpan.FromSeconds(30),
                TestContext.Current.CancellationToken);
        }

        [Fact]
        public async Task ShouldDrawTilesOfServerAsync()
        {
            RequireDrawing();

            // when
            await AddRasterLayerAsync(FirstSourceId);

            // then
            await WaitForColorsAsync(firstColor, center, new ScreenPoint(X: 0, Y: 0), new ScreenPoint(X: 399, Y: 0));
            await Assertions.Expect(this.page.Locator(AttributionSelector))
                .ToContainTextAsync("© OpenStreetMap contributors");
        }

        [Fact]
        public async Task ShouldSwitchRasterSourceAsync()
        {
            RequireDrawing();

            // given
            await AddRasterLayerAsync(FirstSourceId);
            await WaitForColorsAsync(firstColor, center);

            // when

            await this.webMapRenderer.RemoveLayerByIdAsync(
                FirstSourceId,
                TestContext.Current.CancellationToken);

            await this.webMapRenderer.RemoveSourceByIdAsync(
                FirstSourceId,
                TestContext.Current.CancellationToken);

            await AddRasterLayerAsync(SecondSourceId);

            // then
            await WaitForColorsAsync(secondColor, center);
        }

        [Fact]
        public async Task ShouldRequestEveryTileOnlyOnceWhenCameraReturnsAsync()
        {
            RequireDrawing();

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
            RequireDrawing();

            // given
            var tappedFeatureIds = new ConcurrentQueue<string>();

            this.webMapRenderer.FeatureTapped += (_, arguments) =>
                tappedFeatureIds.Enqueue(arguments.FeatureId);

            await AddRasterLayerAsync(FirstSourceId);

            // when
            await AddFeaturesAsync();

            // then
            await WaitForColorsAsync(SKColors.White, center);
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 220, Y: 150));
            await WaitForColorsAsync(firstColor, new ScreenPoint(X: 5, Y: 5));
            await TapAsync(new ScreenPoint(X: 5, Y: 5));
            await TapAsync(center);
            await WaitUntilAsync(() => tappedFeatureIds.Count == 1);
            await TapAsync(new ScreenPoint(X: 220, Y: 150));
            await WaitUntilAsync(() => tappedFeatureIds.Count == 2);
            tappedFeatureIds.Should().Equal("marker", "zone");
        }

        [Fact]
        public async Task ShouldDrawFeaturesWhenServerFailsAsync()
        {
            RequireDrawing();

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
            RequireDrawing();

            // given
            await AddFeaturesAsync();
            await WaitForColorsAsync(SKColors.Red, new ScreenPoint(X: 250, Y: 150));
            MapCamera turnedMapCamera = CreateMapCamera(longitude: 0);
            turnedMapCamera.Bearing = 45;

            // when
            await this.webMapRenderer.SetCameraAsync(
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

            this.webMapRenderer.CameraChanged += (_, arguments) =>
                longitudes.Enqueue(arguments.Camera.Center.Longitude);

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Ease,
                Duration = TimeSpan.FromMilliseconds(500)
            };

            // when
            await this.webMapRenderer.SetCameraAsync(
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

            this.webMapRenderer.CameraChanged += (_, arguments) =>
                positions.Enqueue((stopwatch.Elapsed, arguments.Camera.Center.Longitude));

            var cameraTransition = new CameraTransition
            {
                Type = CameraTransitionType.Linear,
                Duration = TimeSpan.FromSeconds(1)
            };

            // when
            await this.webMapRenderer.SetCameraAsync(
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
            RequireDrawing();

            // given
            await AddFeaturesAsync();

            await this.webMapRenderer.AddOrUpdateImageAsync(
                new MapImage { Id = "pin", Content = CreateImage(secondColor, size: 32), PixelRatio = 1 },
                TestContext.Current.CancellationToken);

            // when
            await this.webMapRenderer.AddOrUpdateLayerAsync(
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
        public async Task ShouldMoveOneFeatureSmoothlyAsync()
        {
            RequireDrawing();

            // given
            await AddFeaturesAsync();
            await WaitForColorsAsync(SKColors.White, center);
            var featureTransition = new FeatureTransition();
            featureTransition.Duration = TimeSpan.FromSeconds(4);

            // when
            await this.webMapRenderer.MoveFeaturesAsync(
                FeatureSourceId,
                [new MapFeature { Id = "marker", Geometry = CreateCoordinate(latitude: 0, longitude: 10) }],
                featureTransition,
                TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(SKColors.White, new ScreenPoint(X: 250, Y: 150));
            await WaitForColorsAsync(SKColors.White, new ScreenPoint(X: 314, Y: 150));
            await WaitForColorsAsync(SKColors.Red, center);
        }

        [Fact]
        public async Task ShouldTurnAndRemoveFeatureAsync()
        {
            RequireDrawing();

            // given
            var iconRotation = new FeaturePropertyValue();
            iconRotation.PropertyName = "rotation";
            var featureTransition = new FeatureTransition { RotationPropertyName = "rotation" };
            featureTransition.Duration = TimeSpan.FromMilliseconds(300);
            await AddFeaturesAsync();

            await this.webMapRenderer.AddOrUpdateImageAsync(
                new MapImage { Id = "car", Content = CreateCarImage(), PixelRatio = 1 },
                TestContext.Current.CancellationToken);

            await this.webMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "cars",
                    FeatureSourceId,
                    MapLayerType.Symbol,
                    order: 3,
                    (MapStyleProperties.IconImage, "car"),
                    (MapStyleProperties.IconRotation, iconRotation)),
                TestContext.Current.CancellationToken);

            var front = new ScreenPoint(X: 200, Y: 138);
            var side = new ScreenPoint(X: 212, Y: 150);

            // when
            await MoveCarAsync(rotation: 0);
            await WaitForColorsAsync(secondColor, front);
            await MoveCarAsync(rotation: 90);

            // then
            await WaitForColorsAsync(secondColor, side);

            await this.webMapRenderer.RemoveFeaturesByIdsAsync(
                FeatureSourceId,
                ["marker"],
                TestContext.Current.CancellationToken);

            await WaitForColorsAsync(SKColors.Red, center, front, side);

            async ValueTask MoveCarAsync(double rotation)
            {
                var car = new MapFeature
                {
                    Id = "marker",
                    Geometry = CreateCoordinate(latitude: 0, longitude: 0),
                    Properties = new Dictionary<string, object> { ["rotation"] = rotation }
                };

                await this.webMapRenderer.MoveFeaturesAsync(
                    FeatureSourceId,
                    [car],
                    featureTransition,
                    TestContext.Current.CancellationToken);
            }
        }

        [Fact]
        public async Task ShouldDrawAndTapVectorTilesAsync()
        {
            RequireDrawing();

            // given
            // Four tiles meet in the center, and Mapbox GL JS finds no feature on the edge of its tile.
            var screenPointInTile = new ScreenPoint(X: 20, Y: 20);
            var tappedFeatureIds = new ConcurrentQueue<string>();

            this.webMapRenderer.FeatureTapped += (_, arguments) =>
                tappedFeatureIds.Enqueue(arguments.FeatureId);

            SetupTiles(
                FirstSourceId,
                Response.Create()
                    .WithHeader("Content-Type", "application/vnd.mapbox-vector-tile")
                    .WithBody(CreateVectorTile()));

            await this.webMapRenderer.AddOrUpdateSourceAsync(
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
            await this.webMapRenderer.AddOrUpdateLayerAsync(mapLayer, TestContext.Current.CancellationToken);

            // then
            await WaitForColorsAsync(secondColor, center, screenPointInTile);
            await TapAsync(screenPointInTile);
            await WaitUntilAsync(() => tappedFeatureIds.Count == 1);
            tappedFeatureIds.Should().Equal("7");
        }

        [Fact]
        public async Task ShouldKeepLayerIfItsNewStyleIsRejectedAsync()
        {
            RequireDrawing();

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
            ValueTask addOrUpdateLayerTask = this.webMapRenderer.AddOrUpdateLayerAsync(
                invalidMapLayer,
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<WebMapRendererValidationException>(addOrUpdateLayerTask.AsTask);
            await WaitForColorsAsync(SKColors.White, center);
        }

        [Fact]
        public async Task ShouldReportCameraWhenUserDragsMapAsync()
        {
            // given
            var longitudes = new ConcurrentQueue<double>();

            this.webMapRenderer.CameraChanged += (_, arguments) =>
                longitudes.Enqueue(arguments.Camera.Center.Longitude);

            // when
            await this.page.Mouse.MoveAsync(200, 150);
            await this.page.Mouse.DownAsync();
            await this.page.Mouse.MoveAsync(100, 150, new MouseMoveOptions { Steps = 5 });
            await this.page.Mouse.UpAsync();

            // then
            await WaitUntilAsync(() => longitudes.Any(longitude => longitude > 5));
        }

        [Fact]
        public async Task ShouldTurnMapWhenUserDragsWithRightButtonAsync()
        {
            // given
            var bearings = new ConcurrentQueue<double>();

            this.webMapRenderer.CameraChanged += (_, arguments) =>
                bearings.Enqueue(arguments.Camera.Bearing);

            // when
            await this.page.Mouse.MoveAsync(200, 250);
            await this.page.Mouse.DownAsync(new MouseDownOptions { Button = MouseButton.Right });
            await this.page.Mouse.MoveAsync(260, 250, new MouseMoveOptions { Steps = 5 });
            await this.page.Mouse.UpAsync(new MouseUpOptions { Button = MouseButton.Right });

            // then
            await WaitUntilAsync(() => bearings.Any(bearing => Math.Abs(bearing) > 5));
        }

        [Fact]
        public async Task ShouldMoveMapWithKeyboardAsync()
        {
            // given
            var longitudes = new ConcurrentQueue<double>();
            ILocator map = this.page.GetByRole(AriaRole.Region, new PageGetByRoleOptions { Name = "Test map" });

            this.webMapRenderer.CameraChanged += (_, arguments) =>
                longitudes.Enqueue(arguments.Camera.Center.Longitude);

            // when
            await map.PressAsync("ArrowRight", new LocatorPressOptions { Timeout = 5000 });

            // then
            await WaitUntilAsync(() => longitudes.Any(longitude => longitude > 5));
        }

        [Fact]
        public async Task ShouldAskServerForTilesAsync()
        {
            // when
            await AddRasterLayerAsync(FirstSourceId);

            // then
            await WaitUntilAsync(() => this.wireMockServer.LogEntries.Any());
        }

        [Fact]
        public async Task ShouldRejectInvalidLayerAsync()
        {
            // given
            await AddFeaturesAsync();

            MapLayer invalidMapLayer = CreateMapLayer(
                id: "invalid",
                FeatureSourceId,
                MapLayerType.Circle,
                order: 3,
                (MapStyleProperties.CircleRadius, "large"));

            // when
            ValueTask addOrUpdateLayerTask = this.webMapRenderer.AddOrUpdateLayerAsync(
                invalidMapLayer,
                TestContext.Current.CancellationToken);

            // then
            await Assert.ThrowsAsync<WebMapRendererValidationException>(addOrUpdateLayerTask.AsTask);
        }

        [Fact]
        public async Task ShouldRemoveMapFromPageAsync()
        {
            // when
            await this.webMapRenderer.DisposeAsync();

            // then
            await Assertions.Expect(this.page.Locator("canvas")).ToHaveCountAsync(0);
        }

        public async ValueTask DisposeAsync()
        {
            await this.page.CloseAsync();
            await this.webApplication.DisposeAsync();
            await this.firstTerraMapClient.DisposeAsync();
            await this.secondTerraMapClient.DisposeAsync();
            this.wireMockServer.Dispose();
        }

        protected abstract IWebMapRenderer CreateRenderer(
            Dictionary<string, ITerraMapClient> terraMapClients,
            IJSRuntime jsRuntime);

        /// <summary>
        /// Skips the test if the library can't draw here.
        /// </summary>
        protected virtual void RequireDrawing()
        { }

        private static WebApplication CreateWebApplication(MapTestSession mapTestSession)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(MapTestApp).Assembly.GetName().Name,
                ContentRootPath = AppContext.BaseDirectory
            });

            builder.WebHost.UseUrls("http://127.0.0.1:0").UseStaticWebAssets();
            builder.Logging.ClearProviders();
            builder.Services.AddSingleton(mapTestSession);
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();
            WebApplication webApplication = builder.Build();
            webApplication.UseAntiforgery();
            webApplication.UseStaticFiles();
            webApplication.MapRazorComponents<MapTestApp>().AddInteractiveServerRenderMode();

            return webApplication;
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
        /// Creates an image with a blue front at the top and a green back.
        /// </summary>
        private static byte[] CreateCarImage()
        {
            using var bitmap = new SKBitmap(width: 32, height: 32);
            using var canvas = new SKCanvas(bitmap);
            using var paint = new SKPaint { Color = secondColor };
            canvas.Clear(firstColor);
            canvas.DrawRect(SKRect.Create(width: 32, height: 12), paint);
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

        private async ValueTask TapAsync(ScreenPoint screenPoint) =>
            await this.page.Mouse.ClickAsync((float)screenPoint.X, (float)screenPoint.Y);

        private async ValueTask SetCameraAsync(double longitude)
        {
            await this.webMapRenderer.SetCameraAsync(
                CreateMapCamera(longitude),
                cancellationToken: TestContext.Current.CancellationToken);
        }

        private async ValueTask AddRasterLayerAsync(string mapSourceId)
        {
            await this.webMapRenderer.AddOrUpdateSourceAsync(
                new MapSource { Id = mapSourceId, Type = MapSourceType.RasterTiles },
                TestContext.Current.CancellationToken);

            await this.webMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(mapSourceId, mapSourceId, MapLayerType.Raster, order: 0),
                TestContext.Current.CancellationToken);
        }

        protected async ValueTask AddFeaturesAsync()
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

            await this.webMapRenderer.AddOrUpdateSourceAsync(mapSource, TestContext.Current.CancellationToken);

            await this.webMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "zones",
                    FeatureSourceId,
                    MapLayerType.Fill,
                    order: 1,
                    (MapStyleProperties.FillColor, "#FF0000")),
                TestContext.Current.CancellationToken);

            await this.webMapRenderer.AddOrUpdateLayerAsync(
                CreateMapLayer(
                    id: "markers",
                    FeatureSourceId,
                    MapLayerType.Circle,
                    order: 2,
                    (MapStyleProperties.CircleColor, "#FFFFFF"),
                    (MapStyleProperties.CircleRadius, 8)),
                TestContext.Current.CancellationToken);
        }

        protected async ValueTask WaitForColorsAsync(SKColor expectedColor, params ScreenPoint[] screenPoints)
        {
            DateTimeOffset endDate = DateTimeOffset.UtcNow.AddSeconds(10);
            SKColor[] expectedColors = screenPoints.Select(_ => expectedColor).ToArray();
            SKColor[] actualColors;

            do
            {
                using SKBitmap bitmap = SKBitmap.Decode(await this.page.ScreenshotAsync());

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
