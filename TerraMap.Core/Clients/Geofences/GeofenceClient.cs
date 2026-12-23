// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Geofences;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Services.Processings.Geofences;

namespace TerraMap.Core.Clients.Geofences
{
    internal class GeofenceClient : IGeofenceClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public GeofenceClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<Geofence>> RetrieveGeofencesByLocationAsync(
            List<Geofence> geofences,
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceProcessingService =>
                geofenceProcessingService.RetrieveGeofencesByLocationAsync(geofences, locationRequest, cancellationToken));
        }

        public ValueTask<List<Geofence>> RetrieveGeofencesByCoordinateAsync(
            List<Geofence> geofences,
            Coordinate coordinate,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceProcessingService =>
                geofenceProcessingService.RetrieveGeofencesByCoordinateAsync(geofences, coordinate, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IGeofenceProcessingService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IGeofenceProcessingService geofenceProcessingService =
                serviceScope.ServiceProvider.GetRequiredService<IGeofenceProcessingService>();

            return await returningFunction(geofenceProcessingService);
        }
    }
}
