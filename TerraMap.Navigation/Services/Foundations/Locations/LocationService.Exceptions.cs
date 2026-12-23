// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Abstractions.Locations;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Foundations.Locations
{
    internal partial class LocationService
    {
        private delegate ValueTask<Location> ReturningLocationFunction();

        private async ValueTask<Location> TryCatch(
            ReturningLocationFunction returningLocationFunction)
        {
            try
            {
                return await returningLocationFunction();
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
    }
}
