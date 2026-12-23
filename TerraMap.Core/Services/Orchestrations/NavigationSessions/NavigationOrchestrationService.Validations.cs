// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Core.Models.Services.Orchestrations.NavigationSessions.Exceptions;

namespace TerraMap.Core.Services.Orchestrations.NavigationSessions
{
    internal partial class NavigationOrchestrationService
    {
        private static void ValidateNavigationRequest(NavigationRequest navigationRequest)
        {
            if (navigationRequest?.Waypoints is null)
            {
                throw new NullNavigationOrchestrationException(
                    message: "Navigation request with waypoints is required.");
            }
        }
    }
}
