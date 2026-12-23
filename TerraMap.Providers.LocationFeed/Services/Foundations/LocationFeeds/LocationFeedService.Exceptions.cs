// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Services.Foundations.LocationFeeds
{
    internal partial class LocationFeedService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullLocationFeedException nullLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullLocationFeedException);
            }
            catch (InvalidLocationFeedException invalidLocationFeedException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidLocationFeedException);
            }
            catch (NullLocationFeedRequestException nullLocationFeedRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullLocationFeedRequestException);
            }
        }

        private async ValueTask<LocationFeedValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var locationFeedValidationException =
                new LocationFeedValidationException(
                    message: "Location feed validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(locationFeedValidationException);

            return locationFeedValidationException;
        }
    }
}
