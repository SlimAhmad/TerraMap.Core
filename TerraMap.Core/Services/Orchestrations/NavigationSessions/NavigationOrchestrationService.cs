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
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Processings.Locations;
using TerraMap.Core.Services.Processings.NavigationSessions;
using TerraMap.Core.Services.Processings.Routes;

namespace TerraMap.Core.Services.Orchestrations.NavigationSessions
{
    internal partial class NavigationOrchestrationService : INavigationOrchestrationService
    {
        private readonly ILocationProcessingService locationProcessingService;
        private readonly INavigationSessionProcessingService navigationSessionProcessingService;
        private readonly IRouteProcessingService routeProcessingService;
        private readonly ILoggingBroker loggingBroker;

        public NavigationOrchestrationService(
            ILocationProcessingService locationProcessingService,
            INavigationSessionProcessingService navigationSessionProcessingService,
            IRouteProcessingService routeProcessingService,
            ILoggingBroker loggingBroker)
        {
            this.locationProcessingService = locationProcessingService;
            this.navigationSessionProcessingService = navigationSessionProcessingService;
            this.routeProcessingService = routeProcessingService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Route> RetrieveNavigationRouteAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNavigationRequest(navigationRequest);

            Location location =
                await this.locationProcessingService.RetrieveLocationAsync(
                    new LocationRequest(),
                    cancellationToken);

            var routeRequest = new RouteRequest
            {
                Waypoints = [location.Coordinate, .. navigationRequest.Waypoints],
                Profile = navigationRequest.Profile,
                Vehicle = navigationRequest.Vehicle,
                Language = navigationRequest.Language
            };

            return await this.routeProcessingService.RetrieveFastestRouteAsync(
                routeRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationSessionProcessingService.StartNavigationSessionAsync(
                navigationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationSessionProcessingService.RetrieveNavigationProgressAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationSessionProcessingService.StopNavigationSessionAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);
    }
}
