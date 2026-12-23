// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Text.Json;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    // Mapbox's phone SDKs hand over a route as the JSON of its web API, with the paths encoded.
    internal static class MapboxRouteReader
    {
        private static readonly JsonSerializerOptions jsonSerializerOptions = CreateJsonSerializerOptions();

        internal static MapboxRoute ReadRoute(string routeJson) =>
            JsonSerializer.Deserialize<MapboxRoute>(routeJson, jsonSerializerOptions);

        private static JsonSerializerOptions CreateJsonSerializerOptions()
        {
            var jsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };

            jsonSerializerOptions.Converters.Add(new EncodedMapboxGeometryConverter());

            return jsonSerializerOptions;
        }
    }
}
