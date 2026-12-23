// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Core.Services.Foundations.OptimizedRoutes;

namespace TerraMap.Core.Clients.OptimizedRoutes
{
    internal class OptimizedRouteClient : IOptimizedRouteClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public OptimizedRouteClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<OptimizedRoute> RetrieveOptimizedRouteAsync(
            OptimizedRouteRequest optimizedRouteRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(optimizedRouteService =>
                optimizedRouteService.RetrieveOptimizedRouteAsync(optimizedRouteRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IOptimizedRouteService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IOptimizedRouteService optimizedRouteService =
                serviceScope.ServiceProvider.GetRequiredService<IOptimizedRouteService>();

            return await returningFunction(optimizedRouteService);
        }
    }
}
