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
using TerraMap.Abstractions.Geometries;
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

        // Once a vehicle's new geofences are stored, its alerts can't be found again. So a request that
        // has started isn't cancelled halfway.
        public ValueTask<List<GeofenceAlert>> TrackVehicleLocationsAsync(
            GeofenceAlertRequest geofenceAlertRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateGeofenceAlertRequest(geofenceAlertRequest);
            var geofenceAlerts = new List<GeofenceAlert>();

            IEnumerable<VehicleLocation> orderedVehicleLocations =
                geofenceAlertRequest.VehicleLocations.OrderBy(vehicleLocation =>
                    vehicleLocation.Location.RecordedAt);

            foreach (VehicleLocation vehicleLocation in orderedVehicleLocations)
            {
                geofenceAlerts.AddRange(await TrackVehicleLocationAsync(vehicleLocation, geofenceAlertRequest));
            }

            return geofenceAlerts;
        }, cancellationToken);

        public ValueTask<List<string>> RemoveVehicleByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            GeofencePresence geofencePresence =
                await this.geofencePresenceService.RemoveGeofencePresenceByVehicleIdAsync(
                    vehicleId,
                    cancellationToken);

            return geofencePresence?.GeofenceIds ?? [];
        }, cancellationToken);

        private async ValueTask<List<GeofenceAlert>> TrackVehicleLocationAsync(
            VehicleLocation vehicleLocation,
            GeofenceAlertRequest geofenceAlertRequest)
        {
            GeofencePresence previousGeofencePresence;
            GeofencePresence geofencePresence;

            do
            {
                previousGeofencePresence =
                    await this.geofencePresenceService.RetrieveGeofencePresenceByVehicleIdAsync(
                        vehicleLocation.VehicleId);

                if (previousGeofencePresence?.RecordedAt >= vehicleLocation.Location.RecordedAt)
                {
                    return [];
                }

                geofencePresence = new GeofencePresence
                {
                    VehicleId = vehicleLocation.VehicleId,
                    RecordedAt = vehicleLocation.Location.RecordedAt,

                    GeofenceIds = await GetGeofenceIdsAsync(
                        vehicleLocation,
                        geofenceAlertRequest,
                        previousGeofenceIds: previousGeofencePresence?.GeofenceIds ?? [])
                };
            }
            while (await this.geofencePresenceService.TryModifyGeofencePresenceAsync(
                geofencePresence,
                previousGeofencePresence) is false);

            return CreateGeofenceAlerts(
                vehicleLocation,
                geofenceAlertRequest.Geofences,
                previousGeofenceIds: previousGeofencePresence?.GeofenceIds ?? [],
                geofencePresence.GeofenceIds);
        }

        private async ValueTask<List<string>> GetGeofenceIdsAsync(
            VehicleLocation vehicleLocation,
            GeofenceAlertRequest geofenceAlertRequest,
            List<string> previousGeofenceIds)
        {
            var geofenceIds = new List<string>();

            foreach (Geofence geofence in geofenceAlertRequest.Geofences)
            {
                double marginInMeters = previousGeofenceIds.Contains(geofence.Id)
                    ? geofenceAlertRequest.LeaveMarginInMeters
                    : 0;

                if (await IsAtCoordinateAsync(geofence, vehicleLocation.Location.Coordinate, marginInMeters))
                {
                    geofenceIds.Add(geofence.Id);
                }
            }

            return geofenceIds;
        }

        private async ValueTask<bool> IsAtCoordinateAsync(
            Geofence geofence,
            Coordinate coordinate,
            double marginInMeters)
        {
            if (geofence.Area is null)
            {
                double distanceInMeters =
                    await this.geometryBroker.GetDistanceInMetersAsync(geofence.Center, coordinate);

                return distanceInMeters <= geofence.RadiusInMeters + marginInMeters;
            }

            if (marginInMeters > 0)
            {
                double distanceInMeters =
                    await this.geometryBroker.GetDistanceToPolygonInMetersAsync(geofence.Area, coordinate);

                return distanceInMeters <= marginInMeters;
            }

            return await this.geometryBroker.ContainsCoordinateAsync(geofence.Area, coordinate);
        }

        private static List<GeofenceAlert> CreateGeofenceAlerts(
            VehicleLocation vehicleLocation,
            List<Geofence> geofences,
            List<string> previousGeofenceIds,
            List<string> geofenceIds)
        {
            IEnumerable<Geofence> leftGeofences = geofences.Where(geofence =>
                previousGeofenceIds.Contains(geofence.Id) && geofenceIds.Contains(geofence.Id) is false);

            IEnumerable<Geofence> enteredGeofences = geofences.Where(geofence =>
                geofenceIds.Contains(geofence.Id) && previousGeofenceIds.Contains(geofence.Id) is false);

            return
            [
                .. leftGeofences.Select(geofence =>
                    CreateGeofenceAlert(GeofenceAlertType.Left, geofence, vehicleLocation)),

                .. enteredGeofences.Select(geofence =>
                    CreateGeofenceAlert(GeofenceAlertType.Entered, geofence, vehicleLocation))
            ];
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
