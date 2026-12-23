// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Locations;
using TerraMap.Core.Services.Processings.Locations;

namespace TerraMap.Core.Clients.Locations
{
    internal class LocationClient : ILocationClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public LocationClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<Location> RetrieveLocationAsync(
            LocationRequest locationRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(locationProcessingService =>
                locationProcessingService.RetrieveLocationAsync(locationRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<ILocationProcessingService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            ILocationProcessingService locationProcessingService =
                serviceScope.ServiceProvider.GetRequiredService<ILocationProcessingService>();

            return await returningFunction(locationProcessingService);
        }
    }
}
