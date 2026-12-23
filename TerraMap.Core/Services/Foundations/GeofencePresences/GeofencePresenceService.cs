// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Brokers.GeofencePresences;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Services.Foundations.GeofencePresences
{
    internal partial class GeofencePresenceService : IGeofencePresenceService
    {
        private readonly IGeofencePresenceBroker geofencePresenceBroker;
        private readonly ILoggingBroker loggingBroker;

        public GeofencePresenceService(
            IGeofencePresenceBroker geofencePresenceBroker,
            ILoggingBroker loggingBroker)
        {
            this.geofencePresenceBroker = geofencePresenceBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<GeofencePresence> RetrieveGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateVehicleId(vehicleId);

            return await this.geofencePresenceBroker.SelectGeofencePresenceByVehicleIdAsync(
                vehicleId,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<bool> TryModifyGeofencePresenceAsync(
            GeofencePresence geofencePresence,
            GeofencePresence previousGeofencePresence,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateGeofencePresence(geofencePresence);

            return previousGeofencePresence is null
                ? await this.geofencePresenceBroker.TryInsertGeofencePresenceAsync(geofencePresence, cancellationToken)
                : await this.geofencePresenceBroker.TryUpdateGeofencePresenceAsync(
                    geofencePresence,
                    previousGeofencePresence,
                    cancellationToken);
        }, cancellationToken);

        public ValueTask<GeofencePresence> RemoveGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateVehicleId(vehicleId);

            return await this.geofencePresenceBroker.DeleteGeofencePresenceByVehicleIdAsync(
                vehicleId,
                cancellationToken);
        }, cancellationToken);
    }
}
