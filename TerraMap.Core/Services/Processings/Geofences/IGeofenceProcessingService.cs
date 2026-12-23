// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Core.Services.Processings.Geofences
{
    internal interface IGeofenceProcessingService
    {
        ValueTask<List<Geofence>> RetrieveGeofencesByLocationAsync(
            List<Geofence> geofences,
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<List<Geofence>> RetrieveGeofencesByCoordinateAsync(
            List<Geofence> geofences,
            Coordinate coordinate,
            CancellationToken cancellationToken = default);
    }
}
