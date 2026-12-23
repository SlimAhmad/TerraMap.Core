// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveScreenPointByAnchorIfAnchorIsNullAndLogItAsync()
        {
            // given
            MapAnchor nullMapAnchor = null;

            var nullSceneException =
                new NullSceneException(message: "Map anchor is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask<ScreenPoint?> retrieveScreenPointByAnchorTask =
                this.sceneService.RetrieveScreenPointByAnchorAsync(
                    nullMapAnchor,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    retrieveScreenPointByAnchorTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidMapAnchors))]
        public async Task ShouldThrowValidationExceptionOnRetrieveScreenPointByAnchorIfAnchorIsInvalidAndLogItAsync(
            MapAnchor invalidMapAnchor)
        {
            // given
            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(MapAnchor),
                value: "Valid coordinate, or ids of a source and a feature, are required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask<ScreenPoint?> retrieveScreenPointByAnchorTask =
                this.sceneService.RetrieveScreenPointByAnchorAsync(
                    invalidMapAnchor,
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    retrieveScreenPointByAnchorTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveScreenPointByAnchorIfMapIsNotFoundAndLogItAsync()
        {
            // given
            var notFoundSceneException =
                new NotFoundSceneException(
                    message: "Could not find the map, initialize the renderer first.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notFoundSceneException);

            // when
            ValueTask<ScreenPoint?> retrieveScreenPointByAnchorTask =
                this.sceneService.RetrieveScreenPointByAnchorAsync(
                    CreateRandomMapAnchor(),
                    TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    retrieveScreenPointByAnchorTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifyMapStateRead();

            VerifyNoOtherCalls();
        }

        public static TheoryData<MapAnchor> InvalidMapAnchors()
        {
            return new TheoryData<MapAnchor>
            {
                new MapAnchor(),
                new MapAnchor { SourceId = GetRandomString() },
                new MapAnchor { FeatureId = GetRandomString() },
                new MapAnchor { Coordinate = new Coordinate { Latitude = 91, Longitude = 0 } },
                new MapAnchor { Coordinate = new Coordinate { Latitude = 0, Longitude = double.NaN } }
            };
        }
    }
}
