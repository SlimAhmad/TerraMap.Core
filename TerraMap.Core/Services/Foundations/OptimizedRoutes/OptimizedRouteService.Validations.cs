// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions;

namespace TerraMap.Core.Services.Foundations.OptimizedRoutes
{
    internal partial class OptimizedRouteService
    {
        private const int MinimumStopCount = 2;

        private static void ValidateOptimizedRouteRequestOnRetrieve(
            OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);

            Validate(
                (Rule: IsInvalid(optimizedRouteRequest.Stops), Parameter: nameof(OptimizedRouteRequest.Stops)),
                (Rule: IsInvalid(optimizedRouteRequest.Profile), Parameter: nameof(OptimizedRouteRequest.Profile)));
        }

        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullOptimizedRouteRequestException(message: "Optimized route request is null.");
            }
        }

        private static void ValidateOptimizedRouteRequestIsSupported(
            OptimizedRouteRequest optimizedRouteRequest,
            OptimizedRouteCapabilities optimizedRouteCapabilities)
        {
            if (optimizedRouteCapabilities is null)
            {
                throw new NotSupportedOptimizedRouteException(
                    message: "Optimized routes are not supported, no optimized route provider is registered.");
            }

            if (optimizedRouteCapabilities.Profiles.Contains(optimizedRouteRequest.Profile) is false)
            {
                throw new NotSupportedOptimizedRouteException(
                    message: $"Route profile {optimizedRouteRequest.Profile} is not supported by the provider.");
            }

            if (optimizedRouteRequest.Stops.Count > optimizedRouteCapabilities.MaximumStopCount)
            {
                throw new NotSupportedOptimizedRouteException(
                    message: $"{optimizedRouteRequest.Stops.Count} stops are not supported, " +
                        $"the provider supports up to {optimizedRouteCapabilities.MaximumStopCount}.");
            }
        }

        private static void ValidateOptimizedRouteExists(OptimizedRoute optimizedRoute)
        {
            if (optimizedRoute is null)
            {
                throw new NotFoundOptimizedRouteException(
                    message: "Could not find a route through the stops.");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> stops) => new
        {
            Condition = stops is not { Count: >= MinimumStopCount } || stops.All(IsInWorld) is false,

            Message = $"At least {MinimumStopCount} stops are required, with latitude between -90 and 90 " +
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
            var invalidOptimizedRouteRequestException =
                new InvalidOptimizedRouteRequestException(
                    message: "Optimized route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidOptimizedRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidOptimizedRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
