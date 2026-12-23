// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions
{
    public class NullMapboxPlaceSuggestionException : Xeption
    {
        public NullMapboxPlaceSuggestionException(string message)
            : base(message)
        { }
    }
}
