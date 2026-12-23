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
    internal interface IPlaceBroker
    {
        ValueTask<PlaceCapabilities> GetPlaceCapabilitiesAsync(CancellationToken cancellationToken = default);

        ValueTask<List<Place>> GetPlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);
    }
}
