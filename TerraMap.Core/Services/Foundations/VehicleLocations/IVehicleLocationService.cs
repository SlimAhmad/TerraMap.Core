// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Core.Services.Foundations.VehicleLocations
{
    internal interface IVehicleLocationService
    {
        ValueTask<VehicleLocationUpdate> RetrieveVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default);
    }
}
