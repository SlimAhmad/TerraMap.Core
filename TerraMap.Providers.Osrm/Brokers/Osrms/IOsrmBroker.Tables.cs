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
        ValueTask<OsrmTableResponse> GetTableResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            string sources,
            string destinations,
            CancellationToken cancellationToken = default);
    }
}
