// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerLayers.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerLayers
{
    public partial class MarkerLayerServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyAllMarkersIfMarkersAreNullAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> nullMarkers = null;

            var nullMarkerLayerException =
                new NullMarkerLayerException(
                    message: "Markers are null.");

            var expectedMarkerLayerValidationException =
                new MarkerLayerValidationException(
                    message: "Marker layer validation error occurred, fix the errors and try again.",
                    innerException: nullMarkerLayerException);

            // when
            ValueTask actualTask =
                this.markerLayerService.ModifyAllMarkersAsync(nullMarkers, TestContext.Current.CancellationToken);

            MarkerLayerValidationException actualMarkerLayerValidationException =
                await Assert.ThrowsAsync<MarkerLayerValidationException>(actualTask.AsTask);

            // then
            actualMarkerLayerValidationException.Should().BeEquivalentTo(
                expectedMarkerLayerValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerLayerValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyMarkersIfMarkersAreNullAndLogItAsync()
        {
            // given
            List<MarkerAnnotation> nullMarkers = null;

            var nullMarkerLayerException =
                new NullMarkerLayerException(
                    message: "Markers are null.");

            var expectedMarkerLayerValidationException =
                new MarkerLayerValidationException(
                    message: "Marker layer validation error occurred, fix the errors and try again.",
                    innerException: nullMarkerLayerException);

            // when
            ValueTask actualTask =
                this.markerLayerService.ModifyMarkersAsync(
                    nullMarkers,
                    TimeSpan.Zero,
                    TestContext.Current.CancellationToken);

            MarkerLayerValidationException actualMarkerLayerValidationException =
                await Assert.ThrowsAsync<MarkerLayerValidationException>(actualTask.AsTask);

            // then
            actualMarkerLayerValidationException.Should().BeEquivalentTo(
                expectedMarkerLayerValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerLayerValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
