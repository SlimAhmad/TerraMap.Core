// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;

namespace TerraMap.Core.Brokers.PlaceSuggestions
{
    internal class PlaceSuggestionBroker : IPlaceSuggestionBroker
    {
        private readonly IPlaceSuggestionProvider placeSuggestionProvider;

        public PlaceSuggestionBroker(IPlaceSuggestionProvider placeSuggestionProvider = null) =>
            this.placeSuggestionProvider = placeSuggestionProvider;

        public async ValueTask<PlaceSuggestionCapabilities> GetPlaceSuggestionCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.placeSuggestionProvider?.Capabilities;
        }

        public async ValueTask<List<PlaceSuggestion>> GetPlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.placeSuggestionProvider.GetPlaceSuggestionsAsync(
                placeSuggestionRequest,
                cancellationToken);
        }

        public async ValueTask<Place> GetPlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default)
        {
            return await this.placeSuggestionProvider.GetPlaceAsync(placeSuggestion, cancellationToken);
        }
    }
}
