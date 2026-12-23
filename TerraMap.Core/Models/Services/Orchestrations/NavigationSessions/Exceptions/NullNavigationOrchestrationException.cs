// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions
{
    public class NullNavigationOrchestrationException : Xeption
    {
        public NullNavigationOrchestrationException(string message)
            : base(message)
        { }
    }
}
