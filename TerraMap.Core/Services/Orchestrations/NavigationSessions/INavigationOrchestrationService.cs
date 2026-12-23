// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Routes;

namespace TerraMap.Core.Services.Orchestrations.NavigationSessions
{
    internal interface INavigationOrchestrationService
    {
        ValueTask<Route> RetrieveNavigationRouteAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);
    }
}
