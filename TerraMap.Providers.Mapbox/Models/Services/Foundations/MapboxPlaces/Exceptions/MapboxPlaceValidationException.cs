// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxPlaces.Exceptions
{
    internal class MapboxPlaceValidationException : Xeption
    {
        public MapboxPlaceValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
