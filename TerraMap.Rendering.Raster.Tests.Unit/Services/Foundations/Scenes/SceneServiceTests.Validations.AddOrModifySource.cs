// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Scenes
{
    public partial class SceneServiceTests
    {
        public static TheoryData<IGeometry> InvalidGeometries()
        {
            Coordinate coordinate = CreateRandomCoordinate();

            return new TheoryData<IGeometry>
            {
                null,
                new Coordinate { Longitude = 181 },
                new LineString(),
                new LineString { Coordinates = [coordinate] },
                new Polygon { OuterRing = [coordinate, coordinate] },
                new Polygon { OuterRing = [coordinate, coordinate, coordinate], Holes = [null] },
                new MultiPolygon(),
                new MultiPolygon { Polygons = [null] }
            };
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfSceneSourceIsNullAndLogItAsync(
            )
        {
            // given
            SceneSource noSceneSource = null;

            var nullSceneException =
                new NullSceneException(
                    message: "Map source is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(noSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfMapSourceIsNullAndLogItAsync(
            )
        {
            // given
            var invalidSceneSource = new SceneSource();

            var nullSceneException =
                new NullSceneException(
                    message: "Map source is null.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: nullSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfIdIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            SceneSource invalidSceneSource = CreateRandomSceneSource();
            invalidSceneSource.Source.Id = invalidId;

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: "Id",
                value: "Text is required");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfSourceTypeIsNotSupportedAndLogItAsync(
            )
        {
            // given
            SceneSource invalidSceneSource = CreateRandomSceneSource();
            invalidSceneSource.Source.Type = MapSourceType.VectorTiles;

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Source type VectorTiles is not supported by the raster renderer.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfClusteringIsUsedAndLogItAsync(
            )
        {
            // given
            SceneSource invalidSceneSource = CreateRandomSceneSource();
            invalidSceneSource.Source.Clustering = new ClusterOptions();

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Clustering is not supported by the raster renderer.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfTilesAreNotSupportedAndLogItAsync(
            )
        {
            // given
            SceneSource invalidSceneSource = CreateRandomSceneSource();
            invalidSceneSource.Source.Type = MapSourceType.RasterTiles;

            var notSupportedSceneException =
                new NotSupportedSceneException(
                    message: "Raster tiles are not supported, the client of the source has no tile provider.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: notSupportedSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        [MemberData(nameof(InvalidGeometries))]
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfFeaturesAreInvalidAndLogItAsync(
            IGeometry invalidGeometry)
        {
            // given
            SceneSource invalidSceneSource = CreateRandomSceneSource(invalidGeometry);

            var invalidSceneException =
                new InvalidSceneException(
                    message: "Map is invalid, fix the errors and try again.");

            invalidSceneException.UpsertDataList(
                key: nameof(MapSource.Features),
                value: "Every feature must have an id and a valid geometry");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnAddOrModifySourceIfSourceTypeIsChangedAndLogItAsync(
            )
        {
            // given
            SceneSource currentSceneSource = CreateRandomSceneSource();
            SceneSource invalidSceneSource = CreateRandomSceneSource();
            invalidSceneSource.Source.Id = currentSceneSource.Source.Id;
            currentSceneSource.Source.Type = MapSourceType.RasterTiles;
            SetupSources(currentSceneSource);

            var invalidSceneException =
                new InvalidSceneException(
                    message: $"Source {invalidSceneSource.Source.Id} has type RasterTiles, " +
                        "remove it before adding it with another type.");

            var expectedSceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: invalidSceneException);

            // when
            ValueTask addOrModifySourceTask =
                this.sceneService.AddOrModifySourceAsync(invalidSceneSource, TestContext.Current.CancellationToken);

            SceneValidationException actualSceneValidationException =
                await Assert.ThrowsAsync<SceneValidationException>(
                    addOrModifySourceTask.AsTask);

            // then
            actualSceneValidationException.Should().BeEquivalentTo(
                expectedSceneValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSceneValidationException))),
                        Times.Once);

            VerifySourcesRead();

            VerifyNoOtherCalls();
        }
    }
}
