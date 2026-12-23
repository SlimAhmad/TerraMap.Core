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
        public async ValueTask<OsrmRouteResponse> GetRouteResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isAlternativesIncluded,
            CancellationToken cancellationToken = default)
        {
            string alternatives = isAlternativesIncluded ? "true" : "false";

            string relativeUrl =
                $"route/v1/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson&steps=true&alternatives={alternatives}";

            return await GetAsync<OsrmRouteResponse>(routeProfile, relativeUrl, cancellationToken);
        }
    }
}
