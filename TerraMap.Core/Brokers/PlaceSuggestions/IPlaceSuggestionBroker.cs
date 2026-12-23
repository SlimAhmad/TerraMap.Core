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
    internal interface IPlaceSuggestionBroker
    {
        ValueTask<PlaceSuggestionCapabilities> GetPlaceSuggestionCapabilitiesAsync(
            CancellationToken cancellationToken = default);

        ValueTask<List<PlaceSuggestion>> GetPlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default);

        ValueTask<Place> GetPlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default);
    }
}
