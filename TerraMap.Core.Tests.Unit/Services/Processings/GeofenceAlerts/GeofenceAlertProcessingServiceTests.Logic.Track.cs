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
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Tests.Unit.Services.Processings.GeofenceAlerts
{
    public partial class GeofenceAlertProcessingServiceTests
    {
        [Fact]
        public async Task ShouldTrackVehicleThatEntersGeofenceAsync()
        {
            // given
            VehicleLocation inputVehicleLocation = CreateRandomVehicleLocation();
            Geofence enteredGeofence = CreateAreaGeofence();
            Geofence otherGeofence = CreateAreaGeofence();
            GeofencePresence noGeofencePresence = null;

            GeofenceAlertRequest inputGeofenceAlertRequest =
                CreateGeofenceAlertRequest(inputVehicleLocation, enteredGeofence, otherGeofence);

            GeofenceAlert expectedGeofenceAlert =
                CreateGeofenceAlert(GeofenceAlertType.Entered, enteredGeofence, inputVehicleLocation);

            GeofencePresence expectedGeofencePresence =
                CreateGeofencePresence(inputVehicleLocation, enteredGeofence.Id);

            SetupGeofencePresence(inputVehicleLocation.VehicleId, noGeofencePresence);
            SetupContains(enteredGeofence, isInside: true);
            SetupContains(otherGeofence, isInside: false);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    inputGeofenceAlertRequest,
                    TestContext.Current.CancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEquivalentTo([expectedGeofenceAlert]);
            VerifyRetrieve(inputVehicleLocation.VehicleId, Times.Once());
            VerifyContains(enteredGeofence, inputVehicleLocation);
            VerifyContains(otherGeofence, inputVehicleLocation);
            VerifyTryModify(expectedGeofencePresence, noGeofencePresence, Times.Once());
            VerifyNoOtherCalls();
        }
    }
}
