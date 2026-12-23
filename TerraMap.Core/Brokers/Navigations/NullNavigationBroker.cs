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
    /// <summary>
    /// Stands in for the navigation provider when the app didn't configure one.
    /// </summary>
    internal class NullNavigationBroker : INavigationBroker
    {
        public async ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("No navigation provider is registered.");
        }

        public async ValueTask<NavigationProgress> GetNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("No navigation provider is registered.");
        }

        public async ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("No navigation provider is registered.");
        }
    }
}
