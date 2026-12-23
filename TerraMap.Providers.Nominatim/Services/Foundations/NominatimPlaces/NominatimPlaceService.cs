// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Providers.Nominatim.Brokers.Loggings;
using TerraMap.Providers.Nominatim.Brokers.Nominatims;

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
            CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
