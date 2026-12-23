// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Processings.GeofenceAlerts.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Processings.GeofenceAlerts
{
    internal partial class GeofenceAlertProcessingService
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
            catch (NullGeofenceAlertRequestException nullGeofenceAlertRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullGeofenceAlertRequestException);
            }
            catch (InvalidGeofenceAlertRequestException invalidGeofenceAlertRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidGeofenceAlertRequestException);
            }
        }

        private async ValueTask<GeofenceAlertProcessingValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var geofenceAlertProcessingValidationException =
                new GeofenceAlertProcessingValidationException(
                    message: "Geofence alert processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofenceAlertProcessingValidationException);

            return geofenceAlertProcessingValidationException;
        }
    }
}
