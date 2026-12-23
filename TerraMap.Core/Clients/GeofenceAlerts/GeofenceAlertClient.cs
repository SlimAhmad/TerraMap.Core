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
            throw new NotImplementedException();
        }

        public ValueTask<List<string>> RemoveVehicleByIdAsync(
            string vehicleId,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
