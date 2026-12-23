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
        public async ValueTask<MapboxTripResponse> GetTripResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isRoundTrip,
            string language,
            CancellationToken cancellationToken = default)
        {
            string end = isRoundTrip ? "roundtrip=true" : "roundtrip=false&destination=last";

            string relativeUrl =
                $"optimized-trips/v1/mapbox/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson&steps=true&source=first&{end}" +
                    CreateParameter("language", language);

            return await GetAsync<MapboxTripResponse>(relativeUrl, cancellationToken);
        }
    }
}
