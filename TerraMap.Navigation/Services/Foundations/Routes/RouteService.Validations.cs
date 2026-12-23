// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Routes.Exceptions;

namespace TerraMap.Navigation.Services.Foundations.Routes
{
    internal partial class RouteService
    {
        private const int MinimumWaypointCount = 2;

        private static void ValidateRouteRequestOnRetrieve(RouteRequest routeRequest)
        {
            ValidateRouteRequestIsNotNull(routeRequest);

            Validate(
                (Rule: IsInvalid(routeRequest.Waypoints), Parameter: nameof(RouteRequest.Waypoints)),
                (Rule: IsInvalid(routeRequest.Profile), Parameter: nameof(RouteRequest.Profile)));

            Validate(
                (Rule: IsOutsideWorld(routeRequest.Waypoints), Parameter: nameof(RouteRequest.Waypoints)));
        }

        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullRouteRequestException(message: "Route request is null.");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> waypoints) => new
        {
            Condition = waypoints is null
                || waypoints.Count < MinimumWaypointCount
                || waypoints.Contains(null),

            Message = $"At least {MinimumWaypointCount} coordinates are required"
        };

        private static dynamic IsInvalid(RouteProfile routeProfile) => new
        {
            Condition = Enum.IsDefined(routeProfile) is false,
            Message = "Value is not recognized"
        };

        private static dynamic IsOutsideWorld(List<Coordinate> waypoints) => new
        {
            Condition = waypoints.Exists(waypoint =>
                waypoint.Latitude is not (>= -90 and <= 90)
                    || waypoint.Longitude is not (>= -180 and <= 180)),

            Message = "Latitude must be between -90 and 90, and longitude between -180 and 180"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidRouteRequestException =
                new InvalidRouteRequestException(
                    message: "Route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
