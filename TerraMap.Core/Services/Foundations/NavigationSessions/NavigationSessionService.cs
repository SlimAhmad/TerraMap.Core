// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Navigations;

namespace TerraMap.Core.Services.Foundations.NavigationSessions
{
    internal partial class NavigationSessionService : INavigationSessionService
    {
        private readonly INavigationBroker navigationBroker;
        private readonly ILoggingBroker loggingBroker;

        public NavigationSessionService(INavigationBroker navigationBroker, ILoggingBroker loggingBroker)
        {
            this.navigationBroker = navigationBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNavigationRequestOnStart(navigationRequest);


            return await this.navigationBroker.StartNavigationSessionAsync(
                navigationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNavigationSessionId(navigationSessionId);

            return await this.navigationBroker.GetNavigationProgressAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNavigationSessionId(navigationSessionId);

            return await this.navigationBroker.StopNavigationSessionAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);
    }
}
