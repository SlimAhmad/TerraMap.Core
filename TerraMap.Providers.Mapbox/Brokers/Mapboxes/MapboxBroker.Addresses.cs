// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal sealed partial class MapboxBroker
    {
        public async ValueTask<MapboxFeatureResponse> GetAddressesAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl = "search/geocode/v6/forward"
                + $"?q={Uri.EscapeDataString(mapboxSearch.Query)}&autocomplete=false"
                + CreateParameter("bbox", mapboxSearch.BoundingBox)
                + CreateParameter("proximity", mapboxSearch.Proximity)
                + CreateParameter("country", mapboxSearch.CountryCodes)
                + CreateParameter("language", mapboxSearch.Language)
                + CreateParameter("limit", mapboxSearch.Limit.ToString(CultureInfo.InvariantCulture));

            return await GetAsync<MapboxFeatureResponse>(relativeUrl, cancellationToken);
        }

        public async ValueTask<MapboxFeatureResponse> GetAddressesByCoordinateAsync(
            double latitude,
            double longitude,
            string language,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl = "search/geocode/v6/reverse"
                + $"?longitude={longitude.ToString("0.#######", CultureInfo.InvariantCulture)}"
                + CreateParameter("latitude", latitude.ToString("0.#######", CultureInfo.InvariantCulture))
                + CreateParameter("language", language);

            return await GetAsync<MapboxFeatureResponse>(relativeUrl, cancellationToken);
        }
    }
}
