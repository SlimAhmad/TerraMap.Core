// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;

namespace TerraMap.Core.Brokers.Navigations
{
    internal interface INavigationBroker
    {
        ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationProgress> GetNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);

        ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default);
    }
}
