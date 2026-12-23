// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Moq;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Brokers.DateTimes;
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.Surfaces;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;
using TerraMap.Rendering.Raster.Services.Foundations.Surfaces;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        private static readonly DateTimeOffset currentDate = DateTimeOffset.UtcNow;
        private readonly Mock<ISurfaceBroker> surfaceBrokerMock;
        private readonly Mock<IGeometryBroker> geometryBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISurfaceService surfaceService;

        public SurfaceServiceTests()
        {
            this.surfaceBrokerMock = new Mock<ISurfaceBroker>();
            this.geometryBrokerMock = new Mock<IGeometryBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(currentDate);

            this.surfaceService = new SurfaceService(
                surfaceBroker: this.surfaceBrokerMock.Object,
                geometryBroker: this.geometryBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static byte[] CreateRandomContent() =>
            Encoding.UTF8.GetBytes(GetRandomString());

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static SKImage CreateImage(int width = 256, int height = 256)
        {
            using var bitmap = new SKBitmap(width, height);

            return SKImage.FromBitmap(bitmap);
        }

        private static SKCanvas CreateCanvas() =>
            new SKCanvas(new SKBitmap(width: 1, height: 1));

        private static MapImage CreateRandomMapImage()
        {
            return new MapImage
            {
                Id = GetRandomString(),
                Content = CreateRandomContent(),
                PixelRatio = 2
            };
        }

        private static TileImage CreateTileImage(
            TileImageKey tileImageKey,
            TileImageStatus status = TileImageStatus.Requested,
            SKImage image = null)
        {
            return new TileImage
            {
                Key = tileImageKey,
                Status = status,
                Image = image,
                UsedDate = currentDate.AddDays(-1)
            };
        }

        private static Scene CreateRasterScene()
        {
            string mapSourceId = GetRandomString();

            var sceneSource = new SceneSource
            {
                Source = new MapSource { Id = mapSourceId, Type = MapSourceType.RasterTiles },
                TileCapabilities = new TileCapabilities()
            };

            return CreateScene(sceneSource, MapLayerType.Raster);
        }

        private static Scene CreateScene(
            SceneSource sceneSource,
            MapLayerType mapLayerType,
            params (string Name, object Value)[] styles)
        {
            var mapLayer = new MapLayer
            {
                Id = GetRandomString(),
                SourceId = sceneSource.Source.Id,
                Type = mapLayerType,
                StyleProperties = styles.ToDictionary(style => style.Name, style => style.Value)
            };

            return new Scene
            {
                State = new MapState
                {
                    Camera = new MapCamera(),
                    Viewport = new MapViewport { Width = 800, Height = 600, PixelRatio = 1 }
                },

                Sources = new Dictionary<string, SceneSource> { [sceneSource.Source.Id] = sceneSource },
                Layers = [mapLayer]
            };
        }

        private static VisibleTile CreateVisibleTile(int zoom, long x, long y)
        {
            return new VisibleTile
            {
                Coordinate = new TileCoordinate { Zoom = zoom, X = x, Y = y },
                Left = 10.4,
                Top = 20.6,
                Size = 256
            };
        }

        private static TileImageKey CreateKey(Scene scene, VisibleTile visibleTile)
        {
            return new TileImageKey(
                SourceId: scene.Layers.Single().SourceId,
                Zoom: visibleTile.Coordinate.Zoom,
                X: visibleTile.Coordinate.X,
                Y: visibleTile.Coordinate.Y);
        }

        private void SetupVisibleTiles(Scene scene, params VisibleTile[] visibleTiles)
        {
            this.geometryBrokerMock.Setup(broker =>
                broker.GetVisibleTilesAsync(scene.State, scene.Sources.Values.Single().TileCapabilities))
                    .ReturnsAsync([.. visibleTiles]);
        }

        private void SetupTileImage(TileImage tileImage)
        {
            this.surfaceBrokerMock.Setup(broker =>
                broker.SelectTileImageByKeyAsync(tileImage.Key))
                    .ReturnsAsync(tileImage);
        }

        private void VerifyDateRead() =>
            this.dateTimeBrokerMock.Verify(broker => broker.GetCurrentDateTimeOffsetAsync(), Times.Once);

        private void VerifyDecode(byte[] content) =>
            this.surfaceBrokerMock.Verify(broker => broker.DecodeImageAsync(content), Times.Once);

        private void VerifyNoOtherCalls()
        {
            this.surfaceBrokerMock.VerifyNoOtherCalls();
            this.geometryBrokerMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
