// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Addresses;
using TerraMap.Abstractions.Places;

namespace TerraMap.Core.Services.Orchestrations.Places
{
    internal interface IPlaceOrchestrationService
    {
        ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);

        ValueTask<List<Address>> RetrieveAddressesAsync(
            AddressRequest addressRequest,
            CancellationToken cancellationToken = default);

        ValueTask<List<Place>> RetrievePlacesOrAddressesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);
    }
}
