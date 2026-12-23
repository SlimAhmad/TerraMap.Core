// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Orchestrations.Markers.Exceptions
{
    internal class MarkerOrchestrationDependencyException : Xeption
    {
        public MarkerOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
