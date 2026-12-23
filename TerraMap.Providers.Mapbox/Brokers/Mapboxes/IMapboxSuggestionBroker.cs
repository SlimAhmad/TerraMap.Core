// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    // Suggestions come from Mapbox's Search SDK, which each phone package calls in its own way.
    internal interface IMapboxSuggestionBroker
    {
        ValueTask<List<MapboxSuggestion>> GetSuggestionsAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default);

        ValueTask<MapboxFeatureResponse> GetFeaturesBySuggestionIdAsync(
            string suggestionId,
            CancellationToken cancellationToken = default);
    }
}
