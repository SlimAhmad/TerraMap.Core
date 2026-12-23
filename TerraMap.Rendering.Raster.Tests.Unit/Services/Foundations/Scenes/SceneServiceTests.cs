// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Services.Foundations.Scenes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        private readonly Mock<ISceneBroker> sceneBrokerMock;
        private readonly Mock<IGeometryBroker> geometryBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISceneService sceneService;

        public SceneServiceTests()
        {
            this.sceneBrokerMock = new Mock<ISceneBroker>();
            this.geometryBrokerMock = new Mock<IGeometryBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.sceneService = new SceneService(
                sceneBroker: this.sceneBrokerMock.Object,
                geometryBroker: this.geometryBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Coordinate CreateRandomCoordinate()
        {
            return new Coordinate
            {
                Latitude = GetRandomNumber(),
                Longitude = GetRandomNumber()
            };
        }

        private static MapCamera CreateRandomMapCamera()
        {
            return new MapCamera
            {
                Center = CreateRandomCoordinate(),
                Zoom = GetRandomNumber(),
                Bearing = GetRandomNumber()
            };
        }

        private static MapViewport CreateRandomMapViewport()
        {
            return new MapViewport
            {
                Width = GetRandomNumber(),
                Height = GetRandomNumber(),
                PixelRatio = GetRandomNumber()
            };
        }

        private static MapState CreateRandomMapState()
        {
            return new MapState
            {
                Camera = CreateRandomMapCamera(),
                Padding = new MapPadding(),
                Viewport = CreateRandomMapViewport(),
                Constraints = new CameraConstraints { MaximumZoom = 20 }
            };
        }

        private static SceneSource CreateRandomSceneSource(params IGeometry[] geometries)
        {
            var sceneSource = new SceneSource();

            sceneSource.Source = new MapSource
            {
                Id = GetRandomString(),
                Type = MapSourceType.Features,
                Features = geometries.Select(CreateRandomMapFeature).ToList()
            };

            return sceneSource;
        }

        private static MapFeature CreateRandomMapFeature(IGeometry geometry)
        {
            return new MapFeature
            {
                Id = GetRandomString(),
                Geometry = geometry
            };
        }

        private static MapLayer CreateRandomMapLayer(string mapSourceId, MapLayerType mapLayerType = MapLayerType.Line)
        {
            return new MapLayer
            {
                Id = GetRandomString(),
                SourceId = mapSourceId,
                Type = mapLayerType,
                IsVisible = true,
                MaximumZoom = 22,
                IsHitTestable = true
            };
        }

        private static Dictionary<string, SceneSource> CreateSceneSources(params SceneSource[] sceneSources) =>
            sceneSources.ToDictionary(sceneSource => sceneSource.Source.Id);

        private void SetupMapState(MapState mapState)
        {
            this.sceneBrokerMock.Setup(broker =>
                broker.SelectStateAsync())
                    .ReturnsAsync(mapState);
        }

        private void SetupSources(params SceneSource[] sceneSources)
        {
            this.sceneBrokerMock.Setup(broker =>
                broker.SelectAllSourcesAsync())
                    .ReturnsAsync(CreateSceneSources(sceneSources));
        }

        private void SetupLayers(params MapLayer[] mapLayers)
        {
            this.sceneBrokerMock.Setup(broker =>
                broker.SelectAllLayersAsync())
                    .ReturnsAsync([.. mapLayers]);
        }

        private void VerifyMapStateRead() =>
            this.sceneBrokerMock.Verify(broker => broker.SelectStateAsync(), Times.Once);

        private void VerifySourcesRead() =>
            this.sceneBrokerMock.Verify(broker => broker.SelectAllSourcesAsync(), Times.Once);

        private void VerifyLayersRead() =>
            this.sceneBrokerMock.Verify(broker => broker.SelectAllLayersAsync(), Times.Once);

        private void VerifyMapStateUpdate(MapState expectedMapState)
        {
            this.sceneBrokerMock.Verify(broker =>
                broker.UpdateStateAsync(It.Is(SameMapStateAs(expectedMapState))),
                    Times.Once);
        }

        private static Expression<Func<MapState, bool>> SameMapStateAs(MapState expectedMapState) =>
            actualMapState => new CompareLogic().Compare(expectedMapState, actualMapState).AreEqual;

        private void VerifyNoOtherCalls()
        {
            this.sceneBrokerMock.VerifyNoOtherCalls();
            this.geometryBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
