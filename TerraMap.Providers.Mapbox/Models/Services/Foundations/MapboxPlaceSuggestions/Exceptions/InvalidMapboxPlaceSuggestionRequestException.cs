// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions
{
    public class InvalidMapboxPlaceSuggestionRequestException : Xeption
    {
        public InvalidMapboxPlaceSuggestionRequestException(string message)
            : base(message)
        { }
    }
}
