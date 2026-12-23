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
            catch (NullVehicleLocationFeedException nullVehicleLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullVehicleLocationFeedException);
            }
            catch (InvalidVehicleLocationFeedException invalidVehicleLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidVehicleLocationFeedException);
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
    }
}
