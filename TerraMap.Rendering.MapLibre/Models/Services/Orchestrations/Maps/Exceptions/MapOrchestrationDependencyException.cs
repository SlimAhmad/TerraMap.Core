// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Orchestrations.Maps.Exceptions
{
    internal class MapOrchestrationDependencyException : Xeption
    {
        public MapOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
