// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxOptimizedRoutes
{
    internal partial class MapboxOptimizedRouteService
    {
        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullMapboxOptimizedRouteRequestException(
                    message: "Mapbox optimized route request is null.");
            }
        }

        private static void ValidateOptimizedRouteRequestOnRetrieve(OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);

            Validate(
                (Rule: IsInvalid(optimizedRouteRequest.Stops),
                    Parameter: nameof(OptimizedRouteRequest.Stops)));
        }

        private static void ValidateMapboxTripResponse(MapboxTripResponse mapboxTripResponse)
        {
            if (mapboxTripResponse.Code is not (SuccessCode or NoTripsCode or NoRouteCode or NoSegmentCode))
            {
                throw new RejectedMapboxOptimizedRouteException(
                    message: "Mapbox optimized route request was rejected by the server: " +
                        $"{mapboxTripResponse.Code} {mapboxTripResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> stops) => new
        {
            Condition = stops is not { Count: > 0 } || stops.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMapboxOptimizedRouteRequestException =
                new InvalidMapboxOptimizedRouteRequestException(
                    message: "Mapbox optimized route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMapboxOptimizedRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMapboxOptimizedRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
