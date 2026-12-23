// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Foundations.GeofencePresences
{
    public partial class GeofencePresenceServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfVehicleIdIsInvalidAndLogItAsync(
            string invalidVehicleId)
        {
            // given
            var invalidGeofencePresenceException =
                new InvalidGeofencePresenceException(
                    message: "Geofence presence is invalid, fix the errors and try again.");

            invalidGeofencePresenceException.AddData(
                key: "vehicleId",
                values: "Text is required");

            var expectedGeofencePresenceValidationException =
                new GeofencePresenceValidationException(
                    message: "Geofence presence validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofencePresenceException);

            // when
            ValueTask<GeofencePresence> geofencePresenceTask =
                this.geofencePresenceService.RetrieveGeofencePresenceByVehicleIdAsync(
                    invalidVehicleId,
                    TestContext.Current.CancellationToken);

            GeofencePresenceValidationException actualException =
                await Assert.ThrowsAsync<GeofencePresenceValidationException>(geofencePresenceTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofencePresenceValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedGeofencePresenceValidationException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
