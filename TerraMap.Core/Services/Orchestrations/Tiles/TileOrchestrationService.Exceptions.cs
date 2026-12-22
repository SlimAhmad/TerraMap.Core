// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Orchestrations.Tiles
{
    internal partial class TileOrchestrationService
    {
        private delegate ValueTask<Tile> ReturningTileFunction();

        private async ValueTask<Tile> TryCatch(
            ReturningTileFunction returningTileFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningTileFunction();
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutTileOrchestrationException =
                    new TimeoutTileOrchestrationException(
                        message: "Failed tile orchestration timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTileOrchestrationException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullTileOrchestrationException nullTileOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTileOrchestrationException);
            }
            catch (Exception exception)
                when (exception is TileValidationException
                    or TileDependencyValidationException
                    or TileMemoryCacheValidationException
                    or TileStorageValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    exception.InnerException as Xeption);
            }
            catch (Exception exception)
                when (exception is TileDependencyException
                    or TileServiceException
                    or TileMemoryCacheDependencyException
                    or TileMemoryCacheServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    exception.InnerException as Xeption);
            }
            catch (Exception exception)
            {
                var failedTileOrchestrationServiceException =
                    new FailedTileOrchestrationServiceException(
                        message: "Failed tile orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTileOrchestrationServiceException);
            }
        }

        private async ValueTask<TileOrchestrationValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tileOrchestrationValidationException =
                new TileOrchestrationValidationException(
                    message: "Tile orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileOrchestrationValidationException);

            return tileOrchestrationValidationException;
        }

        private async ValueTask<TileOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var tileOrchestrationDependencyValidationException =
                new TileOrchestrationDependencyValidationException(
                    message: "Tile orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileOrchestrationDependencyValidationException);

            return tileOrchestrationDependencyValidationException;
        }

        private async ValueTask<TileOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tileOrchestrationDependencyException =
                new TileOrchestrationDependencyException(
                    message: "Tile orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileOrchestrationDependencyException);

            return tileOrchestrationDependencyException;
        }

        private async ValueTask<TileOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var tileOrchestrationServiceException =
                new TileOrchestrationServiceException(
                    message: "Tile orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileOrchestrationServiceException);

            return tileOrchestrationServiceException;
        }
    }
}
