// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;

namespace TerraMap.Navigation.Services.Foundations.Locations
{
    internal partial class LocationService
    {
        private static void ValidateLocationRequestOnRetrieve(LocationRequest locationRequest)
        {
            ValidateLocationRequestIsNotNull(locationRequest);

            Validate(
                (Rule: IsInvalid(locationRequest.MaximumErrorInMeters),
                    Parameter: nameof(LocationRequest.MaximumErrorInMeters)));
        }

        private static void ValidateLocationRequestIsNotNull(LocationRequest locationRequest)
        {
            if (locationRequest is null)
            {
                throw new NullLocationRequestException(message: "Location request is null.");
            }
        }

        private static void ValidateLocationRequestIsSupported(
            LocationRequest locationRequest,
            LocationCapabilities locationCapabilities)
        {
            if (locationCapabilities is null)
            {
                throw new NotSupportedLocationException(
                    message: "Locations are not supported, no location provider is registered.");
            }
        }

        private static void ValidateLocationExists(Location location)
        {
            if (location?.Coordinate is null)
            {
                throw new NotFoundLocationException(message: "Could not find the location.");
            }
        }

        private static dynamic IsInvalid(double? maximumErrorInMeters) => new
        {
            Condition = maximumErrorInMeters is not (null or > 0),
            Message = "Value must be above 0"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidLocationRequestException =
                new InvalidLocationRequestException(
                    message: "Location request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidLocationRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidLocationRequestException.ThrowIfContainsErrors();
        }
    }
}
