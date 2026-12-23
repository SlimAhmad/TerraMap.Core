// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Navigation.Brokers.Locations
{
    internal class LocationBroker : ILocationBroker
    {
        private readonly ILocationProvider locationProvider;

        public LocationBroker(ILocationProvider locationProvider = null) =>
            this.locationProvider = locationProvider;

        public async ValueTask<LocationCapabilities> GetLocationCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.locationProvider?.Capabilities;
        }

        public async ValueTask<Location> GetLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.locationProvider.GetLocationAsync(locationRequest, cancellationToken);
        }
    }
}
