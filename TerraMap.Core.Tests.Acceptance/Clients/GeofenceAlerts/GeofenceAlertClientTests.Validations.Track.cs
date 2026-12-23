// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using TerraMap.Abstractions.Geofences;
using TerraMap.Core.Models.Clients.GeofenceAlerts.Exceptions;

namespace TerraMap.Core.Tests.Acceptance.Clients.GeofenceAlerts
{
    public sealed partial class GeofenceAlertClientTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfTwoZonesHaveSameIdAsync()
        {
            // when
            ValueTask<List<GeofenceAlert>> trackTask =
                TrackAsync([eastZone, eastZone], CreateVehicleLocation(second: 0, longitude: 0));

            GeofenceAlertClientValidationException actualException =
                await Assert.ThrowsAsync<GeofenceAlertClientValidationException>(trackTask.AsTask);

            // then
            actualException.Data.Contains(nameof(GeofenceAlertRequest.Geofences)).Should().BeTrue();
        }
    }
}
