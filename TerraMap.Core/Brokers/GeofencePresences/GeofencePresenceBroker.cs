// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Brokers.GeofencePresences
{
    internal class GeofencePresenceBroker : IGeofencePresenceBroker
    {
        private readonly ConcurrentDictionary<string, GeofencePresence> geofencePresences =
            new ConcurrentDictionary<string, GeofencePresence>();

        public async ValueTask<GeofencePresence> SelectGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            return this.geofencePresences.GetValueOrDefault(vehicleId);
        }

        public async ValueTask<bool> TryInsertGeofencePresenceAsync(
            GeofencePresence geofencePresence,
            CancellationToken cancellationToken = default)
        {
            return this.geofencePresences.TryAdd(geofencePresence.VehicleId, geofencePresence);
        }

        public async ValueTask<bool> TryUpdateGeofencePresenceAsync(
            GeofencePresence geofencePresence,
            GeofencePresence previousGeofencePresence,
            CancellationToken cancellationToken = default)
        {
            return this.geofencePresences.TryUpdate(
                key: geofencePresence.VehicleId,
                newValue: geofencePresence,
                comparisonValue: previousGeofencePresence);
        }

        public async ValueTask<GeofencePresence> DeleteGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            this.geofencePresences.TryRemove(vehicleId, out GeofencePresence geofencePresence);

            return geofencePresence;
        }
    }
}
