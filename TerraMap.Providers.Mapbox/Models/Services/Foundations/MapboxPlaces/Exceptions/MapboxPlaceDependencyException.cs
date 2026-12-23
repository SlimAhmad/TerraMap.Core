// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions
{
    internal class MapboxPlaceDependencyException : Xeption
    {
        public MapboxPlaceDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
