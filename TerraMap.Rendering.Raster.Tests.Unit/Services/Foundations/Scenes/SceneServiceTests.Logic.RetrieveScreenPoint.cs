// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveScreenPointByAnchorAtCoordinateAsync()
        {
            // given
            MapAnchor inputMapAnchor = CreateRandomMapAnchor();
            var expectedScreenPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapState mapState = CreateRandomMapState();
            SetupMapState(mapState);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetScreenPointsAsync(mapState, It.Is(SamePlaceAs(inputMapAnchor.Coordinate))))
                    .ReturnsAsync([expectedScreenPoint]);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            VerifyMapStateRead();

            this.geometryBrokerMock.Verify(broker =>
                broker.GetScreenPointsAsync(mapState, It.Is(SamePlaceAs(inputMapAnchor.Coordinate))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveScreenPointByAnchorAtFeatureAsync()
        {
            // given
            Coordinate coordinate = CreateRandomCoordinate();
            SceneSource sceneSource = CreateRandomSceneSource(CreateRandomCoordinate(), coordinate);

            var inputMapAnchor = new MapAnchor
            {
                SourceId = sceneSource.Source.Id,
                FeatureId = sceneSource.Source.Features.Last().Id
            };

            var expectedScreenPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapState mapState = CreateRandomMapState();
            SetupMapState(mapState);
            SetupSources(sceneSource);

            this.geometryBrokerMock.Setup(broker =>
                broker.GetScreenPointsAsync(mapState, It.Is(SamePlaceAs(coordinate))))
                    .ReturnsAsync([expectedScreenPoint]);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            VerifyMapStateRead();
            VerifySourcesRead();

            this.geometryBrokerMock.Verify(broker =>
                broker.GetScreenPointsAsync(mapState, It.Is(SamePlaceAs(coordinate))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoScreenPointByAnchorIfFeatureIsNotFoundAsync()
        {
            // given
            SceneSource sceneSource = CreateRandomSceneSource(CreateRandomCoordinate());

            var inputMapAnchor = new MapAnchor
            {
                SourceId = sceneSource.Source.Id,
                FeatureId = GetRandomString()
            };

            MapState mapState = CreateRandomMapState();
            SetupMapState(mapState);
            SetupSources(sceneSource);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().BeNull();
            VerifyMapStateRead();
            VerifySourcesRead();
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoScreenPointByAnchorIfSourceIsNotFoundAsync()
        {
            // given
            var inputMapAnchor = new MapAnchor
            {
                SourceId = GetRandomString(),
                FeatureId = GetRandomString()
            };

            MapState mapState = CreateRandomMapState();
            SetupMapState(mapState);
            SetupSources();

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().BeNull();
            VerifyMapStateRead();
            VerifySourcesRead();
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveNoScreenPointByAnchorIfFeatureIsNotPointAsync()
        {
            // given
            var lineString = new LineString();
            lineString.Coordinates = [CreateRandomCoordinate(), CreateRandomCoordinate()];
            SceneSource sceneSource = CreateRandomSceneSource(lineString);

            var inputMapAnchor = new MapAnchor
            {
                SourceId = sceneSource.Source.Id,
                FeatureId = sceneSource.Source.Features.Single().Id
            };

            MapState mapState = CreateRandomMapState();
            SetupMapState(mapState);
            SetupSources(sceneSource);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().BeNull();
            VerifyMapStateRead();
            VerifySourcesRead();
            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(179, -179, 181)]
        [InlineData(-179, 179, -181)]
        [InlineData(10, -20, -20)]
        public async Task ShouldRetrieveScreenPointByAnchorInNearestWorldAsync(
            double centerLongitude,
            double longitude,
            double expectedLongitude)
        {
            // given
            MapAnchor inputMapAnchor = CreateRandomMapAnchor();
            inputMapAnchor.Coordinate.Longitude = longitude;
            var expectedScreenPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            MapState mapState = CreateRandomMapState();
            SetupMapState(mapState);
            mapState.Camera.Center.Longitude = centerLongitude;

            var expectedCoordinate = new Coordinate
            {
                Latitude = inputMapAnchor.Coordinate.Latitude,
                Longitude = expectedLongitude
            };

            this.geometryBrokerMock.Setup(broker =>
                broker.GetScreenPointsAsync(mapState, It.Is(SamePlaceAs(expectedCoordinate))))
                    .ReturnsAsync([expectedScreenPoint]);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
        }

        private static Expression<Func<IReadOnlyList<Coordinate>, bool>> SamePlaceAs(Coordinate expectedCoordinate)
        {
            return coordinates => coordinates.Count == 1
                && coordinates[0].Latitude == expectedCoordinate.Latitude
                && Math.Abs(coordinates[0].Longitude - expectedCoordinate.Longitude) < 0.000001;
        }

        private static MapAnchor CreateRandomMapAnchor()
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = CreateRandomCoordinate();

            return mapAnchor;
        }
    }
}
