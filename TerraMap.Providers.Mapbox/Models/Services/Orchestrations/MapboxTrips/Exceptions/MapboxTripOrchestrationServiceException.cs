// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Orchestrations.MapboxTrips.Exceptions
{
    public class MapboxTripOrchestrationServiceException : Xeption
    {
        public MapboxTripOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
