// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveScreenPointByAnchorAtCoordinateAsync()
        {
            // given
            MapAnchor inputMapAnchor = CreateRandomMapAnchor();
            var expectedScreenPoint = new ScreenPoint(X: GetRandomNumber(), Y: GetRandomNumber());
            SetupMapIsCreated();

            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectScreenPointAsync(inputMapAnchor.Coordinate, TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedScreenPoint);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            VerifyMapIsCreatedRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.SelectScreenPointAsync(inputMapAnchor.Coordinate, TestContext.Current.CancellationToken),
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
            SetupMapIsCreated();
            SetupSources(sceneSource);

            this.mapboxBrokerMock.Setup(broker =>
                broker.SelectScreenPointAsync(coordinate, TestContext.Current.CancellationToken))
                    .ReturnsAsync(expectedScreenPoint);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().Be(expectedScreenPoint);
            VerifyMapIsCreatedRead();
            VerifySourcesRead();

            this.mapboxBrokerMock.Verify(broker =>
                broker.SelectScreenPointAsync(coordinate, TestContext.Current.CancellationToken),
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

            SetupMapIsCreated();
            SetupSources(sceneSource);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().BeNull();
            VerifyMapIsCreatedRead();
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

            SetupMapIsCreated();
            SetupSources();

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().BeNull();
            VerifyMapIsCreatedRead();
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

            SetupMapIsCreated();
            SetupSources(sceneSource);

            // when
            ScreenPoint? actualScreenPoint = await this.sceneService.RetrieveScreenPointByAnchorAsync(
                inputMapAnchor,
                TestContext.Current.CancellationToken);

            // then
            actualScreenPoint.Should().BeNull();
            VerifyMapIsCreatedRead();
            VerifySourcesRead();
            VerifyNoOtherCalls();
        }

        private static MapAnchor CreateRandomMapAnchor()
        {
            var mapAnchor = new MapAnchor();
            mapAnchor.Coordinate = CreateRandomCoordinate();

            return mapAnchor;
        }
    }
}
