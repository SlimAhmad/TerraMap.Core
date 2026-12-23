// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Services.Foundations.GeofencePresences
{
    internal interface IGeofencePresenceService
    {
        ValueTask<GeofencePresence> RetrieveGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);

        ValueTask<bool> TryModifyGeofencePresenceAsync(
            GeofencePresence geofencePresence,
            GeofencePresence previousGeofencePresence,
            CancellationToken cancellationToken = default);

        ValueTask<GeofencePresence> RemoveGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);
    }
}
