// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Orchestrations.Routes.Exceptions
{
    internal class RouteOrchestrationDependencyException : Xeption
    {
        public RouteOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
