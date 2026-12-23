// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimAddresses
{
    internal partial class NominatimAddressService : INominatimAddressService
    {
        private readonly INominatimBroker nominatimBroker;
        private readonly ILoggingBroker loggingBroker;

        public NominatimAddressService(INominatimBroker nominatimBroker, ILoggingBroker loggingBroker)
        {
            this.nominatimBroker = nominatimBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateAddressRequestOnRetrieve(addressRequest);

            List<NominatimPlace> nominatimPlaces = addressRequest.Coordinate is null
                ? await GetPlacesByQueryAsync(addressRequest, cancellationToken)
                : await GetPlacesByCoordinateAsync(addressRequest, cancellationToken);

            return nominatimPlaces.Select(MapToAddress).ToList();
        }, cancellationToken);

        private async ValueTask<List<NominatimPlace>> GetPlacesByQueryAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken)
        {
            NominatimSearch nominatimSearch = MapToNominatimSearch(addressRequest);

            return await this.nominatimBroker.GetPlacesAsync(nominatimSearch, cancellationToken);
        }

        // Nominatim answers with an error instead of a place when nothing is at the coordinate.
        private async ValueTask<List<NominatimPlace>> GetPlacesByCoordinateAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken)
        {
            NominatimPlace nominatimPlace =
                await this.nominatimBroker.GetPlaceByCoordinateAsync(
                    addressRequest.Coordinate.Latitude,
                    addressRequest.Coordinate.Longitude,
                    addressRequest.Language,
                    cancellationToken);

            return nominatimPlace.Error is null ? [nominatimPlace] : [];
        }
    }
}
