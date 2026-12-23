// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Services.Orchestrations.Places;

namespace TerraMap.Core.Clients.Places
{
    internal class PlaceClient : IPlaceClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public PlaceClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrievePlacesAsync(placeRequest, cancellationToken));
        }

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrieveAddressesAsync(addressRequest, cancellationToken));
        }

        public ValueTask<List<Place>> RetrievePlacesOrAddressesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            return TryCatchAsync(placeOrchestrationService =>
                placeOrchestrationService.RetrievePlacesOrAddressesAsync(placeRequest, cancellationToken));
        }

        private async ValueTask<T> TryCatchAsync<T>(Func<IPlaceOrchestrationService, ValueTask<T>> returningFunction)
        {
            await using AsyncServiceScope serviceScope =
                this.serviceScopeFactory.CreateAsyncScope();

            IPlaceOrchestrationService placeOrchestrationService =
                serviceScope.ServiceProvider.GetRequiredService<IPlaceOrchestrationService>();

            return await returningFunction(placeOrchestrationService);
        }
    }
}
