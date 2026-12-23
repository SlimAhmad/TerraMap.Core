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
    internal partial interface IOsrmBroker
    {
        ValueTask<OsrmMatchResponse> GetMatchResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string timestamps,
            string radiuses,
            CancellationToken cancellationToken = default);
    }
}
