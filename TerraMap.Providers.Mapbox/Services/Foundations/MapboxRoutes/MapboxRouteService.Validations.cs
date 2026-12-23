// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRoutes
{
    internal partial class MapboxRouteService
    {
        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullMapboxRouteRequestException(message: "Mapbox route request is null.");
            }
        }

        private static void ValidateRouteRequestOnRetrieve(RouteRequest routeRequest)
        {
            ValidateRouteRequestIsNotNull(routeRequest);

            Validate(
                (Rule: IsInvalid(routeRequest.Waypoints), Parameter: nameof(RouteRequest.Waypoints)));
        }

        private static void ValidateMapboxRouteResponse(MapboxRouteResponse mapboxRouteResponse)
        {
            if (mapboxRouteResponse.Code is not (SuccessCode or NoRouteCode or NoSegmentCode))
            {
                throw new RejectedMapboxRouteException(
                    message: "Mapbox route request was rejected by the server: " +
                        $"{mapboxRouteResponse.Code} {mapboxRouteResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> waypoints) => new
        {
            Condition = waypoints is null || waypoints.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMapboxRouteRequestException =
                new InvalidMapboxRouteRequestException(
                    message: "Mapbox route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMapboxRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMapboxRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
