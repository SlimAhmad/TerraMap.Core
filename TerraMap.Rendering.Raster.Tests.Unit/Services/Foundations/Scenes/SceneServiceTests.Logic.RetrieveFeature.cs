// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Theory]
        [MemberData(nameof(TappedGeometries))]
        public async Task ShouldRetrieveFeatureByPointAsync(MapLayerType mapLayerType, IGeometry geometry)
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource(geometry);
            MapLayer mapLayer = CreateRandomMapLayer(sceneSource.Source.Id, mapLayerType);
            SetupGeometryBroker();
            SetupMapState(CreateRandomMapState());
            SetupSources(sceneSource);
            SetupLayers(mapLayer);

            // when
            SceneFeature actualSceneFeature = await this.sceneService.RetrieveFeatureByPointAsync(
                new ScreenPoint(X: 5, Y: 5),
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.LayerId.Should().Be(mapLayer.Id);
            actualSceneFeature.FeatureId.Should().Be(sceneSource.Source.Features.Single().Id);
            actualSceneFeature.Coordinate.Should().NotBeNull();
        }

        [Fact]
        public async Task ShouldRetrieveFeatureThatSetsItsOwnSizeAsync()
        {
            // given
            var circleRadius = new FeaturePropertyValue();
            circleRadius.PropertyName = "radius";
            SceneSource sceneSource = CreateRandomSceneSource(CreateCoordinate(x: 5, y: 5));
            MapFeature mapFeature = sceneSource.Source.Features.Single();
            mapFeature.Properties = new Dictionary<string, object> { ["radius"] = 40 };
            MapLayer mapLayer = CreateRandomMapLayer(sceneSource.Source.Id, MapLayerType.Circle);

            mapLayer.StyleProperties = new Dictionary<string, object>
            {
                [MapStyleProperties.CircleRadius] = circleRadius
            };

            SetupGeometryBroker();
            SetupMapState(CreateRandomMapState());
            SetupSources(sceneSource);
            SetupLayers(mapLayer);

            // when
            SceneFeature actualSceneFeature = await this.sceneService.RetrieveFeatureByPointAsync(
                new ScreenPoint(X: 35, Y: 5),
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.FeatureId.Should().Be(mapFeature.Id);
        }

        [Fact]
        public async Task ShouldRetrieveFeatureFromHighestLayerAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource(
                CreateCoordinate(x: 5, y: 5),
                CreateCoordinate(x: 6, y: 5));

            MapLayer lowerLayer = CreateRandomMapLayer(sceneSource.Source.Id, MapLayerType.Circle);
            MapLayer upperLayer = CreateRandomMapLayer(sceneSource.Source.Id, MapLayerType.Circle);
            upperLayer.Order = 1;
            MapLayer untestedLayer = CreateRandomMapLayer(sceneSource.Source.Id, MapLayerType.Circle);
            untestedLayer.Order = 2;
            untestedLayer.IsHitTestable = false;
            SetupGeometryBroker();
            SetupMapState(CreateRandomMapState());
            SetupSources(sceneSource);
            SetupLayers(lowerLayer, upperLayer, untestedLayer);

            // when
            SceneFeature actualSceneFeature = await this.sceneService.RetrieveFeatureByPointAsync(
                new ScreenPoint(X: 5, Y: 5),
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.LayerId.Should().Be(upperLayer.Id);
            actualSceneFeature.FeatureId.Should().Be(sceneSource.Source.Features.Last().Id);
        }

        [Theory]
        [MemberData(nameof(TappedGeometries))]
        public async Task ShouldRetrieveNoFeatureIfPointIsElsewhereAsync(MapLayerType mapLayerType, IGeometry geometry)
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource(geometry);
            MapLayer mapLayer = CreateRandomMapLayer(sceneSource.Source.Id, mapLayerType);
            SetupGeometryBroker();
            SetupMapState(CreateRandomMapState());
            SetupSources(sceneSource);
            SetupLayers(mapLayer);

            // when
            SceneFeature actualSceneFeature = await this.sceneService.RetrieveFeatureByPointAsync(
                new ScreenPoint(X: 70, Y: 70),
                TestContext.Current.CancellationToken);

            // then
            actualSceneFeature.Should().BeNull();
        }

        public static TheoryData<MapLayerType, IGeometry> TappedGeometries()
        {
            List<Coordinate> square =
            [
                CreateCoordinate(x: 0, y: 0),
                CreateCoordinate(x: 10, y: 0),
                CreateCoordinate(x: 10, y: 10),
                CreateCoordinate(x: 0, y: 10)
            ];

            var polygon = new Polygon { OuterRing = square };

            return new TheoryData<MapLayerType, IGeometry>
            {
                { MapLayerType.Fill, polygon },
                { MapLayerType.Fill, new MultiPolygon { Polygons = [polygon] } },
                { MapLayerType.Line, new LineString { Coordinates = square } },
                { MapLayerType.Circle, square[0] },
                { MapLayerType.Symbol, square[2] }
            };
        }

        private static Coordinate CreateCoordinate(double x, double y) =>
            new Coordinate { Latitude = y, Longitude = x };

        private void SetupGeometryBroker()
        {
            this.geometryBrokerMock.Setup(broker =>
                broker.GetWorldOffsetsAsync(It.IsAny<MapState>()))
                    .ReturnsAsync([new ScreenPoint(X: 0, Y: 0)]);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetScreenPointsAsync(It.IsAny<MapState>(), It.IsAny<IReadOnlyList<Coordinate>>()))
                    .ReturnsAsync((MapState mapState, IReadOnlyList<Coordinate> coordinates) =>
                        coordinates.Select(coordinate =>
                            new ScreenPoint(X: coordinate.Longitude, Y: coordinate.Latitude)).ToArray());

            this.geometryBrokerMock.Setup(broker =>
                broker.GetDistanceAsync(It.IsAny<ScreenPoint>(), It.IsAny<ScreenPoint>()))
                    .ReturnsAsync((ScreenPoint startPoint, ScreenPoint endPoint) =>
                        ScreenHitTest.GetDistance(startPoint, endPoint));

            this.geometryBrokerMock.Setup(broker =>
                broker.GetDistanceToLineAsync(It.IsAny<ScreenPoint>(), It.IsAny<IReadOnlyList<ScreenPoint>>()))
                    .ReturnsAsync((ScreenPoint screenPoint, IReadOnlyList<ScreenPoint> linePoints) =>
                        ScreenHitTest.GetDistanceToLine(screenPoint, linePoints));

            this.geometryBrokerMock.Setup(broker =>
                broker.IsInsideRingsAsync(It.IsAny<ScreenPoint>(), It.IsAny<IEnumerable<IReadOnlyList<ScreenPoint>>>()))
                    .ReturnsAsync((ScreenPoint screenPoint, IEnumerable<IReadOnlyList<ScreenPoint>> rings) =>
                        ScreenHitTest.IsInsideRings(screenPoint, rings));

            this.geometryBrokerMock.Setup(broker =>
                broker.GetCoordinateAsync(It.IsAny<MapState>(), It.IsAny<ScreenPoint>()))
                    .ReturnsAsync(CreateRandomCoordinate());
        }
    }
}
