// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal partial class MapboxTripService
    {
        private static MapboxTrip MapToMapboxTrip(NavigationRequest navigationRequest)
        {
            return new MapboxTrip
            {
                Request = navigationRequest,
                Coordinates = MapboxRouteMappings.MapToMapboxCoordinates(navigationRequest.Waypoints)
            };
        }

        private static NavigationSession MapToNavigationSession(MapboxTrip mapboxTrip)
        {
            return new NavigationSession
            {
                Id = mapboxTrip.Id,
                Request = mapboxTrip.Request,
                Route = MapboxRouteMappings.MapToRoute(mapboxTrip.RouteResponse.Routes[0]),
                StartedDate = mapboxTrip.StartedDate
            };
        }
    }
}