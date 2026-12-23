// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Places;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxPlaces
{
    internal interface IMapboxPlaceService
    {
        ValueTask<List<Place>> RetrievePlacesAsync(
            PlaceRequest placeRequest,
            CancellationToken cancellationToken = default);
    }
}
