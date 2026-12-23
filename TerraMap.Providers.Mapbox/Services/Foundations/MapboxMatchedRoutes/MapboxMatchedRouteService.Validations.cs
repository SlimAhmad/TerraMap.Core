// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxMatchedRoutes
{
    internal partial class MapboxMatchedRouteService
    {
        private static void ValidateMatchedRouteRequestIsNotNull(MatchedRouteRequest matchedRouteRequest)
        {
            if (matchedRouteRequest is null)
            {
                throw new NullMapboxMatchedRouteRequestException(message: "Mapbox matched route request is null.");
            }
        }

        private static void ValidateMatchedRouteRequestOnRetrieve(MatchedRouteRequest matchedRouteRequest)
        {
            ValidateMatchedRouteRequestIsNotNull(matchedRouteRequest);

            Validate(
                (Rule: IsInvalid(matchedRouteRequest.Points),
                    Parameter: nameof(MatchedRouteRequest.Points)));
        }

        private static void ValidateMapboxMatchResponse(MapboxMatchResponse mapboxMatchResponse)
        {
            if (mapboxMatchResponse.Code is not (SuccessCode or NoMatchCode or NoSegmentCode))
            {
                throw new RejectedMapboxMatchedRouteException(
                    message: "Mapbox matched route request was rejected by the server: " +
                        $"{mapboxMatchResponse.Code} {mapboxMatchResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<TracePoint> tracePoints) => new
        {
            Condition = tracePoints is null || tracePoints.Exists(point => point?.Coordinate is null),
            Message = "Points with coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidMapboxMatchedRouteRequestException =
                new InvalidMapboxMatchedRouteRequestException(
                    message: "Mapbox matched route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMapboxMatchedRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMapboxMatchedRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
