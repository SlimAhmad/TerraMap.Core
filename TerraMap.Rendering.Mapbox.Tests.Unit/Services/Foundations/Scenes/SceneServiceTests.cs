// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using KellermanSoftware.CompareNetObjects;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;
using TerraMap.Rendering.Mapbox.Brokers.Loggings;
using TerraMap.Rendering.Mapbox.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Services.Foundations.Scenes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        private readonly Mock<IMapboxBroker> mapboxBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISceneService sceneService;

        public SceneServiceTests()
        {
            this.mapboxBrokerMock = new Mock<IMapboxBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.sceneService = new SceneService(
                mapboxBroker: this.mapboxBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static ScreenPoint CreateRandomScreenPoint() =>
            new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());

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
                Zoom = GetRandomNumber()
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
                Constraints = new CameraConstraints { MaximumZoom = 20, MaximumPitch = 50 }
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

        private static MapImage CreateRandomMapImage()
        {
            return new MapImage
            {
                Id = GetRandomString(),
                Content = [1, 2, 3],
                PixelRatio = 2
            };
        }

        private void SetupMapIsCreated()
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ReturnsAsync(true);
        }

        private void SetupSources(params SceneSource[] sceneSources)
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectAllSourcesAsync())
                    .ReturnsAsync(CreateSceneSources(sceneSources));
        }

        private void SetupLayers(params MapLayer[] mapLayers)
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectAllLayersAsync())
                    .ReturnsAsync([.. mapLayers]);
        }

        private void SetupCamera(MapCamera mapCamera)
        {
            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectCameraAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapCamera);
        }

        private void VerifyMapIsCreatedRead() =>
            this.mapboxBrokerMock.Verify(broker => broker.SelectIsMapCreatedAsync(), Times.Once);

        private void VerifyCameraRead()
        {
            this.mapboxBrokerMock.Verify(broker =>
                broker.SelectCameraAsync(TestContext.Current.CancellationToken),
                    Times.Once);
        }

        private void VerifySourcesRead() =>
            this.mapboxBrokerMock.Verify(broker => broker.SelectAllSourcesAsync(), Times.Once);

        private void VerifyLayersRead() =>
            this.mapboxBrokerMock.Verify(broker => broker.SelectAllLayersAsync(), Times.Once);

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => new CompareLogic().Compare(expected, actual).AreEqual;

        private void VerifyNoOtherCalls()
        {
            this.mapboxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
