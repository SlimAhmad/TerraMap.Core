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

        public async ValueTask<GeofencePresence> RetrieveGeofencePresenceByVehicleIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            return await this.geofencePresenceBroker.SelectGeofencePresenceByVehicleIdAsync(vehicleId, cancellationToken);
        }
    }
}
