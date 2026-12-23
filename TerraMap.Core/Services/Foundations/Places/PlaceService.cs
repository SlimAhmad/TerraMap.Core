// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;
using TerraMap.Core.Brokers.Loggings;
using TerraMap.Core.Brokers.Places;

namespace TerraMap.Core.Services.Foundations.Places
{
    internal partial class PlaceService : IPlaceService
    {
        private readonly IPlaceBroker placeBroker;
        private readonly ILoggingBroker loggingBroker;

        public PlaceService(IPlaceBroker placeBroker, ILoggingBroker loggingBroker)
        {
            this.placeBroker = placeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidatePlaceRequestOnRetrieve(placeRequest);

            PlaceCapabilities placeCapabilities =
                await this.placeBroker.GetPlaceCapabilitiesAsync(cancellationToken);

            ValidatePlaceRequestIsSupported(placeRequest, placeCapabilities);

            List<Place> places =
                await this.placeBroker.GetPlacesAsync(placeRequest, cancellationToken);

            return places;
        }, cancellationToken);
    }
}
