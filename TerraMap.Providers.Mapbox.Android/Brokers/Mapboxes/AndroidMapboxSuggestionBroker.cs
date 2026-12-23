// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Com.Mapbox.Search;
using Com.Mapbox.Search.Common;
using Com.Mapbox.Search.Result;
using TerraMap.Providers.Mapbox.Android.Models.Configurations;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed class AndroidMapboxSuggestionBroker : IMapboxSuggestionBroker
    {
        private readonly Lazy<ISearchEngine> searchEngine;
        private readonly TimeSpan timeout;
        private volatile Dictionary<string, SearchSuggestion> newestSuggestions;

        public AndroidMapboxSuggestionBroker(MapboxAndroidConfiguration mapboxAndroidConfiguration)
        {
            this.searchEngine = new Lazy<ISearchEngine>(AndroidMapboxBroker.CreateSearchEngine);
            this.timeout = mapboxAndroidConfiguration.Timeout;
            this.newestSuggestions = [];
        }

        public async ValueTask<List<MapboxSuggestion>> GetSuggestionsAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default)
        {
            var searchSuggestionsCallback = new SearchSuggestionsCallback();

            IList<SearchSuggestion> searchSuggestions = await MapboxCall.RunAsync(
                searchSuggestionsCallback.Answer,
                start: () => this.searchEngine.Value.Search(
                    mapboxSearch.Query,
                    CreateSearchOptions(mapboxSearch),
                    searchSuggestionsCallback).Cancel,
                this.timeout,
                cancellationToken);

            // Mapbox wants its own suggestion back to find the place, so only the newest ones are kept.
            this.newestSuggestions = searchSuggestions
                .DistinctBy(searchSuggestion => searchSuggestion.Id)
                    .ToDictionary(searchSuggestion => searchSuggestion.Id);

            return searchSuggestions.Select(MapboxSearchMappings.MapToMapboxSuggestion).ToList();
        }

        public async ValueTask<MapboxFeatureResponse> GetFeaturesBySuggestionIdAsync(
            string suggestionId,
            CancellationToken cancellationToken = default)
        {
            if (this.newestSuggestions.TryGetValue(suggestionId, out SearchSuggestion searchSuggestion) is false)
            {
                return new MapboxFeatureResponse
                {
                    Message = "The suggestion is no longer available. Search again and pick a new one."
                };
            }

            var searchSelectionCallback = new SearchSelectionCallback();

            IList<SearchResult> searchResults = await MapboxCall.RunAsync(
                searchSelectionCallback.Answer,
                start: () => this.searchEngine.Value.Select(
                    searchSuggestion,
                    searchSelectionCallback).Cancel,
                this.timeout,
                cancellationToken);

            return MapboxSearchMappings.MapToMapboxFeatureResponse(searchResults);
        }

        private static SearchOptions CreateSearchOptions(MapboxSearch mapboxSearch)
        {
            var builder = new SearchOptions.Builder();
            builder.Limit(mapboxSearch.Limit);

            if (mapboxSearch.BoundingBox is not null)
            {
                builder.BoundingBox(MapboxSearchMappings.MapToBoundingBox(mapboxSearch.BoundingBox));
            }

            if (mapboxSearch.Proximity is not null)
            {
                builder.Proximity(MapboxSearchMappings.MapToPoint(mapboxSearch.Proximity));
                builder.Origin(MapboxSearchMappings.MapToPoint(mapboxSearch.Proximity));
            }

            if (mapboxSearch.CountryCodes is not null)
            {
                builder.Countries(MapboxSearchMappings.MapToCountryCodes(mapboxSearch.CountryCodes));
            }

            if (mapboxSearch.Language is not null)
            {
                builder.Languages(new IsoLanguageCode(mapboxSearch.Language));
            }

            return builder.Build();
        }
    }
}
