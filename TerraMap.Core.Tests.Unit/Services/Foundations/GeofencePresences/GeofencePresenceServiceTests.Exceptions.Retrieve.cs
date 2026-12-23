// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfTimeoutOccursAndLogItAsync()
        {
            // given
            string someVehicleId = GetRandomString();
            var operationCanceledException = new OperationCanceledException();
            var timeoutException = new TimeoutException("The dependency operation timed out.");

            var timeoutGeofencePresenceException =
                new TimeoutGeofencePresenceException(
                    message: "Failed geofence presence timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedGeofencePresenceDependencyException =
                new GeofencePresenceDependencyException(
                    message: "Geofence presence dependency error occurred, contact support.",
                    innerException: timeoutGeofencePresenceException);

            this.geofencePresenceBrokerMock.Setup(broker =>
                broker.SelectGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<GeofencePresence> geofencePresenceTask =
                this.geofencePresenceService.RetrieveGeofencePresenceByVehicleIdAsync(someVehicleId, TestContext.Current.CancellationToken);

            GeofencePresenceDependencyException actualException =
                await Assert.ThrowsAsync<GeofencePresenceDependencyException>(geofencePresenceTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofencePresenceDependencyException);

            this.geofencePresenceBrokerMock.Verify(broker =>
                broker.SelectGeofencePresenceByVehicleIdAsync(someVehicleId, It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedGeofencePresenceDependencyException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionRawWhenCancellationIsRequestedOnRetrieveAsync()
        {
            // given
            string someVehicleId = GetRandomString();
            var cancelledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<GeofencePresence> geofencePresenceTask =
                this.geofencePresenceService.RetrieveGeofencePresenceByVehicleIdAsync(someVehicleId, cancelledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(geofencePresenceTask.AsTask);
            VerifyNoOtherCalls();
        }
    }
}
