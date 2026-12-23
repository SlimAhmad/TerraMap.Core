// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;

namespace TerraMap.Core.Services.Foundations.PlaceSuggestions
{
    internal interface IPlaceSuggestionService
    {
        ValueTask<List<PlaceSuggestion>> RetrievePlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default);

        ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default);
    }
}
