// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Trips.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Foundations.Trips
{
    internal partial class TripService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullTripException nullTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTripException);
            }
            catch (InvalidTripException invalidTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTripException);
            }
            catch (NotFoundTripException notFoundTripException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundTripException);
            }
        }

        private async ValueTask<TripValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tripValidationException =
                new TripValidationException(
                    message: "Trip validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tripValidationException);

            return tripValidationException;
        }
    }
}
