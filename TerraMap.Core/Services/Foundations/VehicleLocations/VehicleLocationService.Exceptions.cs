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
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutVehicleLocationException =
                    new TimeoutVehicleLocationException(
                        message: "Failed vehicle location timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutVehicleLocationException);
            }
            catch (OperationCanceledException)
            {
                throw;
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
            catch (Exception exception)
                when (exception is IVehicleLocationProviderValidationException)
            {
                var rejectedVehicleLocationException =
                    new RejectedVehicleLocationException(
                        message: "Vehicle location request was rejected by the provider, " +
                            "fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedVehicleLocationException);
            }
            catch (Exception exception)
                when (exception is IVehicleLocationProviderDependencyException
                    or IVehicleLocationProviderServiceException)
            {
                var failedVehicleLocationDependencyException =
                    new FailedVehicleLocationDependencyException(
                        message: "Failed vehicle location dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedVehicleLocationDependencyException);
            }
            catch (Exception exception)
            {
                var failedVehicleLocationServiceException =
                    new FailedVehicleLocationServiceException(
                        message: "Failed vehicle location service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedVehicleLocationServiceException);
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

        private async ValueTask<VehicleLocationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var vehicleLocationDependencyValidationException =
                new VehicleLocationDependencyValidationException(
                    message: "Vehicle location dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationDependencyValidationException);

            return vehicleLocationDependencyValidationException;
        }

        private async ValueTask<VehicleLocationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var vehicleLocationDependencyException =
                new VehicleLocationDependencyException(
                    message: "Vehicle location dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationDependencyException);

            return vehicleLocationDependencyException;
        }

        private async ValueTask<VehicleLocationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var vehicleLocationServiceException =
                new VehicleLocationServiceException(
                    message: "Vehicle location service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationServiceException);

            return vehicleLocationServiceException;
        }
    }
}
