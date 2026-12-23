// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.RouteLayers.Exceptions
{
    internal class RouteLayerDependencyValidationException : Xeption
    {
        public RouteLayerDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
