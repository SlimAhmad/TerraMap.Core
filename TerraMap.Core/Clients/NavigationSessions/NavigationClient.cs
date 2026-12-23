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
            throw new NotImplementedException();
        }

        public ValueTask<NavigationSession> StartNavigationSessionAsync(
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public ValueTask<NavigationSession> StartNavigationSessionToPlaceAsync(
            PlaceRequest placeRequest,
            NavigationRequest navigationRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public ValueTask<NavigationProgress> RetrieveNavigationProgressAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public ValueTask<NavigationSession> StopNavigationSessionAsync(
            Guid navigationSessionId,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
