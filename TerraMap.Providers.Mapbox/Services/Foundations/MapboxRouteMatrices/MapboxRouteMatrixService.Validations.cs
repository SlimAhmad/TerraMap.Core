// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxRouteMatrices
{
    internal partial class MapboxRouteMatrixService
    {
        private static void ValidateRouteMatrixRequestIsNotNull(RouteMatrixRequest routeMatrixRequest)
        {
            if (routeMatrixRequest is null)
            {
                throw new NullMapboxRouteMatrixRequestException(message: "Mapbox route matrix request is null.");
            }
        }

        private static void ValidateRouteMatrixRequestOnRetrieve(RouteMatrixRequest routeMatrixRequest)
        {
            ValidateRouteMatrixRequestIsNotNull(routeMatrixRequest);

            Validate(
                (Rule: IsInvalid(routeMatrixRequest.Origins),
                    Parameter: nameof(RouteMatrixRequest.Origins)),

                (Rule: IsInvalid(routeMatrixRequest.Destinations),
                    Parameter: nameof(RouteMatrixRequest.Destinations)));
        }

        private static void ValidateMapboxTableResponse(MapboxTableResponse mapboxTableResponse)
        {
            if (mapboxTableResponse.Durations is null && mapboxTableResponse.Code is not NoRouteCode)
            {
                throw new RejectedMapboxRouteMatrixException(
                    message: "Mapbox route matrix request was rejected by the server: " +
                        $"{mapboxTableResponse.Code} {mapboxTableResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> coordinates) => new
        {
            Condition = coordinates is null || coordinates.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMapboxRouteMatrixRequestException =
                new InvalidMapboxRouteMatrixRequestException(
                    message: "Mapbox route matrix request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMapboxRouteMatrixRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMapboxRouteMatrixRequestException.ThrowIfContainsErrors();
        }
    }
}
