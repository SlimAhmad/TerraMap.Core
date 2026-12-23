// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions
{
    internal partial class MapboxPlaceSuggestionService
    {
        private static MapboxSearch MapToMapboxSearch(PlaceSuggestionRequest placeSuggestionRequest)
        {
            return new MapboxSearch
            {
                Query = placeSuggestionRequest.Query,
                BoundingBox = MapboxFeatureMappings.MapToBoundingBox(placeSuggestionRequest.Bounds),
                Proximity = MapboxFeatureMappings.MapToProximity(placeSuggestionRequest.Center),
                Language = placeSuggestionRequest.Language,
                Limit = placeSuggestionRequest.MaximumResultCount
            };
        }

        private static PlaceSuggestion MapToPlaceSuggestion(MapboxSuggestion mapboxSuggestion)
        {
            return new PlaceSuggestion
            {
                Id = mapboxSuggestion.Id,
                Name = mapboxSuggestion.Name,
                Description = mapboxSuggestion.FullAddress ?? mapboxSuggestion.Description,
                Category = mapboxSuggestion.PoiCategory?.FirstOrDefault(),
                DistanceInMeters = mapboxSuggestion.Distance
            };
        }
    }
}
