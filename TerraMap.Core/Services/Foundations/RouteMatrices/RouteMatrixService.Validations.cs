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
