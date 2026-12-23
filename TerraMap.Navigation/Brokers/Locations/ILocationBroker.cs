// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;

namespace TerraMap.Navigation.Brokers.Locations
{
    internal interface ILocationBroker
    {
        ValueTask<LocationCapabilities> GetLocationCapabilitiesAsync(CancellationToken cancellationToken = default);

        ValueTask<Location> GetLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default);
    }
}
