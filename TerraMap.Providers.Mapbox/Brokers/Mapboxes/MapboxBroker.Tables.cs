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
    internal sealed partial class MapboxBroker
    {
        public async ValueTask<MapboxTableResponse> GetTableResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string sources,
            string destinations,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl =
                $"directions-matrix/v1/mapbox/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?sources={sources}&destinations={destinations}&annotations=duration,distance";

            return await GetAsync<MapboxTableResponse>(relativeUrl, cancellationToken);
        }
    }
}
