// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyMarkersIfMarkerIsNullAndLogItAsync(bool isListNull)
        {
            // given
            List<MarkerAnnotation> nullMarkers = isListNull ? null : [null];

            var nullMarkerMovementException =
                new NullMarkerMovementException(
                    message: "Marker is null.");

            var expectedMarkerMovementValidationException =
                new MarkerMovementValidationException(
                    message: "Marker movement validation error occurred, fix the errors and try again.",
                    innerException: nullMarkerMovementException);

            // when
            ValueTask<MarkerFrame> actualTask =
                this.markerMovementService.AddOrModifyMarkersAsync(nullMarkers, TestContext.Current.CancellationToken);

            MarkerMovementValidationException actualMarkerMovementValidationException =
                await Assert.ThrowsAsync<MarkerMovementValidationException>(actualTask.AsTask);

            // then
            actualMarkerMovementValidationException.Should().BeEquivalentTo(
                expectedMarkerMovementValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerMovementValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnAddOrModifyMarkersIfMarkerIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            var invalidMarker = new MarkerAnnotation
            {
                Id = invalidText,
                Coordinate = CreateCoordinate(latitude: 91, longitude: 0),
                ImageId = invalidText,
                Rotation = double.NaN
            };

            var invalidMarkerMovementException =
                new InvalidMarkerMovementException(
                    message: "Marker is invalid, fix the errors and try again.");

            invalidMarkerMovementException.UpsertDataList(
                key: nameof(MarkerAnnotation.Id),
                value: "Every marker must have an id");

            invalidMarkerMovementException.UpsertDataList(
                key: nameof(MarkerAnnotation.Coordinate),
                value: "Latitude must be between -90 and 90, and longitude between -180 and 180");

            invalidMarkerMovementException.UpsertDataList(
                key: nameof(MarkerAnnotation.ImageId),
                value: "Every marker must have the id of an image");

            invalidMarkerMovementException.UpsertDataList(
                key: nameof(MarkerAnnotation.Rotation),
                value: "Value must be a finite number");

            var expectedMarkerMovementValidationException =
                new MarkerMovementValidationException(
                    message: "Marker movement validation error occurred, fix the errors and try again.",
                    innerException: invalidMarkerMovementException);

            // when
            ValueTask<MarkerFrame> actualTask =
                this.markerMovementService.AddOrModifyMarkersAsync(
                    [invalidMarker],
                    TestContext.Current.CancellationToken);

            MarkerMovementValidationException actualMarkerMovementValidationException =
                await Assert.ThrowsAsync<MarkerMovementValidationException>(actualTask.AsTask);

            // then
            actualMarkerMovementValidationException.Should().BeEquivalentTo(
                expectedMarkerMovementValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedMarkerMovementValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
