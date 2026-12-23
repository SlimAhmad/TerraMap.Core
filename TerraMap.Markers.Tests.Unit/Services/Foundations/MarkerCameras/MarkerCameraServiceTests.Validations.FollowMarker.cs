// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Markers.Models.Cameras;
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnFollowMarkerIfMarkerCameraIsNullAndLogItAsync()
        {
            // given
            MarkerCamera noMarkerCamera = null;
            Action someGestureHandler = () => { };

            var nullMarkerCameraException =
                new NullMarkerCameraException(
                    message: "Marker camera is null.");

            var expectedMarkerCameraValidationException =
                new MarkerCameraValidationException(
                    message: "Marker camera validation error occurred, fix the errors and try again.",
                    innerException: nullMarkerCameraException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    noMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraValidationException actualMarkerCameraValidationException =
                await Assert.ThrowsAsync<MarkerCameraValidationException>(actualTask.AsTask);

            // then
            actualMarkerCameraValidationException.Should().BeEquivalentTo(
                expectedMarkerCameraValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnFollowMarkerIfMarkerCameraIsInvalidAndLogItAsync(
            string invalidId)
        {
            // given
            var invalidMarkerCamera = new MarkerCamera
            {
                MarkerId = invalidId,
                Zoom = -1,
                Pitch = 90
            };

            Action noGestureHandler = null;

            var invalidMarkerCameraException =
                new InvalidMarkerCameraException(
                    message: "Marker camera is invalid, fix the errors and try again.");

            invalidMarkerCameraException.UpsertDataList(
                key: nameof(MarkerCamera.MarkerId),
                value: "Text is required");

            invalidMarkerCameraException.UpsertDataList(
                key: nameof(MarkerCamera.Zoom),
                value: "Value must be 0 or more");

            invalidMarkerCameraException.UpsertDataList(
                key: nameof(MarkerCamera.Pitch),
                value: "Value must be from 0 to 85");

            invalidMarkerCameraException.UpsertDataList(
                key: "GestureHandler",
                value: "Handler is required");

            var expectedMarkerCameraValidationException =
                new MarkerCameraValidationException(
                    message: "Marker camera validation error occurred, fix the errors and try again.",
                    innerException: invalidMarkerCameraException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    invalidMarkerCamera,
                    noGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraValidationException actualMarkerCameraValidationException =
                await Assert.ThrowsAsync<MarkerCameraValidationException>(actualTask.AsTask);

            // then
            actualMarkerCameraValidationException.Should().BeEquivalentTo(
                expectedMarkerCameraValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnFollowMarkerIfPitchIsNotSupportedAndLogItAsync()
        {
            // given
            MarkerCamera someMarkerCamera = CreateRandomMarkerCamera();
            someMarkerCamera.Pitch = GetRandomNumber();
            Action someGestureHandler = () => { };
            SetupIsPitchSupported(isPitchSupported: false);

            var invalidMarkerCameraException =
                new InvalidMarkerCameraException(
                    message: "This map does not support pitch, set it to 0.");

            var expectedMarkerCameraValidationException =
                new MarkerCameraValidationException(
                    message: "Marker camera validation error occurred, fix the errors and try again.",
                    innerException: invalidMarkerCameraException);

            // when
            ValueTask actualTask =
                this.markerCameraService.FollowMarkerAsync(
                    someMarkerCamera,
                    someGestureHandler,
                    TestContext.Current.CancellationToken);

            MarkerCameraValidationException actualMarkerCameraValidationException =
                await Assert.ThrowsAsync<MarkerCameraValidationException>(actualTask.AsTask);

            // then
            actualMarkerCameraValidationException.Should().BeEquivalentTo(
                expectedMarkerCameraValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerCameraValidationException))),
                        Times.Once);

            VerifyIsPitchSupportedRead();
            VerifyNoOtherCalls();
        }
    }
}
