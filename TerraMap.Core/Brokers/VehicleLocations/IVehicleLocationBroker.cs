// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;

namespace TerraMap.Core.Brokers.VehicleLocations
{
    internal interface IVehicleLocationBroker
    {
        ValueTask<LocationCapabilities> GetVehicleLocationCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<VehicleLocationUpdate> GetVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default);
    }
}
