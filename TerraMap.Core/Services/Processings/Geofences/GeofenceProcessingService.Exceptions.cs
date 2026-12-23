// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.Locations.Exceptions;
using TerraMap.Core.Models.Services.Processings.Geofences.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Processings.Geofences
{
    internal partial class GeofenceProcessingService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (InvalidGeofenceException invalidGeofenceException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidGeofenceException);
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

        private async ValueTask<GeofenceProcessingValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var geofenceProcessingValidationException =
                new GeofenceProcessingValidationException(
                    message: "Geofence processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceProcessingValidationException);

            return geofenceProcessingValidationException;
        }

        private async ValueTask<GeofenceProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var geofenceProcessingDependencyValidationException =
                new GeofenceProcessingDependencyValidationException(
                    message: "Geofence processing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceProcessingDependencyValidationException);

            return geofenceProcessingDependencyValidationException;
        }
    }
}
