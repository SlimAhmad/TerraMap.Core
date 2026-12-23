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
            throw new NotImplementedException();
        }
    }
}
