// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Orchestrations.NavigationSessions;
using TerraMap.Core.Services.Orchestrations.Places;

namespace TerraMap.Core.Services.Coordinations.NavigationSessions
{
    internal partial class NavigationCoordinationService : INavigationCoordinationService
    {
        private readonly INavigationOrchestrationService navigationOrchestrationService;
        private readonly IPlaceOrchestrationService placeOrchestrationService;
        private readonly ILoggingBroker loggingBroker;

        public NavigationCoordinationService(
            INavigationOrchestrationService navigationOrchestrationService,
            IPlaceOrchestrationService placeOrchestrationService,
            ILoggingBroker loggingBroker)
        {
            this.navigationOrchestrationService = navigationOrchestrationService;
            this.placeOrchestrationService = placeOrchestrationService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<NavigationSession> StartNavigationSessionToPlaceAsync(
            PlaceRequest placeRequest,
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNavigationRequestIsNotNull(navigationRequest);

            List<Place> places =
                await this.placeOrchestrationService.RetrievePlacesOrAddressesAsync(
                    placeRequest,
                    cancellationToken);

            ValidatePlaceExists(places);

            var placeNavigationRequest = new NavigationRequest
            {
                Waypoints = [.. navigationRequest.Waypoints ?? [], places[0].Coordinate],
                Profile = navigationRequest.Profile,
                Language = navigationRequest.Language
            };

            return await this.navigationOrchestrationService.StartNavigationSessionAsync(
                placeNavigationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<Route> RetrieveNavigationRouteAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationOrchestrationService.RetrieveNavigationRouteAsync(
                navigationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationOrchestrationService.StartNavigationSessionAsync(
                navigationRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationOrchestrationService.RetrieveNavigationProgressAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.navigationOrchestrationService.StopNavigationSessionAsync(
                navigationSessionId,
                cancellationToken);
        }, cancellationToken);
    }
}
