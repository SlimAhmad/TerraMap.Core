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
            throw new NotImplementedException();
        }
    }
}
