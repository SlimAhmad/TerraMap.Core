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
            CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        public ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }
    }
}