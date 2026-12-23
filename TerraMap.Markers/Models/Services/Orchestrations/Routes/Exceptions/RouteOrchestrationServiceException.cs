// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions
{
    internal class RouteOrchestrationServiceException : Xeption
    {
        public RouteOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
