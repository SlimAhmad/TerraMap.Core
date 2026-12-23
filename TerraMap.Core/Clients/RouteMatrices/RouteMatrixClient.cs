// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Core.Services.Foundations.RouteMatrices;

namespace TerraMap.Core.Clients.RouteMatrices
{
    internal class RouteMatrixClient : IRouteMatrixClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public RouteMatrixClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<RouteMatrix> RetrieveRouteMatrixAsync(
            RouteMatrixRequest routeMatrixRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(routeMatrixService =>
                routeMatrixService.RetrieveRouteMatrixAsync(routeMatrixRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IRouteMatrixService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IRouteMatrixService routeMatrixService =
                serviceScope.ServiceProvider.GetRequiredService<IRouteMatrixService>();

            return await returningFunction(routeMatrixService);
        }
    }
}
