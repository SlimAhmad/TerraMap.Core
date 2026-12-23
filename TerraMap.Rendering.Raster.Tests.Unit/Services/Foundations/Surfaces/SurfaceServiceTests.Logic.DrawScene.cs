// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Theory]
        [InlineData(0, 0, 0, 256)]
        [InlineData(1, 128, 0, 128)]
        [InlineData(2, 64, 128, 64)]
        public async Task ShouldDrawTileOrPartOfParentTileAsync(
            int parentLevel,
            float expectedSourceLeft,
            float expectedSourceTop,
            float expectedSourceSize)
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();
            using SKImage image = CreateImage();
            Scene inputScene = CreateRasterScene();
            VisibleTile visibleTile = CreateVisibleTile(zoom: 4, x: 5, y: 6);
            TileImageKey tileImageKey = CreateKey(inputScene, visibleTile);

            var loadedKey = new TileImageKey(
                tileImageKey.SourceId,
                Zoom: 4 - parentLevel,
                X: 5 >> parentLevel,
                Y: 6 >> parentLevel);

            TileImage loadedTileImage = CreateTileImage(loadedKey, TileImageStatus.Loaded, image);
            SetupVisibleTiles(inputScene, visibleTile);
            SetupTileImages();
            SetupTileImage(loadedTileImage);

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawImageAsync(
                    inputCanvas,
                    image,
                    SKRect.Create(expectedSourceLeft, expectedSourceTop, expectedSourceSize, expectedSourceSize),
                    new SKRect(10, 21, 266, 277),
                    1),
                        Times.Once);

            loadedTileImage.UsedDate.Should().Be(currentDate);
            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Fact]
        public async Task ShouldTurnTilesAgainstBearingAsync()
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();
            using SKImage image = CreateImage();
            Scene inputScene = CreateRasterScene();
            inputScene.State.Camera = new MapCamera { Bearing = 30 };
            VisibleTile visibleTile = CreateVisibleTile(zoom: 4, x: 5, y: 6);
            TileImageKey tileImageKey = CreateKey(inputScene, visibleTile);
            SetupVisibleTiles(inputScene, visibleTile);
            SetupTileImages();
            SetupTileImage(CreateTileImage(tileImageKey, TileImageStatus.Loaded, image));
            var calls = new List<string>();

            this.geometryBrokerMock.Setup(broker =>
                broker.GetAnchorAsync(inputScene.State))
                    .ReturnsAsync(new ScreenPoint(X: 40, Y: 50));

            this.surfaceBrokerMock.Setup(broker =>
                broker.BeginTurningAsync(inputCanvas, new SKPoint(40, 50), -30))
                    .Callback(() => calls.Add("begin"));

            this.surfaceBrokerMock.Setup(broker =>
                broker.DrawImageAsync(
                    inputCanvas,
                    image,
                    It.IsAny<SKRect>(),
                    It.IsAny<SKRect>(),
                    It.IsAny<double>()))
                        .Callback(() => calls.Add("draw"));

            this.surfaceBrokerMock.Setup(broker =>
                broker.EndTurningAsync(inputCanvas))
                    .Callback(() => calls.Add("end"));

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            calls.Should().Equal("begin", "draw", "end");
            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Fact]
        public async Task ShouldDrawPolygonAsync()
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();

            var polygon = new Polygon
            {
                OuterRing = [CreateCoordinate(1, 1), CreateCoordinate(9, 1), CreateCoordinate(9, 9)],
                Holes = [[CreateCoordinate(5, 3), CreateCoordinate(6, 3), CreateCoordinate(6, 4)]]
            };

            Scene inputScene = CreateFeatureScene(
                new MultiPolygon { Polygons = [polygon] },
                MapLayerType.Fill,
                (MapStyleProperties.FillColor, "#FF0000"),
                (MapStyleProperties.FillOutlineColor, "#0000FF"));

            SKPoint[] expectedOuterRing = CreatePoints((1, 1), (9, 1), (9, 9), (1, 1));
            SKPoint[] expectedHole = CreatePoints((5, 3), (6, 3), (6, 4), (5, 3));

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawPolygonAsync(
                    inputCanvas,
                    It.Is<IEnumerable<SKPoint[]>>(rings =>
                        rings.First().SequenceEqual(expectedOuterRing) && rings.Last().SequenceEqual(expectedHole)),
                    SKColors.Red),
                        Times.Once);

            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawLineAsync(inputCanvas, It.IsAny<SKPoint[]>(), SKColors.Blue, 1),
                    Times.Exactly(callCount: 2));

            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Fact]
        public async Task ShouldDrawLineInEveryWorldOnScreenAsync()
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();
            var lineString = new LineString { Coordinates = [CreateCoordinate(1, 2), CreateCoordinate(3, 4)] };

            Scene inputScene = CreateFeatureScene(
                lineString,
                MapLayerType.Line,
                (MapStyleProperties.LineColor, "#FF0000"),
                (MapStyleProperties.LineWidth, 5));

            SetupWorldOffsets(new ScreenPoint(X: 0, Y: 0), new ScreenPoint(X: 100, Y: 50));

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            VerifyLine(inputCanvas, CreatePoints((1, 2), (3, 4)));
            VerifyLine(inputCanvas, CreatePoints((101, 52), (103, 54)));
            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Fact]
        public async Task ShouldDrawCircleAsync()
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();

            Scene inputScene = CreateFeatureScene(
                CreateCoordinate(7, 8),
                MapLayerType.Circle,
                (MapStyleProperties.CircleColor, "#FF0000"),
                (MapStyleProperties.CircleRadius, 6),
                (MapStyleProperties.CircleStrokeColor, "#0000FF"),
                (MapStyleProperties.CircleStrokeWidth, 2));

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawCircleAsync(inputCanvas, new SKPoint(7, 8), 6, SKColors.Red),
                    Times.Once);

            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawCircleOutlineAsync(inputCanvas, new SKPoint(7, 8), 7, SKColors.Blue, 2),
                    Times.Once);

            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Theory]
        [InlineData("center", 90)]
        [InlineData("bottom", 80)]
        public async Task ShouldDrawSymbolAsync(string iconAnchor, float expectedTop)
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();
            using SKImage image = CreateImage(width: 20, height: 40);
            var iconRotation = new FeaturePropertyValue();
            iconRotation.PropertyName = "rotation";

            var surfaceImage = new SurfaceImage
            {
                Id = GetRandomString(),
                Image = image,
                PixelRatio = 2
            };

            Scene inputScene = CreateFeatureScene(
                CreateCoordinate(50, 100),
                MapLayerType.Symbol,
                (MapStyleProperties.IconAnchor, iconAnchor),
                (MapStyleProperties.IconImage, surfaceImage.Id),
                (MapStyleProperties.IconOpacity, 0.5),
                (MapStyleProperties.IconRotation, iconRotation));

            MapFeature mapFeature = inputScene.Sources.Values.Single().Source.Features.Single();
            mapFeature.Properties = new Dictionary<string, object> { ["rotation"] = 90 };

            this.surfaceBrokerMock.Setup(broker =>
                broker.SelectSurfaceImageByIdAsync(surfaceImage.Id))
                    .ReturnsAsync(surfaceImage);

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawRotatedImageAsync(
                    inputCanvas,
                    image,
                    SKRect.Create(width: 20, height: 40),
                    SKRect.Create(x: 45, y: expectedTop, width: 10, height: 20),
                    new SKPoint(50, 100),
                    90,
                    0.5),
                        Times.Once);

            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Theory]
        [InlineData("map", 60)]
        [InlineData("viewport", 90)]
        [InlineData(null, 90)]
        public async Task ShouldTurnSymbolWithMapIfAlignedToMapAsync(
            string iconRotationAlignment,
            double expectedRotation)
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();
            using SKImage image = CreateImage(width: 20, height: 20);

            var surfaceImage = new SurfaceImage
            {
                Id = GetRandomString(),
                Image = image,
                PixelRatio = 1
            };

            Scene inputScene = CreateFeatureScene(
                CreateCoordinate(50, 100),
                MapLayerType.Symbol,
                (MapStyleProperties.IconImage, surfaceImage.Id),
                (MapStyleProperties.IconRotation, 90),
                (MapStyleProperties.IconRotationAlignment, iconRotationAlignment));

            inputScene.State.Camera.Bearing = 30;

            this.surfaceBrokerMock.Setup(broker =>
                broker.SelectSurfaceImageByIdAsync(surfaceImage.Id))
                    .ReturnsAsync(surfaceImage);

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawRotatedImageAsync(
                    inputCanvas,
                    image,
                    It.IsAny<SKRect>(),
                    It.IsAny<SKRect>(),
                    new SKPoint(50, 100),
                    expectedRotation,
                    1),
                        Times.Once);

            VerifyDrawingBeginsAndEnds(inputCanvas);
        }

        [Fact]
        public async Task ShouldRemoveOldestUnusedTileImagesAboveLimitAsync()
        {
            // given
            using SKCanvas inputCanvas = CreateCanvas();
            Scene inputScene = CreateRasterScene();
            int maximumTileImageCount = 2;

            this.surfaceBrokerMock.Setup(broker =>
                broker.GetMaximumTileImageCountAsync())
                    .ReturnsAsync(maximumTileImageCount);

            TileImage requestedTileImage = CreateTileImage(new TileImageKey("a", Zoom: 1, X: 0, Y: 0));

            TileImage newerTileImage =
                CreateTileImage(new TileImageKey("a", Zoom: 1, X: 1, Y: 0), TileImageStatus.Loaded);

            TileImage olderTileImage =
                CreateTileImage(new TileImageKey("a", Zoom: 1, X: 0, Y: 1), TileImageStatus.Loaded);

            olderTileImage.UsedDate = newerTileImage.UsedDate.AddDays(-1);
            SetupVisibleTiles(inputScene);
            SetupTileImages(requestedTileImage, newerTileImage, olderTileImage);

            // when
            await this.surfaceService.DrawSceneAsync(
                inputCanvas,
                inputScene,
                TestContext.Current.CancellationToken);

            // then
            this.surfaceBrokerMock.Verify(broker =>
                broker.DeleteTileImageAsync(olderTileImage),
                    Times.Once);

            this.surfaceBrokerMock.Verify(broker =>
                broker.DeleteTileImageAsync(It.IsAny<TileImage>()),
                    Times.Once);
        }

        private static Coordinate CreateCoordinate(double x, double y) =>
            new Coordinate { Latitude = y, Longitude = x };

        private static SKPoint[] CreatePoints(params (float X, float Y)[] points) =>
            points.Select(point => new SKPoint(point.X, point.Y)).ToArray();

        private Scene CreateFeatureScene(
            IGeometry geometry,
            MapLayerType mapLayerType,
            params (string Name, object Value)[] styles)
        {
            var sceneSource = new SceneSource();

            sceneSource.Source = new MapSource
            {
                Id = GetRandomString(),
                Type = MapSourceType.Features,
                Features = [new MapFeature { Id = GetRandomString(), Geometry = geometry }]
            };

            SetupWorldOffsets(new ScreenPoint(X: 0, Y: 0));
            SetupTileImages();

            this.geometryBrokerMock.Setup(broker =>
                broker.GetScreenPointsAsync(It.IsAny<MapState>(), It.IsAny<IReadOnlyList<Coordinate>>()))
                    .ReturnsAsync((MapState mapState, IReadOnlyList<Coordinate> coordinates) =>
                        coordinates.Select(coordinate =>
                            new ScreenPoint(X: coordinate.Longitude, Y: coordinate.Latitude)).ToArray());

            return CreateScene(sceneSource, mapLayerType, styles);
        }

        private void SetupWorldOffsets(params ScreenPoint[] worldOffsets)
        {
            this.geometryBrokerMock.Setup(broker =>
                broker.GetWorldOffsetsAsync(It.IsAny<MapState>()))
                    .ReturnsAsync(worldOffsets);
        }

        private void SetupTileImages(params TileImage[] tileImages)
        {
            this.surfaceBrokerMock.Setup(broker =>
                broker.SelectAllTileImagesAsync())
                    .ReturnsAsync([.. tileImages]);
        }

        private void VerifyLine(SKCanvas canvas, SKPoint[] expectedPoints)
        {
            this.surfaceBrokerMock.Verify(broker =>
                broker.DrawLineAsync(
                    canvas,
                    It.Is<SKPoint[]>(points => points.SequenceEqual(expectedPoints)),
                    SKColors.Red,
                    5),
                        Times.Once);
        }

        private void VerifyDrawingBeginsAndEnds(SKCanvas canvas)
        {
            this.surfaceBrokerMock.Verify(broker =>
                broker.BeginDrawingAsync(canvas, SKRect.Create(width: 800, height: 600), It.IsAny<SKColor>()),
                    Times.Once);

            this.surfaceBrokerMock.Verify(broker =>
                broker.EndDrawingAsync(canvas),
                    Times.Once);
        }
    }
}
