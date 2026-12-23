// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions
{
    internal class NavigationOrchestrationServiceException : Xeption
    {
        public NavigationOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
