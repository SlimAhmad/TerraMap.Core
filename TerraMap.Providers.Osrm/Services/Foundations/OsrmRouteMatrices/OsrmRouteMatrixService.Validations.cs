// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRouteMatrices.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmRouteMatrices
{
    internal partial class OsrmRouteMatrixService
    {
        private static void ValidateRouteMatrixRequestIsNotNull(RouteMatrixRequest routeMatrixRequest)
        {
            if (routeMatrixRequest is null)
            {
                throw new NullOsrmRouteMatrixRequestException(message: "OSRM route matrix request is null.");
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

        private static void ValidateOsrmTableResponse(OsrmTableResponse osrmTableResponse)
        {
            if (osrmTableResponse.Code is not (SuccessCode or NoTableCode))
            {
                throw new RejectedOsrmRouteMatrixException(
                    message: "OSRM route matrix request was rejected by the server: " +
                        $"{osrmTableResponse.Code} {osrmTableResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> coordinates) => new
        {
            Condition = coordinates is null || coordinates.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidOsrmRouteMatrixRequestException =
                new InvalidOsrmRouteMatrixRequestException(
                    message: "OSRM route matrix request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidOsrmRouteMatrixRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidOsrmRouteMatrixRequestException.ThrowIfContainsErrors();
        }
    }
}
