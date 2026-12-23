// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.MatchedRoutes;
using TerraMap.Abstractions.Routes;
using TerraMap.Core.Models.Services.Foundations.MatchedRoutes.Exceptions;

namespace TerraMap.Core.Services.Foundations.MatchedRoutes
{
    internal partial class MatchedRouteService
    {
        private const int MinimumPointCount = 2;

        private static void ValidateMatchedRouteRequestOnRetrieve(MatchedRouteRequest matchedRouteRequest)
        {
            ValidateMatchedRouteRequestIsNotNull(matchedRouteRequest);

            Validate(
                (Rule: IsInvalid(matchedRouteRequest.Points), Parameter: nameof(MatchedRouteRequest.Points)),
                (Rule: IsInvalid(matchedRouteRequest.Profile), Parameter: nameof(MatchedRouteRequest.Profile)));

            Validate(
                (Rule: IsNotInOrder(matchedRouteRequest.Points), Parameter: nameof(MatchedRouteRequest.Points)));
        }

        private static void ValidateMatchedRouteRequestIsNotNull(MatchedRouteRequest matchedRouteRequest)
        {
            if (matchedRouteRequest is null)
            {
                throw new NullMatchedRouteRequestException(message: "Matched route request is null.");
            }
        }

        private static void ValidateMatchedRouteRequestIsSupported(
            MatchedRouteRequest matchedRouteRequest,
            MatchedRouteCapabilities matchedRouteCapabilities)
        {
            if (matchedRouteCapabilities is null)
            {
                throw new NotSupportedMatchedRouteException(
                    message: "Matched routes are not supported, no matched route provider is registered.");
            }

            if (matchedRouteCapabilities.Profiles.Contains(matchedRouteRequest.Profile) is false)
            {
                throw new NotSupportedMatchedRouteException(
                    message: $"Route profile {matchedRouteRequest.Profile} is not supported by the provider.");
            }

            if (matchedRouteRequest.Points.Count > matchedRouteCapabilities.MaximumPointCount)
            {
                throw new NotSupportedMatchedRouteException(
                    message: $"{matchedRouteRequest.Points.Count} points are not supported, " +
                        $"the provider supports up to {matchedRouteCapabilities.MaximumPointCount}.");
            }
        }

        private static void ValidateMatchedRoutesExist(List<MatchedRoute> matchedRoutes)
        {
            if (matchedRoutes is null || matchedRoutes.Count == 0)
            {
                throw new NotFoundMatchedRouteException(
                    message: "Could not match the trace to roads.");
            }
        }

        private static dynamic IsInvalid(List<TracePoint> tracePoints) => new
        {
            Condition = tracePoints is null
                || tracePoints.Count < MinimumPointCount
                || tracePoints.All(IsValid) is false,

            Message = $"At least {MinimumPointCount} points are required, with latitude between -90 and 90, " +
                "longitude between -180 and 180 and an accuracy above 0"
        };

        private static bool IsValid(TracePoint tracePoint) =>
            IsInWorld(tracePoint?.Coordinate) && tracePoint.AccuracyInMeters is null or > 0;

        private static dynamic IsNotInOrder(List<TracePoint> tracePoints)
        {
            List<DateTimeOffset> times = tracePoints
                .Where(tracePoint => tracePoint.RecordedAt is not null)
                    .Select(tracePoint => tracePoint.RecordedAt.Value)
                        .ToList();

            return new
            {
                Condition = times.Zip(times.Skip(1)).Any(pair => pair.First >= pair.Second),
                Message = "Points must be in the order of their times"
            };
        }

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
            var invalidMatchedRouteRequestException =
                new InvalidMatchedRouteRequestException(
                    message: "Matched route request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidMatchedRouteRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidMatchedRouteRequestException.ThrowIfContainsErrors();
        }
    }
}
