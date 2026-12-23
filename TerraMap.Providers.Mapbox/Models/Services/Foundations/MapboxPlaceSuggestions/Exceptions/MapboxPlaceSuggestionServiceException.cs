// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions
{
    internal class MapboxPlaceSuggestionServiceException : Xeption
    {
        public MapboxPlaceSuggestionServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
