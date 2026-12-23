// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds
{
    internal partial class VehicleLocationFeedService
    {
        private static void ValidateVehicleLocationsOnAdd(List<VehicleLocation> vehicleLocations)
        {
            ValidateVehicleLocationsAreNotNull(vehicleLocations);
            Validate(vehicleLocations.SelectMany(GetVehicleLocationValidations).ToArray());
        }

        private static void ValidateVehicleIdOnRemove(string vehicleId) =>
            Validate((Rule: IsInvalid(vehicleId), Parameter: nameof(vehicleId)));

        private static void ValidateVehicleLocationsAreNotNull(List<VehicleLocation> vehicleLocations)
        {
            if (vehicleLocations is null)
            {
                throw new NullVehicleLocationFeedException(message: "Vehicle locations are null.");
            }
        }

        private static void ValidateVehicleLocationRequestIsNotNull(
            VehicleLocationRequest vehicleLocationRequest)
        {
            if (vehicleLocationRequest is null)
            {
                throw new NullVehicleLocationFeedRequestException(
                    message: "Vehicle location request is null.");
            }
        }

        // Names the position in the list, so that the app can tell which vehicle is wrong.
        private static IEnumerable<(dynamic Rule, string Parameter)> GetVehicleLocationValidations(
            VehicleLocation vehicleLocation,
            int index)
        {
            yield return (
                Rule: IsInvalid(vehicleLocation?.VehicleId),
                Parameter: $"[{index}].{nameof(VehicleLocation.VehicleId)}");

            yield return (
                Rule: IsInvalid(vehicleLocation?.Location?.Coordinate),
                Parameter: $"[{index}].{nameof(Location.Coordinate)}");

            yield return (
                Rule: IsInvalid(vehicleLocation?.Location?.RecordedAt ?? default),
                Parameter: $"[{index}].{nameof(Location.RecordedAt)}");
        }

        private static dynamic IsInvalid(string text) => new
        {
            Condition = string.IsNullOrWhiteSpace(text),
            Message = "Text is required"
        };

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
            var invalidVehicleLocationFeedException =
                new InvalidVehicleLocationFeedException(
                    message: "Vehicle location is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidVehicleLocationFeedException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidVehicleLocationFeedException.ThrowIfContainsErrors();
        }
    }
}
