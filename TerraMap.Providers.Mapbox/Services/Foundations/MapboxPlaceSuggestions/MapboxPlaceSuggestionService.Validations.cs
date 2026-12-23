// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaceSuggestions
{
    internal partial class MapboxPlaceSuggestionService
    {
        private static void ValidatePlaceSuggestionRequestIsNotNull(
            PlaceSuggestionRequest placeSuggestionRequest)
        {
            if (placeSuggestionRequest is null)
            {
                throw new NullMapboxPlaceSuggestionRequestException(
                    message: "Mapbox place suggestion request is null.");
            }
        }
    }
}