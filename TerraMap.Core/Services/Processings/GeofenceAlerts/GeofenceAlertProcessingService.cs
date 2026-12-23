// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Brokers.Geometries;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences;
using TerraMap.Core.Services.Foundations.GeofencePresences;

namespace TerraMap.Core.Services.Processings.GeofenceAlerts
{
    internal partial class GeofenceAlertProcessingService : IGeofenceAlertProcessingService
    {
        private readonly IGeofencePresenceService geofencePresenceService;
        private readonly IGeometryBroker geometryBroker;
        private readonly ILoggingBroker loggingBroker;

        public GeofenceAlertProcessingService(
            IGeofencePresenceService geofencePresenceService,
            IGeometryBroker geometryBroker,
            ILoggingBroker loggingBroker)
        {
            this.geofencePresenceService = geofencePresenceService;
            this.geometryBroker = geometryBroker;
            this.loggingBroker = loggingBroker;
        }

        public async ValueTask<List<GeofenceAlert>> TrackVehicleLocationsAsync(
            GeofenceAlertRequest geofenceAlertRequest,
            CancellationToken cancellationToken = default)
        {
            var geofenceAlerts = new List<GeofenceAlert>();

            foreach (VehicleLocation vehicleLocation in geofenceAlertRequest.VehicleLocations)
            {
                geofenceAlerts.AddRange(await TrackVehicleLocationAsync(vehicleLocation, geofenceAlertRequest));
            }

            return geofenceAlerts;
        }

        private async ValueTask<List<GeofenceAlert>> TrackVehicleLocationAsync(
            VehicleLocation vehicleLocation,
            GeofenceAlertRequest geofenceAlertRequest)
        {
            GeofencePresence previousGeofencePresence =
                await this.geofencePresenceService.RetrieveGeofencePresenceByVehicleIdAsync(
                    vehicleLocation.VehicleId);

            List<string> previousGeofenceIds = previousGeofencePresence?.GeofenceIds ?? [];
            var currentGeofences = new List<Geofence>();

            foreach (Geofence geofence in geofenceAlertRequest.Geofences)
            {
                if (await this.geometryBroker.ContainsCoordinateAsync(
                    geofence.Area,
                    vehicleLocation.Location.Coordinate))
                {
                    currentGeofences.Add(geofence);
                }
            }

            var geofencePresence = new GeofencePresence
            {
                VehicleId = vehicleLocation.VehicleId,
                RecordedAt = vehicleLocation.Location.RecordedAt,
                GeofenceIds = currentGeofences.Select(geofence => geofence.Id).ToList()
            };

            await this.geofencePresenceService.TryModifyGeofencePresenceAsync(
                geofencePresence,
                previousGeofencePresence);

            return currentGeofences.Where(geofence => previousGeofenceIds.Contains(geofence.Id) is false)
                .Select(geofence => CreateGeofenceAlert(GeofenceAlertType.Entered, geofence, vehicleLocation))
                    .ToList();
        }

        private static GeofenceAlert CreateGeofenceAlert(
            GeofenceAlertType geofenceAlertType,
            Geofence geofence,
            VehicleLocation vehicleLocation)
        {
            return new GeofenceAlert
            {
                Type = geofenceAlertType,
                VehicleId = vehicleLocation.VehicleId,
                Geofence = geofence,
                Location = vehicleLocation.Location
            };
        }
    }
}
