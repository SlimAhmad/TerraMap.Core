// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Abstractions.Locations.Exceptions;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Foundations.Locations
{
    internal partial class LocationService
    {
        private delegate ValueTask<Location> ReturningLocationFunction();

        private async ValueTask<Location> TryCatch(
            ReturningLocationFunction returningLocationFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningLocationFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutLocationException =
                    new TimeoutLocationException(
                        message: "Failed location timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutLocationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullLocationRequestException nullLocationRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullLocationRequestException);
            }
            catch (InvalidLocationRequestException invalidLocationRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidLocationRequestException);
            }
            catch (NotSupportedLocationException notSupportedLocationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedLocationException);
            }
            catch (NotFoundLocationException notFoundLocationException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundLocationException);
            }
            catch (Exception exception)
                when (exception is ILocationProviderValidationException)
            {
                var rejectedLocationException =
                    new RejectedLocationException(
                        message: "Location request was rejected by the provider, fix the errors and try again.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedLocationException);
            }
            catch (Exception exception)
                when (exception is ILocationProviderDependencyException or ILocationProviderServiceException)
            {
                var failedLocationDependencyException =
                    new FailedLocationDependencyException(
                        message: "Failed location dependency error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedLocationDependencyException);
            }
            catch (Exception exception)
            {
                var failedLocationServiceException =
                    new FailedLocationServiceException(
                        message: "Failed location service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedLocationServiceException);
            }
        }

        private async ValueTask<LocationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var locationValidationException =
                new LocationValidationException(
                    message: "Location validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationValidationException);

            return locationValidationException;
        }

        private async ValueTask<LocationDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var locationDependencyValidationException =
                new LocationDependencyValidationException(
                    message: "Location dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationDependencyValidationException);

            return locationDependencyValidationException;
        }

        private async ValueTask<LocationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var locationDependencyException =
                new LocationDependencyException(
                    message: "Location dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationDependencyException);

            return locationDependencyException;
        }

        private async ValueTask<LocationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var locationServiceException =
                new LocationServiceException(
                    message: "Location service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationServiceException);

            return locationServiceException;
        }
    }
}
