// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions
{
    public class MapboxTripDependencyException : Xeption
    {
        public MapboxTripDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
