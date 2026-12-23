// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Services.Processings.Routes;

namespace TerraMap.Core.Clients.Routes
{
    internal class RouteClient : IRouteClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public RouteClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<Route>> RetrieveRoutesAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(routeProcessingService =>
                routeProcessingService.RetrieveRoutesAsync(routeRequest, cancellationToken));
        }

        public ValueTask<Route> RetrieveFastestRouteAsync(
            RouteRequest routeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(routeProcessingService =>
                routeProcessingService.RetrieveFastestRouteAsync(routeRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IRouteProcessingService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IRouteProcessingService routeProcessingService =
                serviceScope.ServiceProvider.GetRequiredService<IRouteProcessingService>();

            return await returningFunction(routeProcessingService);
        }
    }
}
