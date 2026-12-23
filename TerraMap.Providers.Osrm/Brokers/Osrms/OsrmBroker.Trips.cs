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
        public async ValueTask<OsrmTripResponse> GetTripResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isRoundTrip,
            CancellationToken cancellationToken = default)
        {
            string end = isRoundTrip ? "roundtrip=true" : "roundtrip=false&destination=last";

            string relativeUrl =
                $"trip/v1/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson&steps=true&source=first&{end}";

            return await GetAsync<OsrmTripResponse>(routeProfile, relativeUrl, cancellationToken);
        }
    }
}
