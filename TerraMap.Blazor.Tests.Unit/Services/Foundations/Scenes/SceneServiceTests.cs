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
using Microsoft.AspNetCore.Components;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Brokers.WebMaps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;
using Tynamix.ObjectFiller;
using Xeptions;

namespace TerraMap.Blazor.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        private readonly Mock<IWebMapBroker> webMapBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISceneService sceneService;

        public SceneServiceTests()
        {
            this.webMapBrokerMock = new Mock<IWebMapBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.sceneService = new SceneService(
                webMapBroker: this.webMapBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static double GetRandomNumber() =>
            new IntRange(min: 2, max: 10).GetValue();

        private static WebMapOverlay CreateRandomWebMapOverlay()
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = CreateRandomCoordinate();

            return new WebMapOverlay
            {
                Id = GetRandomString(),
                Element = new ElementReference(GetRandomString()),
                Anchor = mapAnchor
            };
        }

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

        private static FeatureTransition CreateRandomFeatureTransition()
        {
            return new FeatureTransition
            {
                Duration = TimeSpan.FromSeconds(GetRandomNumber()),
                RotationPropertyName = GetRandomString()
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
            this.webMapBrokerMock.Setup(broker =>
                broker.SelectIsMapCreatedAsync())
                    .ReturnsAsync(true);
        }

        private void SetupSources(params SceneSource[] sceneSources)
        {
            this.webMapBrokerMock.Setup(broker =>
                broker.SelectAllSourcesAsync())
                    .ReturnsAsync(CreateSceneSources(sceneSources));
        }

        private void SetupLayers(params MapLayer[] mapLayers)
        {
            this.webMapBrokerMock.Setup(broker =>
                broker.SelectAllLayersAsync())
                    .ReturnsAsync([.. mapLayers]);
        }

        private void SetupCamera(MapCamera mapCamera)
        {
            this.webMapBrokerMock.Setup(broker =>
                broker.SelectCameraAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(mapCamera);
        }

        private void VerifyMapIsCreatedRead() =>
            this.webMapBrokerMock.Verify(broker => broker.SelectIsMapCreatedAsync(), Times.Once);

        private void VerifyCameraRead()
        {
            this.webMapBrokerMock.Verify(broker =>
                broker.SelectCameraAsync(TestContext.Current.CancellationToken),
                    Times.Once);
        }

        private void VerifySourcesRead() =>
            this.webMapBrokerMock.Verify(broker => broker.SelectAllSourcesAsync(), Times.Once);

        private void VerifyLayersRead() =>
            this.webMapBrokerMock.Verify(broker => broker.SelectAllLayersAsync(), Times.Once);

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => new CompareLogic().Compare(expected, actual).AreEqual;

        private static FeatureCamera CreateRandomFeatureCamera()
        {
            return new FeatureCamera
            {
                Zoom = new IntRange(min: 1, max: 20).GetValue(),
                Pitch = new IntRange(min: 0, max: 60).GetValue(),
                BearingPropertyName = GetRandomString()
            };
        }

        private void VerifyNoOtherCalls()
        {
            this.webMapBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
