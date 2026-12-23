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
        public async ValueTask<OsrmTableResponse> GetTableResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string sources,
            string destinations,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl =
                $"table/v1/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?sources={sources}&destinations={destinations}&annotations=duration,distance";

            return await GetAsync<OsrmTableResponse>(routeProfile, relativeUrl, cancellationToken);
        }
    }
}
