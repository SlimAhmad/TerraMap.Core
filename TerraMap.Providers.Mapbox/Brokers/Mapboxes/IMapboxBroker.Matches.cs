// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask<MapboxMatchResponse> GetMatchResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string timestamps,
            string radiuses,
            CancellationToken cancellationToken = default);
    }
}
