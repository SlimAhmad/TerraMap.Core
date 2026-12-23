// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Foundations.Locations;

namespace TerraMap.Core.Services.Processings.Geofences
{
    internal partial class GeofenceProcessingService : IGeofenceProcessingService
    {
        private readonly ILocationService locationService;
        private readonly IGeometryBroker geometryBroker;
        private readonly ILoggingBroker loggingBroker;

        public GeofenceProcessingService(
            ILocationService locationService,
            IGeometryBroker geometryBroker,
            ILoggingBroker loggingBroker)
        {
            this.locationService = locationService;
            this.geometryBroker = geometryBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Geofence>> RetrieveGeofencesByLocationAsync(
            List<Geofence> geofences,
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
