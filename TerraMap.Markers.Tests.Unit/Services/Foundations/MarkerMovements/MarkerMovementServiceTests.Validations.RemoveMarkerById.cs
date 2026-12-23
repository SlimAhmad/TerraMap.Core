// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Markers.Models.Services.Foundations.MarkerMovements.Exceptions;

namespace TerraMap.Markers.Tests.Unit.Services.Foundations.MarkerMovements
{
    public partial class MarkerMovementServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRemoveMarkerByIdIfIdIsInvalidAndLogItAsync(string invalidId)
        {
            // given
            var invalidMarkerMovementException =
                new InvalidMarkerMovementException(
                    message: "Marker is invalid, fix the errors and try again.");

            invalidMarkerMovementException.UpsertDataList(
                key: nameof(MarkerAnnotation.Id),
                value: "Text is required");

            var expectedMarkerMovementValidationException =
                new MarkerMovementValidationException(
                    message: "Marker movement validation error occurred, fix the errors and try again.",
                    innerException: invalidMarkerMovementException);

            // when
            ValueTask actualTask =
                this.markerMovementService.RemoveMarkerByIdAsync(invalidId, TestContext.Current.CancellationToken);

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
