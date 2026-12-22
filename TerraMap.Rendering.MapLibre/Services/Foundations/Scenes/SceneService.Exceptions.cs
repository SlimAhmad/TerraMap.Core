// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Maplibre.NativeFfi;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Scenes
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
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSceneException =
                    new TimeoutSceneException(
                        message: "Failed scene timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutSceneException);
            }
            catch (OperationCanceledException)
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
            catch (MaplibreException maplibreException)
                when (maplibreException.Status is Status.InvalidArgument or Status.NotFound or Status.AlreadyExists)
            {
                var rejectedSceneException =
                    new RejectedSceneException(
                        message: $"MapLibre rejected the change: {maplibreException.Diagnostic}",
                        innerException: maplibreException,
                        data: maplibreException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(rejectedSceneException);
            }
            catch (Exception exception)
                when (exception is DllNotFoundException or AbiVersionMismatchException)
            {
                FailedSceneDependencyException failedSceneDependencyException =
                    CreateFailedDependencyException(exception);

                throw await CreateAndLogCriticalDependencyExceptionAsync(failedSceneDependencyException);
            }
            catch (MaplibreException maplibreException)
            {
                FailedSceneDependencyException failedSceneDependencyException =
                    CreateFailedDependencyException(maplibreException);

                throw await CreateAndLogDependencyExceptionAsync(failedSceneDependencyException);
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

        private static FailedSceneDependencyException CreateFailedDependencyException(Exception exception)
        {
            return new FailedSceneDependencyException(
                message: "Failed scene dependency error occurred, contact support.",
                innerException: exception,
                data: exception.Data);
        }

        private async ValueTask<SceneDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var sceneDependencyValidationException =
                new SceneDependencyValidationException(
                    message: "Scene dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(sceneDependencyValidationException);

            return sceneDependencyValidationException;
        }

        private async ValueTask<SceneDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var sceneDependencyException =
                new SceneDependencyException(
                    message: "Scene dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(sceneDependencyException);

            return sceneDependencyException;
        }

        private async ValueTask<SceneDependencyException> CreateAndLogCriticalDependencyExceptionAsync(
            Xeption exception)
        {
            var sceneDependencyException =
                new SceneDependencyException(
                    message: "Scene dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(sceneDependencyException);

            return sceneDependencyException;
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
