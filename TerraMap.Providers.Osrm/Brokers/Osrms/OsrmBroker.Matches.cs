// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;

namespace TerraMap.Providers.Osrm.Brokers.Osrms
{
    internal sealed partial class OsrmBroker
    {
        public async ValueTask<OsrmMatchResponse> GetMatchResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string timestamps,
            string radiuses,
            CancellationToken cancellationToken = default)
        {
            string timestampsParameter = timestamps is null ? string.Empty : $"&timestamps={timestamps}";
            string radiusesParameter = radiuses is null ? string.Empty : $"&radiuses={radiuses}";

            string relativeUrl =
                $"match/v1/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson{timestampsParameter}{radiusesParameter}";

            return await GetAsync<OsrmMatchResponse>(routeProfile, relativeUrl, cancellationToken);
        }
    }
}
