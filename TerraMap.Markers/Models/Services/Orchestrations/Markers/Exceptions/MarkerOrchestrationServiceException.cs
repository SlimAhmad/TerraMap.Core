// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions
{
    internal class MarkerOrchestrationServiceException : Xeption
    {
        public MarkerOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
