// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.VehicleLocationFeeds
{
    internal partial class VehicleLocationFeedService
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

                var timeoutVehicleLocationFeedException =
                    new TimeoutVehicleLocationFeedException(
                        message: "Failed vehicle location feed timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutVehicleLocationFeedException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullVehicleLocationFeedException nullVehicleLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVehicleLocationFeedException);
            }
            catch (NullVehicleLocationFeedRequestException nullVehicleLocationFeedRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVehicleLocationFeedRequestException);
            }
            catch (InvalidVehicleLocationFeedException invalidVehicleLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidVehicleLocationFeedException);
            }

            catch (Exception exception)
            {
                var failedVehicleLocationFeedServiceException =
                    new FailedVehicleLocationFeedServiceException(
                        message: "Failed vehicle location feed service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedVehicleLocationFeedServiceException);
            }
        }

        private async ValueTask<VehicleLocationFeedValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var vehicleLocationFeedValidationException =
                new VehicleLocationFeedValidationException(
                    message: "Vehicle location feed validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationFeedValidationException);

            return vehicleLocationFeedValidationException;
        }

        private async ValueTask<VehicleLocationFeedDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var vehicleLocationFeedDependencyException =
                new VehicleLocationFeedDependencyException(
                    message: "Vehicle location feed dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationFeedDependencyException);

            return vehicleLocationFeedDependencyException;
        }

        private async ValueTask<VehicleLocationFeedServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var vehicleLocationFeedServiceException =
                new VehicleLocationFeedServiceException(
                    message: "Vehicle location feed service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(vehicleLocationFeedServiceException);

            return vehicleLocationFeedServiceException;
        }
    }
}
