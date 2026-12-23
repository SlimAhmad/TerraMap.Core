// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.Trips
{
    internal partial class TripProcessingService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (InvalidTripProcessingException invalidTripProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTripProcessingException);
            }
            catch (TripValidationException tripValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    tripValidationException.InnerException as Xeption);
            }
        }

        private async ValueTask<TripProcessingValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tripProcessingValidationException =
                new TripProcessingValidationException(
                    message: "Trip processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripProcessingValidationException);

            return tripProcessingValidationException;
        }

        private async ValueTask<TripProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tripProcessingDependencyValidationException =
                new TripProcessingDependencyValidationException(
                    message: "Trip processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripProcessingDependencyValidationException);

            return tripProcessingDependencyValidationException;
        }
    }
}
