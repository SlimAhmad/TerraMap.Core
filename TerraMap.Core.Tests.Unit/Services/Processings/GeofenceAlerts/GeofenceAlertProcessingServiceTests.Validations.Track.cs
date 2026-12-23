// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnTrackIfGeofenceAlertRequestIsNullAndLogItAsync()
        {
            // given
            GeofenceAlertRequest nullGeofenceAlertRequest = null;

            var nullGeofenceAlertRequestException =
                new NullGeofenceAlertRequestException(message: "Geofence alert request is null.");

            var expectedGeofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: nullGeofenceAlertRequestException);

            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    nullGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            GeofenceAlertProcessingValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertProcessingValidationException>(trackTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedGeofenceAlertProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedGeofenceAlertProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
