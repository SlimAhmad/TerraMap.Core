// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections.Generic;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Providers.Osrm.Models.Brokers.Osrms;
using TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions;

namespace TerraMap.Providers.Osrm.Services.Foundations.OsrmMatchedRoutes
{
    internal partial class OsrmMatchedRouteService
    {
        private static void ValidateMatchedRouteRequestIsNotNull(MatchedRouteRequest matchedRouteRequest)
        {
            if (matchedRouteRequest is null)
            {
                throw new NullOsrmMatchedRouteRequestException(message: "OSRM matched route request is null.");
            }
        }

        private static void ValidateMatchedRouteRequestOnRetrieve(MatchedRouteRequest matchedRouteRequest)
        {
            ValidateMatchedRouteRequestIsNotNull(matchedRouteRequest);

            Validate(
                (Rule: IsInvalid(matchedRouteRequest.Points),
                    Parameter: nameof(MatchedRouteRequest.Points)));
        }

        private static void ValidateOsrmMatchResponse(OsrmMatchResponse osrmMatchResponse)
        {
            if (osrmMatchResponse.Code is not (SuccessCode or NoMatchCode or NoSegmentCode))
            {
                throw new RejectedOsrmMatchedRouteException(
                    message: "OSRM matched route request was rejected by the server: " +
                        $"{osrmMatchResponse.Code} {osrmMatchResponse.Message}");
            }
        }

        private static dynamic IsInvalid(List<TracePoint> tracePoints) => new
        {
            Condition = tracePoints is null || tracePoints.Exists(point => point?.Coordinate is null),
            Message = "Points with coordinates are required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidOsrmMatchedRouteRequestException =
                new InvalidOsrmMatchedRouteRequestException(
                    message: "OSRM matched route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidOsrmMatchedRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidOsrmMatchedRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
