// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Brokers.Places
{
    internal class PlaceBroker : IPlaceBroker
    {
        private readonly IPlaceProvider placeProvider;

        public PlaceBroker(IPlaceProvider placeProvider = null) =>
            this.placeProvider = placeProvider;

        public async ValueTask<PlaceCapabilities> GetPlaceCapabilitiesAsync(
            CancellationToken cancellationToken = default)
        {
            return this.placeProvider?.Capabilities;
        }

        public async ValueTask<List<Place>> GetPlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default)
        {
            return await this.placeProvider.GetPlacesAsync(placeRequest, cancellationToken);
        }
    }
}
