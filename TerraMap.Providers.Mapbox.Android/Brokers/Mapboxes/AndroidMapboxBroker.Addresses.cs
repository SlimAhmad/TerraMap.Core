// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Geojson;
using Com.Mapbox.Search;
using Com.Mapbox.Search.Common;
using Com.Mapbox.Search.Result;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed partial class AndroidMapboxBroker
    {
        private static readonly string[] addressTypes =
        [
            "address",
            "street",
            "neighborhood",
            "locality",
            "place",
            "district",
            "postcode",
            "region",
            "country"
        ];

        public async ValueTask<MapboxFeatureResponse> GetAddressesAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default) =>
            await GetFeaturesAsync(mapboxSearch, addressTypes, cancellationToken);

        public async ValueTask<MapboxFeatureResponse> GetAddressesByCoordinateAsync(
            double latitude,
            double longitude,
            string language,
            CancellationToken cancellationToken = default)
        {
            var searchResultsCallback = new SearchResultsCallback();
            var builder = new ReverseGeoOptions.Builder(Point.FromLngLat(longitude, latitude));
            builder.NewTypes(addressTypes);

            if (language is not null)
            {
                builder.Languages(new IsoLanguageCode(language));
            }

            IList<SearchResult> searchResults = await MapboxCall.RunAsync(
                searchResultsCallback.Answer,
                start: () => this.searchEngine.Value.Search(builder.Build(), searchResultsCallback).Cancel,
                this.timeout,
                cancellationToken);

            return MapboxSearchMappings.MapToMapboxFeatureResponse(searchResults);
        }

        private async ValueTask<MapboxFeatureResponse> GetFeaturesAsync(
            MapboxSearch mapboxSearch,
            string[] types,
            CancellationToken cancellationToken)
        {
            var searchResultsCallback = new SearchResultsCallback();

            IList<SearchResult> searchResults = await MapboxCall.RunAsync(
                searchResultsCallback.Answer,
                start: () => this.searchEngine.Value.Forward(
                    mapboxSearch.Query,
                    CreateForwardSearchOptions(mapboxSearch, types),
                    searchResultsCallback).Cancel,
                this.timeout,
                cancellationToken);

            return MapboxSearchMappings.MapToMapboxFeatureResponse(searchResults);
        }

        private static ForwardSearchOptions CreateForwardSearchOptions(
            MapboxSearch mapboxSearch,
            string[] types)
        {
            var builder = new ForwardSearchOptions.Builder();
            builder.NewTypes(types);
            builder.Limit(mapboxSearch.Limit);

            if (mapboxSearch.BoundingBox is not null)
            {
                builder.BoundingBox(MapboxSearchMappings.MapToBoundingBox(mapboxSearch.BoundingBox));
            }

            if (mapboxSearch.Proximity is not null)
            {
                builder.Proximity(MapboxSearchMappings.MapToPoint(mapboxSearch.Proximity));
            }

            if (mapboxSearch.CountryCodes is not null)
            {
                builder.Countries(MapboxSearchMappings.MapToCountryCodes(mapboxSearch.CountryCodes));
            }

            if (mapboxSearch.Language is not null)
            {
                builder.Language(new IsoLanguageCode(mapboxSearch.Language));
            }

            return builder.Build();
        }
    }
}
