// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.OptimizedRoutes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaOptimizedRoutes
{
    internal partial class ValhallaOptimizedRouteService
    {
        private static void ValidateOptimizedRouteRequestIsNotNull(OptimizedRouteRequest optimizedRouteRequest)
        {
            if (optimizedRouteRequest is null)
            {
                throw new NullValhallaOptimizedRouteRequestException(
                    message: "Valhalla optimized route request is null.");
            }
        }

        private static void ValidateOptimizedRouteRequestOnRetrieve(OptimizedRouteRequest optimizedRouteRequest)
        {
            ValidateOptimizedRouteRequestIsNotNull(optimizedRouteRequest);

            Validate(
                (Rule: IsInvalid(optimizedRouteRequest.Stops),
                    Parameter: nameof(OptimizedRouteRequest.Stops)));
        }

        private static void ValidateValhallaTripResponse(ValhallaTripResponse valhallaTripResponse)
        {
            if (valhallaTripResponse.Code is not (SuccessCode or NoTripsCode or NoRouteCode or NoSegmentCode))
            {
                throw new RejectedValhallaOptimizedRouteException(
                    message: "Valhalla optimized route request was rejected by the server: " +
                        $"{valhallaTripResponse.Code} {valhallaTripResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> stops) => new
        {
            Condition = stops is not { Count: > 0 } || stops.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidValhallaOptimizedRouteRequestException =
                new InvalidValhallaOptimizedRouteRequestException(
                    message: "Valhalla optimized route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidValhallaOptimizedRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidValhallaOptimizedRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
