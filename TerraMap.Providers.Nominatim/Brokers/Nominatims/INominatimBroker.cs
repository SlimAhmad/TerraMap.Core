// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Nominatim.Models.Brokers.Nominatims;

namespace TerraMap.Providers.Nominatim.Brokers.Nominatims
{
    internal interface INominatimBroker
    {
        ValueTask<List<NominatimPlace>> GetPlacesAsync(
            NominatimSearch nominatimSearch,
            CancellationToken cancellationToken = default);

        ValueTask<NominatimPlace> GetPlaceByCoordinateAsync(
            double latitude,
            double longitude,
            string language,
            CancellationToken cancellationToken = default);
    }
}
