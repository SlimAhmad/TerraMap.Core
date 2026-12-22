// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions;
using Xeptions;

namespace TerraMap.Core.Services.Foundations.TileMemoryCaches
{
    internal partial class TileMemoryCacheService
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

                var timeoutTileMemoryCacheException =
                    new TimeoutTileMemoryCacheException(
                        message: "Failed tile memory cache timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutTileMemoryCacheException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (NullTileMemoryCacheException nullTileMemoryCacheException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullTileMemoryCacheException);
            }
            catch (InvalidTileMemoryCacheException invalidTileMemoryCacheException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTileMemoryCacheException);
            }
        }

        private async ValueTask<TileMemoryCacheValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var tileMemoryCacheValidationException =
                new TileMemoryCacheValidationException(
                    message: "Tile memory cache validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileMemoryCacheValidationException);

            return tileMemoryCacheValidationException;
        }

        private async ValueTask<TileMemoryCacheDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var tileMemoryCacheDependencyException =
                new TileMemoryCacheDependencyException(
                    message: "Tile memory cache dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(tileMemoryCacheDependencyException);

            return tileMemoryCacheDependencyException;
        }
    }
}
