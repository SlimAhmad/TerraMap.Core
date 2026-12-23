// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;

namespace TerraMap.Core.Services.Processings.GeofenceAlerts
{
    internal interface IGeofenceAlertProcessingService
    {
        ValueTask<List<GeofenceAlert>> TrackVehicleLocationsAsync(
            GeofenceAlertRequest geofenceAlertRequest,
            CancellationToken cancellationToken = default);

        ValueTask<List<string>> RemoveVehicleByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);
    }
}
