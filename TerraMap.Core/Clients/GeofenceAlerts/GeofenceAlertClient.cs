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
using TerraMap.Core.Services.Processings.GeofenceAlerts;

namespace TerraMap.Core.Clients.GeofenceAlerts
{
    internal class GeofenceAlertClient : IGeofenceAlertClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public GeofenceAlertClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<GeofenceAlert>> TrackVehicleLocationsAsync(
            GeofenceAlertRequest geofenceAlertRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceAlertProcessingService =>
                geofenceAlertProcessingService.TrackVehicleLocationsAsync(
                    geofenceAlertRequest,
                    cancellationToken));
        }

        public ValueTask<List<string>> RemoveVehicleByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(geofenceAlertProcessingService =>
                geofenceAlertProcessingService.RemoveVehicleByIdAsync(vehicleId, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(
            Func<IGeofenceAlertProcessingService, ValueTask<T>> returningFunction)
        {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                IGeofenceAlertProcessingService geofenceAlertProcessingService =
                    serviceScope.ServiceProvider.GetRequiredService<IGeofenceAlertProcessingService>();

                return await returningFunction(geofenceAlertProcessingService);
        }
    }
}
