// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds
{
    internal partial class LocationFeedService
    {
        private static void ValidateLocationOnAdd(Location location)
        {
            if (location is null)
            {
                throw new NullLocationFeedException(message: "Location is null.");
            }

            Validate(
                (Rule: IsInvalid(location.Coordinate), Parameter: nameof(Location.Coordinate)),
                (Rule: IsInvalid(location.RecordedAt), Parameter: nameof(Location.RecordedAt)));
        }

        private static void ValidateLocationRequestIsNotNull(LocationRequest locationRequest)
        {
            if (locationRequest is null)
            {
                throw new NullLocationFeedRequestException(message: "Location request is null.");
            }
        }

        private static dynamic IsInvalid(Coordinate coordinate) => new
        {
            Condition = coordinate is not
            {
                Latitude: >= -90 and <= 90,
                Longitude: >= -180 and <= 180
            },

            Message = "A latitude from -90 to 90 and a longitude from -180 to 180 are required"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Date is required"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidLocationFeedException =
                new InvalidLocationFeedException(
                    message: "Location is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidLocationFeedException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidLocationFeedException.ThrowIfContainsErrors();
        }
    }
}
