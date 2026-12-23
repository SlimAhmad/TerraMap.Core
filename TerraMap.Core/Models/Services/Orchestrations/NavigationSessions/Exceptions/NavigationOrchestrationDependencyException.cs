// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions
{
    internal class NavigationOrchestrationDependencyException : Xeption
    {
        public NavigationOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
