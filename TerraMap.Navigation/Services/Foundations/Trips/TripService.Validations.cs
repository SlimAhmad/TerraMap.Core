// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Routes;
using TerraMap.Navigation.Models.Services.Foundations.Trips;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;

namespace TerraMap.Navigation.Services.Foundations.Trips
{
    internal partial class TripService
    {
        private const int MinimumPathCoordinateCount = 2;

        private static void ValidateTrip(Trip trip)
        {
            if (trip is null)
            {
                throw new NullTripException(message: "Trip is null.");
            }

            Validate(
                (Rule: IsInvalid(trip.Id), Parameter: nameof(Trip.Id)),
                (Rule: IsInvalid(trip.Route), Parameter: nameof(Trip.Route)));
        }

        private static void ValidateTripExists(Trip maybeTrip, Guid tripId)
        {
            if (maybeTrip is null)
            {
                throw new NotFoundTripException(message: $"Could not find a running trip with id: {tripId}.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Id is required"
        };

        private static dynamic IsInvalid(Route route) => new
        {
            Condition = (route?.Path?.Coordinates?.Count >= MinimumPathCoordinateCount) is false,
            Message = "Route with a path of at least 2 coordinates is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidTripException =
                new InvalidTripException(message: "Trip is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidTripException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidTripException.ThrowIfContainsErrors();
        }
    }
}
