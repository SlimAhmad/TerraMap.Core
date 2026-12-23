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
        public async ValueTask<MapboxRouteResponse> GetRouteResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isAlternativesIncluded,
            string language,
            CancellationToken cancellationToken = default)
        {
            string alternatives = isAlternativesIncluded ? "true" : "false";

            string relativeUrl =
                $"directions/v5/mapbox/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson&steps=true&alternatives={alternatives}" +
                    CreateParameter("language", language);

            return await GetAsync<MapboxRouteResponse>(relativeUrl, cancellationToken);
        }
    }
}
