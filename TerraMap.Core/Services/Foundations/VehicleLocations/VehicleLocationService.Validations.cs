// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;

namespace TerraMap.Core.Services.Foundations.VehicleLocations
{
    internal partial class VehicleLocationService
    {
        private static void ValidateVehicleLocationRequestOnRetrieve(VehicleLocationRequest vehicleLocationRequest)
        {
            ValidateVehicleLocationRequestIsNotNull(vehicleLocationRequest);

            Validate(
                (Rule: IsInvalid(vehicleLocationRequest.ChangedAfterVersion),
                    Parameter: nameof(VehicleLocationRequest.ChangedAfterVersion)));
        }

        private static void ValidateVehicleLocationRequestIsNotNull(VehicleLocationRequest vehicleLocationRequest)
        {
            if (vehicleLocationRequest is null)
            {
                throw new NullVehicleLocationRequestException(message: "Vehicle location request is null.");
            }
        }

        private static void ValidateVehicleLocationsAreSupported(LocationCapabilities locationCapabilities)
        {
            if (locationCapabilities is null)
            {
                throw new NotSupportedVehicleLocationException(
                    message: "Vehicle locations are not supported, no vehicle location provider is registered.");
            }
        }

        private static void ValidateVehicleLocationUpdateExists(VehicleLocationUpdate vehicleLocationUpdate)
        {
            if (vehicleLocationUpdate is null)
            {
                throw new NotFoundVehicleLocationException(message: "Could not find the vehicle locations.");
            }
        }

        private static dynamic IsInvalid(long? version) => new
        {
            Condition = version < 0,
            Message = "Value can't be below 0"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidVehicleLocationRequestException =
                new InvalidVehicleLocationRequestException(
                    message: "Vehicle location request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidVehicleLocationRequestException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidVehicleLocationRequestException.ThrowIfContainsErrors();
        }
    }
}
