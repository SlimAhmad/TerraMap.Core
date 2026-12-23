// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaceSuggestions.Exceptions
{
    internal class MapboxPlaceSuggestionDependencyException : Xeption
    {
        public MapboxPlaceSuggestionDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
