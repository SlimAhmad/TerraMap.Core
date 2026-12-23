// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask<MapboxFeatureResponse> GetAddressesAsync(
            MapboxSearch mapboxSearch,
            CancellationToken cancellationToken = default);

        ValueTask<MapboxFeatureResponse> GetAddressesByCoordinateAsync(
            double latitude,
            double longitude,
            string language,
            CancellationToken cancellationToken = default);
    }
}
