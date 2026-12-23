// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Services.Foundations.NominatimPlaces
{
    internal partial class NominatimPlaceService : INominatimPlaceService
    {
        private readonly INominatimBroker nominatimBroker;
        private readonly ILoggingBroker loggingBroker;

        public NominatimPlaceService(INominatimBroker nominatimBroker, ILoggingBroker loggingBroker)
        {
            this.nominatimBroker = nominatimBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePlaceRequestOnRetrieve(placeRequest);

            NominatimSearch nominatimSearch = MapToNominatimSearch(placeRequest);

            List<NominatimPlace> nominatimPlaces =
                await this.nominatimBroker.GetPlacesAsync(nominatimSearch, cancellationToken);

            return nominatimPlaces.Select(MapToPlace).ToList();
        }, cancellationToken);
    }
}
