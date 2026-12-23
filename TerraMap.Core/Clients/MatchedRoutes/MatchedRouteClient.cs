// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Core.Services.Foundations.MatchedRoutes;

namespace TerraMap.Core.Clients.MatchedRoutes
{
    internal class MatchedRouteClient : IMatchedRouteClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public MatchedRouteClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<MatchedRoute>> RetrieveMatchedRoutesAsync(
            MatchedRouteRequest matchedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(matchedRouteService =>
                matchedRouteService.RetrieveMatchedRoutesAsync(matchedRouteRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IMatchedRouteService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IMatchedRouteService matchedRouteService =
                serviceScope.ServiceProvider.GetRequiredService<IMatchedRouteService>();

            return await returningFunction(matchedRouteService);
        }
    }
}
