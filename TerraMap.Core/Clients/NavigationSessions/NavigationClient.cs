// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Services.Coordinations.NavigationSessions;

namespace TerraMap.Core.Clients.NavigationSessions
{
    internal class NavigationClient : INavigationClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public NavigationClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<Route> RetrieveNavigationRouteAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.RetrieveNavigationRouteAsync(navigationRequest, cancellationToken));
        }

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.StartNavigationSessionAsync(navigationRequest, cancellationToken));
        }

        public ValueTask<NavigationSession> StartNavigationSessionToPlaceAsync(
            PlaceRequest placeRequest,
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.StartNavigationSessionToPlaceAsync(placeRequest, navigationRequest, cancellationToken));
        }

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.RetrieveNavigationProgressAsync(navigationSessionId, cancellationToken));
        }

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(navigationCoordinationService =>
                navigationCoordinationService.StopNavigationSessionAsync(navigationSessionId, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<INavigationCoordinationService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            INavigationCoordinationService navigationCoordinationService =
                serviceScope.ServiceProvider.GetRequiredService<INavigationCoordinationService>();

            return await returningFunction(navigationCoordinationService);
        }
    }
}
