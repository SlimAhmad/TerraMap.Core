// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.RouteMatrices;
using TerraMap.Providers.Valhalla.Models.Brokers.Valhallas;
using TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions;

namespace TerraMap.Providers.Valhalla.Services.Foundations.ValhallaRouteMatrices
{
    internal partial class ValhallaRouteMatrixService
    {
        private static void ValidateRouteMatrixRequestIsNotNull(RouteMatrixRequest routeMatrixRequest)
        {
            if (routeMatrixRequest is null)
            {
                throw new NullValhallaRouteMatrixRequestException(message: "Valhalla route matrix request is null.");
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

        private static void ValidateValhallaMatrixResponse(ValhallaMatrixResponse valhallaMatrixResponse)
        {
            if (valhallaMatrixResponse.ErrorCode is not (null or NoPathErrorCode))
            {
                throw new RejectedValhallaRouteMatrixException(
                    message: "Valhalla route matrix request was rejected by the server: " +
                        $"{valhallaMatrixResponse.ErrorCode} {valhallaMatrixResponse.Error}");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> coordinates) => new
        {
            Condition = coordinates is null || coordinates.Contains(null),
            Message = "Coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidValhallaRouteMatrixRequestException =
                new InvalidValhallaRouteMatrixRequestException(
                    message: "Valhalla route matrix request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidValhallaRouteMatrixRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidValhallaRouteMatrixRequestException.ThrowIfContainsErrors();
        }
    }
}
