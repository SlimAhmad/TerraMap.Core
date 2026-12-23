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
        public async ValueTask<MapboxMatchResponse> GetMatchResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string timestamps,
            string radiuses,
            CancellationToken cancellationToken = default)
        {
            string timestampsParameter = timestamps is null ? string.Empty : $"&timestamps={timestamps}";
            string radiusesParameter = radiuses is null ? string.Empty : $"&radiuses={radiuses}";

            string relativeUrl =
                $"matching/v5/mapbox/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson{timestampsParameter}{radiusesParameter}";

            return await GetAsync<MapboxMatchResponse>(relativeUrl, cancellationToken);
        }
    }
}
