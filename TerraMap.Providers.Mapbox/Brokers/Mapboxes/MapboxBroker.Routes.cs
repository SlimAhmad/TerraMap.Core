// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Globalization;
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
            RouteVehicle routeVehicle,
            CancellationToken cancellationToken = default)
        {
            string alternatives = isAlternativesIncluded ? "true" : "false";

            string relativeUrl =
                $"directions/v5/mapbox/{GetProfileName(routeProfile)}/{coordinates}" +
                    $"?overview=full&geometries=geojson&steps=true&alternatives={alternatives}" +
                    CreateParameter("language", language) +
                    CreateParameter("max_height", FormatMeasure(routeVehicle?.HeightInMeters)) +
                    CreateParameter("max_width", FormatMeasure(routeVehicle?.WidthInMeters)) +
                    CreateParameter("max_weight", FormatMeasure(routeVehicle?.WeightInTonnes));

            return await GetAsync<MapboxRouteResponse>(relativeUrl, cancellationToken);
        }

        private static string FormatMeasure(double? measure) =>
            measure?.ToString(CultureInfo.InvariantCulture);
    }
}
