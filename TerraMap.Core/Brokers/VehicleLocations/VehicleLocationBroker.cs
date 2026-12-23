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
    internal class VehicleLocationBroker : IVehicleLocationBroker
    {
        private readonly IVehicleLocationProvider vehicleLocationProvider;

        public VehicleLocationBroker(IVehicleLocationProvider vehicleLocationProvider = null) =>
            this.vehicleLocationProvider = vehicleLocationProvider;

        public async ValueTask<LocationCapabilities> GetVehicleLocationCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.vehicleLocationProvider?.Capabilities;
        }

        public async ValueTask<VehicleLocationUpdate> GetVehicleLocationsAsync(
            VehicleLocationRequest vehicleLocationRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.vehicleLocationProvider.GetVehicleLocationsAsync(
                vehicleLocationRequest,
                cancellationToken);
        }
    }
}
