// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRoutes
{
    internal partial class ValhallaRouteService
    {
        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullValhallaRouteRequestException(message: "Valhalla route request is null.");
            }
        }

        private static void ValidateRouteRequestOnRetrieve(RouteRequest routeRequest)
        {
            ValidateRouteRequestIsNotNull(routeRequest);

            Validate(
                (Rule: IsInvalid(routeRequest.Waypoints), Parameter: nameof(RouteRequest.Waypoints)));
        }

        private static void ValidateValhallaRouteResponse(ValhallaRouteResponse valhallaRouteResponse)
        {
            if (valhallaRouteResponse.Code is not (SuccessCode or NoRouteCode or NoSegmentCode))
            {
                throw new RejectedValhallaRouteException(
                    message: "Valhalla route request was rejected by the server: " +
                        $"{valhallaRouteResponse.Code} {valhallaRouteResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> waypoints) => new
        {
            Condition = waypoints is null || waypoints.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidValhallaRouteRequestException =
                new InvalidValhallaRouteRequestException(
                    message: "Valhalla route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidValhallaRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidValhallaRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
