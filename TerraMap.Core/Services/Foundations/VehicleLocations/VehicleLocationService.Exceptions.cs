// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.VehicleLocations;
using TerraMap.Abstractions.VehicleLocations.Exceptions;
using TerraMap.Core.Models.Services.Foundations.VehicleLocations.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.VehicleLocations
{
    internal partial class VehicleLocationService
    {
        private delegate ValueTask<VehicleLocationUpdate> ReturningVehicleLocationFunction();

        private async ValueTask<VehicleLocationUpdate> TryCatch(
            ReturningVehicleLocationFunction returningVehicleLocationFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningVehicleLocationFunction();
            }
            catch (NullVehicleLocationRequestException nullVehicleLocationRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVehicleLocationRequestException);
            }
            catch (InvalidVehicleLocationRequestException invalidVehicleLocationRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidVehicleLocationRequestException);
            }
            catch (NotSupportedVehicleLocationException notSupportedVehicleLocationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedVehicleLocationException);
            }
            catch (NotFoundVehicleLocationException notFoundVehicleLocationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundVehicleLocationException);
            }
        }

        private async ValueTask<VehicleLocationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var vehicleLocationValidationException =
                new VehicleLocationValidationException(
                    message: "Vehicle location validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationValidationException);

            return vehicleLocationValidationException;
        }
    }
}
