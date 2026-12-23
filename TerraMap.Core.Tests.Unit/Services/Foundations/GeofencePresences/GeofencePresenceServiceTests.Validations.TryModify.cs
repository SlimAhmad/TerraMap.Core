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
        [Fact]
        public async Task ShouldThrowValidationExceptionOnTryModifyIfGeofencePresenceIsNullAndLogItAsync()
        {
            // given
            GeofencePresence nullGeofencePresence = null;

            var nullGeofencePresenceException =
                new NullGeofencePresenceException(message: "Geofence presence is null.");

            var expectedGeofencePresenceValidationException =
                new GeofencePresenceValidationException(
                    message: "Geofence presence validation error occurred, fix the errors and try again.",
                    innerException: nullGeofencePresenceException);

            // when
            ValueTask<bool> geofencePresenceTask =
                this.geofencePresenceService.TryModifyGeofencePresenceAsync(
                    nullGeofencePresence,
                    previousGeofencePresence: null,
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

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnTryModifyIfGeofencePresenceIsInvalidAndLogItAsync(
            string invalidVehicleId)
        {
            // given
            var invalidGeofencePresence = new GeofencePresence { VehicleId = invalidVehicleId };

            var invalidGeofencePresenceException =
                new InvalidGeofencePresenceException(
                    message: "Geofence presence is invalid, fix the errors and try again.");

            invalidGeofencePresenceException.AddData(
                key: nameof(GeofencePresence.VehicleId),
                values: "Text is required");

            invalidGeofencePresenceException.AddData(
                key: nameof(GeofencePresence.GeofenceIds),
                values: "Ids are required");

            var expectedGeofencePresenceValidationException =
                new GeofencePresenceValidationException(
                    message: "Geofence presence validation error occurred, fix the errors and try again.",
                    innerException: invalidGeofencePresenceException);

            // when
            ValueTask<bool> geofencePresenceTask =
                this.geofencePresenceService.TryModifyGeofencePresenceAsync(
                    invalidGeofencePresence,
                    previousGeofencePresence: null,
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
