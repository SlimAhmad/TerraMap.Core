// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions
{
    public class MapboxTripDependencyValidationException : Xeption
    {
        public MapboxTripDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
