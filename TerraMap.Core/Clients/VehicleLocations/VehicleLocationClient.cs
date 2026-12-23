// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Clients.VehicleLocations.Exceptions;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;
using TerraMap.Core.Services.Foundations.VehicleLocations;
using Xeptions;

namespace TerraMap.Core.Clients.VehicleLocations
{
    internal class VehicleLocationClient : IVehicleLocationClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public VehicleLocationClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
