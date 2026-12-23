// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Core.Models.Services.Foundations.GeofencePresences.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.GeofencePresences
{
    internal partial class GeofencePresenceService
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
            catch (InvalidGeofencePresenceException invalidGeofencePresenceException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidGeofencePresenceException);
            }
        }

        private async ValueTask<GeofencePresenceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var geofencePresenceValidationException =
                new GeofencePresenceValidationException(
                    message: "Geofence presence validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(geofencePresenceValidationException);

            return geofencePresenceValidationException;
        }
    }
}
