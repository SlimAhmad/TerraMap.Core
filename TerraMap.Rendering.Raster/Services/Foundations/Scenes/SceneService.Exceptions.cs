// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService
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
            catch (NullSceneException nullSceneException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSceneException);
            }
            catch (InvalidSceneException invalidSceneException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSceneException);
            }
            catch (NotFoundSceneException notFoundSceneException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundSceneException);
            }
            catch (NotSupportedSceneException notSupportedSceneException)
            {
                throw await CreateAndLogValidationExceptionAsync(notSupportedSceneException);
            }
            catch (Exception exception)
            {
                var failedSceneServiceException =
                    new FailedSceneServiceException(
                        message: "Failed scene service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSceneServiceException);
            }
        }

        private async ValueTask<SceneValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var sceneValidationException =
                new SceneValidationException(
                    message: "Scene validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(sceneValidationException);

            return sceneValidationException;
        }

        private async ValueTask<SceneServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var sceneServiceException =
                new SceneServiceException(
                    message: "Scene service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(sceneServiceException);

            return sceneServiceException;
        }
    }
}
