// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Surfaces.Exceptions;
using TerraMap.Rendering.MapLibre.Models.Services.Orchestrations.Maps.Exceptions;
using Xeptions;

namespace TerraMap.Rendering.MapLibre.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService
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
            catch (Exception exception)
                when (exception is SceneValidationException
                    or SceneDependencyValidationException
                    or SurfaceValidationException
                    or MapTileValidationException
                    or MapTileDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    exception.InnerException as Xeption);
            }
            catch (Exception exception)
                when (exception is SceneDependencyException
                    or SceneServiceException
                    or SurfaceServiceException
                    or MapTileDependencyException
                    or MapTileServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    exception.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedMapOrchestrationServiceException =
                    new FailedMapOrchestrationServiceException(
                        message: "Failed map orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedMapOrchestrationServiceException);
            }
        }

        private async ValueTask<MapOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var mapOrchestrationDependencyValidationException =
                new MapOrchestrationDependencyValidationException(
                    message: "Map orchestration dependency validation error occurred, " +
                        "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapOrchestrationDependencyValidationException);

            return mapOrchestrationDependencyValidationException;
        }

        private async ValueTask<MapOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var mapOrchestrationDependencyException =
                new MapOrchestrationDependencyException(
                    message: "Map orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapOrchestrationDependencyException);

            return mapOrchestrationDependencyException;
        }

        private async ValueTask<MapOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var mapOrchestrationServiceException =
                new MapOrchestrationServiceException(
                    message: "Map orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(mapOrchestrationServiceException);

            return mapOrchestrationServiceException;
        }
    }
}
