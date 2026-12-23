// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Providers.Mapbox.Brokers.Loggings;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxAddresses
{
    internal partial class MapboxAddressService : IMapboxAddressService
    {
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public MapboxAddressService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateAddressRequestOnRetrieve(addressRequest);

            MapboxFeatureResponse mapboxFeatureResponse = addressRequest.Coordinate is null
                ? await this.mapboxBroker.GetAddressesAsync(
                    MapToMapboxSearch(addressRequest),
                    cancellationToken)
                : await this.mapboxBroker.GetAddressesByCoordinateAsync(
                    addressRequest.Coordinate.Latitude,
                    addressRequest.Coordinate.Longitude,
                    addressRequest.Language,
                    cancellationToken);

            ValidateMapboxFeatureResponse(mapboxFeatureResponse);

            // Mapbox's reverse search gives one result for each kind of area, whatever the limit is.
            return mapboxFeatureResponse.Features
                .Take(addressRequest.MaximumResultCount)
                    .Select(MapboxFeatureMappings.MapToAddress)
                        .ToList();
        }, cancellationToken);
    }
}
