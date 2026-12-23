// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------


using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerCameras.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerCameras
{
    public partial class MarkerCameraServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyCameraIfMarkersAreNullAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> noMarkers = null;

            var nullMarkerCameraException =
                new NullMarkerCameraException(
                    message: "Markers are null.");

            var expectedMarkerCameraValidationException =
                new MarkerCameraValidationException(
                    message: "Marker camera validation error occurred, fix the errors and try again.",
                    innerException: nullMarkerCameraException);

            // when
            ValueTask actualTask =
                this.markerCameraService.ModifyCameraAsync(noMarkers, TestContext.Current.CancellationToken);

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
    }
}
