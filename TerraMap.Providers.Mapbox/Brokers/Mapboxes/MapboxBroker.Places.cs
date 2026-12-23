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
        public async ValueTask<MapboxFeatureResponse> GetPlacesAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default)
        {
            string relativeUrl = "search/searchbox/v1/forward"
                + $"?q={Uri.EscapeDataString(mapboxSearch.Query)}&types=poi"
                + CreateParameter("bbox", mapboxSearch.BoundingBox)
                + CreateParameter("proximity", mapboxSearch.Proximity)
                + CreateParameter("country", mapboxSearch.CountryCodes)
                + CreateParameter("language", mapboxSearch.Language)
                + CreateParameter("limit", mapboxSearch.Limit.ToString(CultureInfo.InvariantCulture));

            return await GetAsync<MapboxFeatureResponse>(relativeUrl, cancellationToken);
        }
    }
}
