// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Brokers.Mapboxes
{
    internal partial interface IMapboxBroker
    {
        ValueTask<MapboxRouteResponse> GetRouteResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isAlternativesIncluded,
            string language,
            RouteVehicle routeVehicle,
            CancellationToken cancellationToken = default);
    }
}
