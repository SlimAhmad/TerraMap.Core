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
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateGeofences(geofences);

            Location location =
                await this.locationService.RetrieveLocationAsync(locationRequest, cancellationToken);

            return await GetGeofencesAtCoordinateAsync(geofences, location.Coordinate);
        }, cancellationToken);

        public ValueTask<List<Geofence>> RetrieveGeofencesByCoordinateAsync(
            List<Geofence> geofences,
            Coordinate coordinate,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateGeofencesOnRetrieve(geofences, coordinate);

            return await GetGeofencesAtCoordinateAsync(geofences, coordinate);
        }, cancellationToken);

        private async ValueTask<List<Geofence>> GetGeofencesAtCoordinateAsync(
            List<Geofence> geofences,
            Coordinate coordinate)
        {
            var geofencesAtCoordinate = new List<Geofence>();

            foreach (Geofence geofence in geofences)
            {
                if (await IsAtCoordinateAsync(geofence, coordinate))
                {
                    geofencesAtCoordinate.Add(geofence);
                }
            }

            return geofencesAtCoordinate;
        }

        private async ValueTask<bool> IsAtCoordinateAsync(Geofence geofence, Coordinate coordinate)
        {
            if (geofence.Area is not null)
            {
                return await this.geometryBroker.ContainsCoordinateAsync(geofence.Area, coordinate);
            }

            double distanceInMeters =
                await this.geometryBroker.GetDistanceInMetersAsync(geofence.Center, coordinate);

            return distanceInMeters <= geofence.RadiusInMeters;
        }
    }
}
