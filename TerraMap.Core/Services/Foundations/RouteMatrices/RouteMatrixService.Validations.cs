// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions;

namespace TerraMap.Core.Services.Foundations.RouteMatrices
{
    internal partial class RouteMatrixService
    {
        private static void ValidateRouteMatrixRequestOnRetrieve(RouteMatrixRequest routeMatrixRequest)
        {
            ValidateRouteMatrixRequestIsNotNull(routeMatrixRequest);

            Validate(
                (Rule: IsInvalid(routeMatrixRequest.Origins), Parameter: nameof(RouteMatrixRequest.Origins)),
                (Rule: IsInvalid(routeMatrixRequest.Destinations), Parameter: nameof(RouteMatrixRequest.Destinations)),
                (Rule: IsInvalid(routeMatrixRequest.Profile), Parameter: nameof(RouteMatrixRequest.Profile)));

            ValidateRouteVehicle(routeMatrixRequest.Vehicle);
        }

        private static void ValidateRouteVehicle(RouteVehicle routeVehicle)
        {
            if (routeVehicle is null)
            {
                return;
            }

            const string parameter = nameof(RouteMatrixRequest.Vehicle);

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

        private static void ValidateRouteMatrixRequestIsNotNull(RouteMatrixRequest routeMatrixRequest)
        {
            if (routeMatrixRequest is null)
            {
                throw new NullRouteMatrixRequestException(message: "Route matrix request is null.");
            }
        }

        private static void ValidateRouteMatrixRequestIsSupported(
            RouteMatrixRequest routeMatrixRequest,
            RouteMatrixCapabilities routeMatrixCapabilities)
        {
            if (routeMatrixCapabilities is null)
            {
                throw new NotSupportedRouteMatrixException(
                    message: "Route matrices are not supported, no route matrix provider is registered.");
            }

            if (routeMatrixCapabilities.Profiles.Contains(routeMatrixRequest.Profile) is false)
            {
                throw new NotSupportedRouteMatrixException(
                    message: $"Route profile {routeMatrixRequest.Profile} is not supported by the provider.");
            }

            int coordinateCount = routeMatrixRequest.Origins.Count + routeMatrixRequest.Destinations.Count;

            if (coordinateCount > routeMatrixCapabilities.MaximumCoordinateCount)
            {
                throw new NotSupportedRouteMatrixException(
                    message: $"{coordinateCount} coordinates are not supported, " +
                        $"the provider supports up to {routeMatrixCapabilities.MaximumCoordinateCount}.");
            }

            ValidateRouteVehicleIsSupported(routeMatrixRequest, routeMatrixCapabilities);
        }

        // A travel time that ignores a limit could be for a road with a low bridge, so it's refused instead.
        private static void ValidateRouteVehicleIsSupported(
            RouteMatrixRequest routeMatrixRequest,
            RouteMatrixCapabilities routeMatrixCapabilities)
        {
            List<RouteVehicleLimit> supportedLimits =
                routeMatrixCapabilities.VehicleLimits?.GetValueOrDefault(routeMatrixRequest.Profile) ?? [];

            foreach (RouteVehicleLimit limit in GetRouteVehicleLimits(routeMatrixRequest.Vehicle))
            {
                if (supportedLimits.Contains(limit) is false)
                {
                    throw new NotSupportedRouteMatrixException(
                        message: $"Vehicle limit {limit} is not supported by the provider " +
                            $"for route profile {routeMatrixRequest.Profile}.");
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

        private static dynamic IsInvalid(List<Coordinate> coordinates) => new
        {
            Condition = coordinates is not { Count: > 0 } || coordinates.All(IsInWorld) is false,

            Message = "At least 1 coordinate is required, with latitude between -90 and 90 " +
                "and longitude between -180 and 180"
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

        private static bool IsInWorld(Coordinate coordinate)
        {
            return coordinate is not null
                && coordinate.Latitude is >= -90 and <= 90
                && coordinate.Longitude is >= -180 and <= 180;
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidRouteMatrixRequestException =
                new InvalidRouteMatrixRequestException(
                    message: "Route matrix request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidRouteMatrixRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidRouteMatrixRequestException.ThrowIfContainsErrors();
        }
    }
}
