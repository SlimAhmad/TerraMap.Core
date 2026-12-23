// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using TerraMap.Abstractions.Geofences;

namespace TerraMap.Core.Tests.Unit.Clients.GeofenceAlerts
{
    public partial class GeofenceAlertClientTests
    {
        [Fact]
        public async Task ShouldTrackVehicleLocationsAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            GeofenceAlertRequest inputGeofenceAlertRequest = CreateRandomGeofenceAlertRequest();
            List<GeofenceAlert> returnedGeofenceAlerts = [new GeofenceAlert { VehicleId = GetRandomString() }];
            List<GeofenceAlert> expectedGeofenceAlerts = returnedGeofenceAlerts.DeepClone();

            this.geofenceAlertProcessingServiceMock.Setup(service =>
                service.TrackVehicleLocationsAsync(inputGeofenceAlertRequest, cancellationToken))
                    .ReturnsAsync(returnedGeofenceAlerts);

            // when
            List<GeofenceAlert> actualGeofenceAlerts =
                await this.geofenceAlertClient.TrackVehicleLocationsAsync(inputGeofenceAlertRequest, cancellationToken);

            // then
            actualGeofenceAlerts.Should().BeEquivalentTo(expectedGeofenceAlerts);

            this.geofenceAlertProcessingServiceMock.Verify(service =>
                service.TrackVehicleLocationsAsync(inputGeofenceAlertRequest, cancellationToken),
                    Times.Once);

            this.geofenceAlertProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
