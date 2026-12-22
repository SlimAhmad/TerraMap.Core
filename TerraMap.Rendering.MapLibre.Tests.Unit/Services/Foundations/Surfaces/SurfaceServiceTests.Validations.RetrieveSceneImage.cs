// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.MapLibre.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSceneImageIfMapImageIsNullAndLogItAsync()
        {
            // given
            MapImage noMapImage = null;

            var nullSurfaceException =
                new NullSurfaceException(
                    message: "Map image is null.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: nullSurfaceException);

            // when
            ValueTask<SceneImage> retrieveSceneImageTask =
                this.surfaceService.RetrieveSceneImageAsync(
                    noMapImage,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    retrieveSceneImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSceneImageIfMapImageIsInvalidAndLogItAsync()
        {
            // given
            var invalidMapImage = new MapImage();
            invalidMapImage.PixelRatio = 0;

            var invalidSurfaceException =
                new InvalidSurfaceException(
                    message: "Surface is invalid, fix the errors and try again.");

            invalidSurfaceException.UpsertDataList(
                key: nameof(MapImage.Id),
                value: "Text is required");

            invalidSurfaceException.UpsertDataList(
                key: nameof(MapImage.Content),
                value: "Content is required");

            invalidSurfaceException.UpsertDataList(
                key: nameof(MapImage.PixelRatio),
                value: "Value must be more than 0");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: invalidSurfaceException);

            // when
            ValueTask<SceneImage> retrieveSceneImageTask =
                this.surfaceService.RetrieveSceneImageAsync(
                    invalidMapImage,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    retrieveSceneImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSceneImageIfImageIsNotDecodedAndLogItAsync()
        {
            // given
            MapImage someMapImage = CreateRandomMapImage();

            var invalidSurfaceException =
                new InvalidSurfaceException(
                    message: $"Image {someMapImage.Id} is not an image that can be decoded, " +
                        "such as PNG, JPEG or WebP.");

            var expectedSurfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: invalidSurfaceException);

            // when
            ValueTask<SceneImage> retrieveSceneImageTask =
                this.surfaceService.RetrieveSceneImageAsync(
                    someMapImage,
                    TestContext.Current.CancellationToken);

            SurfaceValidationException actualSurfaceValidationException =
                await Assert.ThrowsAsync<SurfaceValidationException>(
                    retrieveSceneImageTask.AsTask);

            // then
            actualSurfaceValidationException.Should().BeEquivalentTo(
                expectedSurfaceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceValidationException))),
                        Times.Once);

            VerifyDecode(someMapImage.Content);

            VerifyNoOtherCalls();
        }
    }
}
