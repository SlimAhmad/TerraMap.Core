// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions
{
    public class RejectedMapboxPlaceSuggestionException : Xeption
    {
        public RejectedMapboxPlaceSuggestionException(string message)
            : base(message)
        { }
    }
}
