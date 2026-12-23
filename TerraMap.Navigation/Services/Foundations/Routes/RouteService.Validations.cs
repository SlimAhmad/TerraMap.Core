// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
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

            ValidateRouteVehicle(routeRequest.Vehicle);

            Validate(
                (Rule: IsOutsideWorld(routeRequest.Waypoints), Parameter: nameof(RouteRequest.Waypoints)));
        }

        private static void ValidateRouteVehicle(RouteVehicle routeVehicle)
        {
            if (routeVehicle is null)
            {
                return;
            }

            const string parameter = nameof(RouteRequest.Vehicle);

            Validate(
                (Rule: IsInvalid(routeVehicle.HeightInMeters),
                    Parameter: $"{parameter}.{nameof(RouteVehicle.HeightInMeters)}"),

                (Rule: IsInvalid(routeVehicle.WidthInMeters),
                    Parameter: $"{parameter}.{nameof(RouteVehicle.WidthInMeters)}"),

                (Rule: IsInvalid(routeVehicle.LengthInMeters),
                    Parameter: $"{parameter}.{nameof(RouteVehicle.LengthInMeters)}"),

                (Rule: IsInvalid(routeVehicle.WeightInTonnes),
                    Parameter: $"{parameter}.{nameof(RouteVehicle.WeightInTonnes)}"),

                (Rule: IsInvalid(routeVehicle.AxleLoadInTonnes),
                    Parameter: $"{parameter}.{nameof(RouteVehicle.AxleLoadInTonnes)}"));
        }

        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullRouteRequestException(message: "Route request is null.");
            }
        }

        private static void ValidateRouteRequestIsSupported(
            RouteRequest routeRequest,
            RouteCapabilities routeCapabilities)
        {
            if (routeCapabilities is null)
            {
                throw new NotSupportedRouteException(
                    message: "Routes are not supported, no route provider is registered.");
            }

            if (routeCapabilities.Profiles.Contains(routeRequest.Profile) is false)
            {
                throw new NotSupportedRouteException(
                    message: $"Route profile {routeRequest.Profile} is not supported by the provider.");
            }

            if (routeRequest.Waypoints.Count > routeCapabilities.MaximumWaypointCount)
            {
                throw new NotSupportedRouteException(
                    message: $"{routeRequest.Waypoints.Count} waypoints are not supported, " +
                        $"the provider supports up to {routeCapabilities.MaximumWaypointCount}.");
            }

            if (routeRequest.IsAlternativesIncluded && routeCapabilities.IsAlternativesSupported is false)
            {
                throw new NotSupportedRouteException(
                    message: "Alternative routes are not supported by the provider.");
            }

            ValidateRouteVehicleIsSupported(routeRequest, routeCapabilities);
        }

        // A route that ignores a limit could end at a low bridge, so it's refused instead.
        private static void ValidateRouteVehicleIsSupported(
            RouteRequest routeRequest,
            RouteCapabilities routeCapabilities)
        {
            List<RouteVehicleLimit> supportedLimits =
                routeCapabilities.VehicleLimits?.GetValueOrDefault(routeRequest.Profile) ?? [];

            foreach (RouteVehicleLimit limit in GetRouteVehicleLimits(routeRequest.Vehicle))
            {
                if (supportedLimits.Contains(limit) is false)
                {
                    throw new NotSupportedRouteException(
                        message: $"Vehicle limit {limit} is not supported by the provider " +
                            $"for route profile {routeRequest.Profile}.");
                }
            }
        }

        private static IEnumerable<RouteVehicleLimit> GetRouteVehicleLimits(RouteVehicle routeVehicle)
        {
            (bool IsUsed, RouteVehicleLimit Limit)[] limits =
            [
                (routeVehicle?.HeightInMeters is not null, RouteVehicleLimit.Height),
                (routeVehicle?.WidthInMeters is not null, RouteVehicleLimit.Width),
                (routeVehicle?.LengthInMeters is not null, RouteVehicleLimit.Length),
                (routeVehicle?.WeightInTonnes is not null, RouteVehicleLimit.Weight),
                (routeVehicle?.AxleLoadInTonnes is not null, RouteVehicleLimit.AxleLoad),
                (routeVehicle?.IsCarryingHazardousGoods is true, RouteVehicleLimit.HazardousGoods)
            ];

            return limits.Where(limit => limit.IsUsed).Select(limit => limit.Limit);
        }

        private static void ValidateRoutesExist(List<Route> routes)
        {
            if (routes is null || routes.Count == 0)
            {
                throw new NotFoundRouteException(
                    message: "Could not find a route through the waypoints.");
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

        private static dynamic IsInvalid(double? measure) => new
        {
            Condition = measure is not (null or (> 0 and < double.PositiveInfinity)),
            Message = "Value must be more than 0"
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
