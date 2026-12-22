// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Blazor.Models.Services.Orchestrations.Maps.Exceptions
{
    internal class MapOrchestrationServiceException : Xeption
    {
        public MapOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
