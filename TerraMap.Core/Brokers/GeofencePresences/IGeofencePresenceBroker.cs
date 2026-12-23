// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Brokers.GeofencePresences
{
    internal interface IGeofencePresenceBroker
    {
        ValueTask<GeofencePresence> SelectGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);

        ValueTask<bool> TryInsertGeofencePresenceAsync(
            GeofencePresence geofencePresence,
            CancellationToken cancellationToken = default);

        ValueTask<bool> TryUpdateGeofencePresenceAsync(
            GeofencePresence geofencePresence,
            GeofencePresence previousGeofencePresence,
            CancellationToken cancellationToken = default);

        ValueTask<GeofencePresence> DeleteGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default);
    }
}
