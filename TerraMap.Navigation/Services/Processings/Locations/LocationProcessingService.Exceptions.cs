// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Locations.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.Locations
{
    internal partial class LocationProcessingService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutLocationProcessingException =
                    new TimeoutLocationProcessingException(
                        message: "Failed location processing timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutLocationProcessingException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (LocationValidationException locationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    locationValidationException.InnerException as Xeption);
            }
            catch (LocationDependencyValidationException locationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    locationDependencyValidationException.InnerException as Xeption);
            }
            catch (LocationDependencyException locationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationDependencyException.InnerException as Xeption);
            }
            catch (LocationServiceException locationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    locationServiceException.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedLocationProcessingServiceException =
                    new FailedLocationProcessingServiceException(
                        message: "Failed location processing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedLocationProcessingServiceException);
            }
        }

        private async ValueTask<LocationProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var locationProcessingDependencyValidationException =
                new LocationProcessingDependencyValidationException(
                    message: "Location processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationProcessingDependencyValidationException);

            return locationProcessingDependencyValidationException;
        }

        private async ValueTask<LocationProcessingDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var locationProcessingDependencyException =
                new LocationProcessingDependencyException(
                    message: "Location processing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationProcessingDependencyException);

            return locationProcessingDependencyException;
        }

        private async ValueTask<LocationProcessingServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var locationProcessingServiceException =
                new LocationProcessingServiceException(
                    message: "Location processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationProcessingServiceException);

            return locationProcessingServiceException;
        }
    }
}
