// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Orchestrations.Maps.Exceptions
{
    internal class MapOrchestrationDependencyValidationException : Xeption
    {
        public MapOrchestrationDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
