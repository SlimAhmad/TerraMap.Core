// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Models.Services.Foundations.PlaceSuggestions.Exceptions;

namespace TerraMap.Core.Services.Foundations.PlaceSuggestions
{
    internal partial class PlaceSuggestionService
    {
        private static void ValidatePlaceSuggestionRequestIsNotNull(PlaceSuggestionRequest placeSuggestionRequest)
        {
            if (placeSuggestionRequest is null)
            {
                throw new NullPlaceSuggestionRequestException(message: "Place suggestion request is null.");
            }
        }
    }
}
