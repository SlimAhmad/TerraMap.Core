// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Android.Brokers.Mapboxes
{
    internal sealed partial class AndroidMapboxBroker
    {
        public async ValueTask<MapboxRouteResponse> GetRouteResponseAsync(
            RouteProfile routeProfile,
            string coordinates,
            bool isAlternativesIncluded,
            string language,
            RouteVehicle routeVehicle,
            CancellationToken cancellationToken = default)
        {
            MapboxRoutesAnswer mapboxRoutesAnswer = await this.mapboxNavigationEngine.RequestRoutesAsync(
                MapboxRouteOptions.Create(
                    GetProfileName(routeProfile, this.drivingProfileName),
                    coordinates,
                    isAlternativesIncluded,
                    language,
                    routeVehicle),
                this.timeout,
                cancellationToken);

            return new MapboxRouteResponse
            {
                Code = mapboxRoutesAnswer.Code,
                Message = mapboxRoutesAnswer.Message,

                Routes = mapboxRoutesAnswer.NavigationRoutes?.Select(navigationRoute =>
                    MapboxRouteReader.ReadRoute(navigationRoute.DirectionsRoute.ToJson())).ToList()
            };
        }
    }
}
