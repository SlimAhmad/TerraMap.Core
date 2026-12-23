// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Navigation.Models.Services.Foundations.Locations.Exceptions;
using TerraMap.Navigation.Models.Services.Processings.Locations.Exceptions;
using Xeptions;

namespace TerraMap.Navigation.Services.Processings.Locations
{
    internal partial class LocationProcessingService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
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
    }
}
