// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Foundations.Addresses;
using TerraMap.Core.Services.Foundations.Places;

namespace TerraMap.Core.Services.Orchestrations.Places
{
    internal partial class PlaceOrchestrationService : IPlaceOrchestrationService
    {
        private readonly IAddressService addressService;
        private readonly IPlaceService placeService;
        private readonly ILoggingBroker loggingBroker;

        public PlaceOrchestrationService(
            IAddressService addressService,
            IPlaceService placeService,
            ILoggingBroker loggingBroker)
        {
            this.addressService = addressService;
            this.placeService = placeService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.placeService.RetrievePlacesAsync(placeRequest, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.addressService.RetrieveAddressesAsync(addressRequest, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Place>> RetrievePlacesOrAddressesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
