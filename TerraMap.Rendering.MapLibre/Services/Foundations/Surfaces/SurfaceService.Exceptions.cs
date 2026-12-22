// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Surfaces
{
    internal partial class SurfaceService
    {
        private delegate ValueTask ReturningNothingFunction();
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask TryCatch(
            ReturningNothingFunction returningNothingFunction,
            CancellationToken cancellationToken)
        {
            await TryCatch(
                async () =>
                {
                    await returningNothingFunction();

                    return true;
                },
                cancellationToken);
        }

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NullSurfaceException nullSurfaceException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSurfaceException);
            }
            catch (InvalidSurfaceException invalidSurfaceException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSurfaceException);
            }
            catch (Exception exception)
            {
                var failedSurfaceServiceException =
                    new FailedSurfaceServiceException(
                        message: "Failed surface service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSurfaceServiceException);
            }
        }

        private async ValueTask<SurfaceValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var surfaceValidationException =
                new SurfaceValidationException(
                    message: "Surface validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(surfaceValidationException);

            return surfaceValidationException;
        }

        private async ValueTask<SurfaceServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var surfaceServiceException =
                new SurfaceServiceException(
                    message: "Surface service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(surfaceServiceException);

            return surfaceServiceException;
        }
    }
}
