// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions
{
    public class MapboxTripOrchestrationDependencyException : Xeption
    {
        public MapboxTripOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
