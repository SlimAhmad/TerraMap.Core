// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnTrackIfValidationErrorOccursAndLogItAsync()
        {
            // given
            VehicleLocation someVehicleLocation = CreateRandomVehicleLocation();

            GeofenceAlertRequest someGeofenceAlertRequest =
                CreateGeofenceAlertRequest(someVehicleLocation, CreateAreaGeofence());

            var innerException = new Xeption(GetRandomString());

            var geofencePresenceValidationException =
                new GeofencePresenceValidationException(GetRandomString(), innerException);

            var expectedGeofenceAlertProcessingDependencyValidationException =
                new GeofenceAlertProcessingDependencyValidationException(
                    message: "Geofence alert processing dependency validation error occurred, fix the errors and try again.",
                    innerException: innerException);

            this.geofencePresenceServiceMock.Setup(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()))
                    .ThrowsAsync(geofencePresenceValidationException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    someGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingDependencyValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingDependencyValidationException);

            this.geofencePresenceServiceMock.Verify(service =>
                service.RetrieveGeofencePresenceByVehicleIdAsync(
                    someVehicleLocation.VehicleId,
                    It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
