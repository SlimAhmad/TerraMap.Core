// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.NavigationSessions;
using TerraMap.Providers.Mapbox.Models.Brokers.Mapboxes;
using TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTrips.Exceptions;
using Xeptions;

namespace TerraMap.Providers.Mapbox.Services.Foundations.MapboxTrips
{
    internal partial class MapboxTripService
    {
        private static void ValidateNavigationRequestIsNotNull(NavigationRequest navigationRequest)
        {
            if (navigationRequest is null)
            {
                throw new NullMapboxTripRequestException(message: "Mapbox trip request is null.");
            }
        }

        private static void ValidateNavigationRequestOnStart(NavigationRequest navigationRequest)
        {
            ValidateNavigationRequestIsNotNull(navigationRequest);

            Validate(
                new InvalidMapboxTripRequestException(
                    message: "Mapbox trip request is invalid, fix the errors and try again."),

                (Rule: IsInvalid(navigationRequest.Waypoints),
                    Parameter: nameof(NavigationRequest.Waypoints)));
        }

        private static void ValidateMapboxRouteResponse(MapboxRouteResponse mapboxRouteResponse)
        {
            if (mapboxRouteResponse.Code is not "Ok")
            {
                throw new RejectedMapboxTripException(
                    message: "Mapbox trip has no route: " +
                        $"{mapboxRouteResponse.Code} {mapboxRouteResponse.Message}");
            }
        }

        private static void ValidateTripId(Guid tripId)
        {
            Validate(
                new InvalidMapboxTripException(
                    message: "Mapbox trip is invalid, fix the errors and try again."),

                (Rule: IsInvalid(tripId), Parameter: nameof(MapboxTrip.Id)));
        }

        private static void ValidateTripIsFound(object maybeTrip, Guid tripId)
        {
            if (maybeTrip is null)
            {
                throw new NotFoundMapboxTripException(
                    message: $"Mapbox trip with id {tripId} isn't running.");
            }
        }

        private static dynamic IsInvalid(List<Coordinate> waypoints) => new
        {
            Condition = waypoints is not { Count: > 0 } || waypoints.Contains(null),
            Message = "At least one coordinate is required"
        };

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static void Validate(Xeption invalidException, params (dynamic Rule, string Parameter)[] validations)
        {
            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidException.ThrowIfContainsErrors();
        }
    }
}
