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
using TerraMap.Core.Services.Foundations.NavigationSessions;

namespace TerraMap.Core.Services.Processings.NavigationSessions
{
    internal partial class NavigationSessionProcessingService : INavigationSessionProcessingService
    {
        private readonly INavigationSessionService navigationSessionService;
        private readonly ILoggingBroker loggingBroker;

        public NavigationSessionProcessingService(
            INavigationSessionService navigationSessionService,
            ILoggingBroker loggingBroker)
        {
            this.navigationSessionService = navigationSessionService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationSessionService.StartNavigationSessionAsync(
                navigationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            NavigationProgress navigationProgress =
                await this.navigationSessionService.RetrieveNavigationProgressAsync(
                    navigationSessionId,
                    cancellationToken);

            if (navigationProgress.Status is NavigationStatus.Arrived)
            {
                await this.navigationSessionService.StopNavigationSessionAsync(
                    navigationSessionId,
                    cancellationToken);
            }

            return navigationProgress;
        }, cancellationToken);

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationSessionService.StopNavigationSessionAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);
    }
}
