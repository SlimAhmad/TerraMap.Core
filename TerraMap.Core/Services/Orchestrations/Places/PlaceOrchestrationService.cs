// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;
using TerraMap.Abstractions.PlaceSuggestions;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Services.Foundations.Addresses;
using TerraMap.Core.Services.Foundations.Places;
using TerraMap.Core.Services.Foundations.PlaceSuggestions;

namespace TerraMap.Core.Services.Orchestrations.Places
{
    internal partial class PlaceOrchestrationService : IPlaceOrchestrationService
    {
        private readonly IAddressService addressService;
        private readonly IPlaceService placeService;
        private readonly IPlaceSuggestionService placeSuggestionService;
        private readonly ILoggingBroker loggingBroker;

        public PlaceOrchestrationService(
            IAddressService addressService,
            IPlaceService placeService,
            IPlaceSuggestionService placeSuggestionService,
            ILoggingBroker loggingBroker)
        {
            this.addressService = addressService;
            this.placeService = placeService;
            this.placeSuggestionService = placeSuggestionService;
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
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<Place> places =
                await this.placeService.RetrievePlacesAsync(placeRequest, cancellationToken);

            if (places.Count > 0)
            {
                return places;
            }

            AddressRequest addressRequest = MapToAddressRequest(placeRequest);

            List<Address> addresses =
                await this.addressService.RetrieveAddressesAsync(addressRequest, cancellationToken);

            return addresses.Select(MapToPlace).ToList();
        }, cancellationToken);

        public ValueTask<List<PlaceSuggestion>> RetrievePlaceSuggestionsAsync(
            PlaceSuggestionRequest placeSuggestionRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.placeSuggestionService.RetrievePlaceSuggestionsAsync(
                placeSuggestionRequest,
                cancellationToken);
        }, cancellationToken);

        public ValueTask<Place> RetrievePlaceAsync(
            PlaceSuggestion placeSuggestion,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.placeSuggestionService.RetrievePlaceAsync(placeSuggestion, cancellationToken);
        }, cancellationToken);

        private static AddressRequest MapToAddressRequest(PlaceRequest placeRequest)
        {
            return new AddressRequest
            {
                Query = placeRequest.Query,
                Bounds = placeRequest.Bounds,
                Language = placeRequest.Language,
                MaximumResultCount = placeRequest.MaximumResultCount
            };
        }

        private static Place MapToPlace(Address address)
        {
            return new Place
            {
                Name = address.Text,
                Coordinate = address.Coordinate,
                Address = address
            };
        }
    }
}
