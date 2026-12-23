// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions
{
    internal partial class MapboxPlaceSuggestionService : IMapboxPlaceSuggestionService
    {
        private readonly IMapboxSuggestionBroker mapboxSuggestionBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxPlaceSuggestionService(
            IMapboxSuggestionBroker mapboxSuggestionBroker,
            ILoggingBroker loggingBroker)
        {
            this.mapboxSuggestionBroker = mapboxSuggestionBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<PlaceSuggestion>> RetrievePlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePlaceSuggestionRequestOnRetrieve(placeSuggestionRequest);

            List<MapboxSuggestion> mapboxSuggestions =
                await this.mapboxSuggestionBroker.GetSuggestionsAsync(
                    MapToMapboxSearch(placeSuggestionRequest),
                    cancellationToken);

            return mapboxSuggestions.Where(mapboxSuggestion => mapboxSuggestion.IsPlace)
                .Select(MapToPlaceSuggestion)
                    .ToList();
        }, cancellationToken);

        public ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePlaceSuggestionOnRetrieve(placeSuggestion);

            MapboxFeatureResponse mapboxFeatureResponse =
                await this.mapboxSuggestionBroker.GetFeaturesBySuggestionIdAsync(
                    placeSuggestion.Id,
                    cancellationToken);

            ValidateMapboxFeatureResponse(mapboxFeatureResponse);

            return MapboxFeatureMappings.MapToPlace(mapboxFeatureResponse.Features[0]);
        }, cancellationToken);
    }
}
