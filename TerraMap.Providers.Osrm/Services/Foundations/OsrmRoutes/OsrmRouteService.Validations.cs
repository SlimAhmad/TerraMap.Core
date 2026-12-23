// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Routes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRoutes
{
    internal partial class OsrmRouteService
    {
        private static void ValidateRouteRequestIsNotNull(RouteRequest routeRequest)
        {
            if (routeRequest is null)
            {
                throw new NullOsrmRouteRequestException(message: "OSRM route request is null.");
            }
        }

        private static void ValidateRouteRequestOnRetrieve(RouteRequest routeRequest)
        {
            ValidateRouteRequestIsNotNull(routeRequest);

            Validate(
                (Rule: IsInvalid(routeRequest.Waypoints), Parameter: nameof(RouteRequest.Waypoints)));
        }

        private static void ValidateOsrmRouteResponse(OsrmRouteResponse osrmRouteResponse)
        {
            if (osrmRouteResponse.Code is not (SuccessCode or NoRouteCode or NoSegmentCode))
            {
                throw new RejectedOsrmRouteException(
                    message: "OSRM route request was rejected by the server: " +
                        $"{osrmRouteResponse.Code} {osrmRouteResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> waypoints) => new
        {
            Condition = waypoints is null || waypoints.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidOsrmRouteRequestException =
                new InvalidOsrmRouteRequestException(
                    message: "OSRM route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidOsrmRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidOsrmRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
