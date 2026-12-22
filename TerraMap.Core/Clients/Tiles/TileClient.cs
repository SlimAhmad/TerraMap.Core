// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Clients.Tiles.Exceptions;
using TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions;
using TerraMap.Core.Services.Orchestrations.Tiles;
using Xeptions;

namespace TerraMap.Core.Clients.Tiles
{
    internal class TileClient : ITileClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public TileClient(IServiceProvider serviceProvider) =>
            this.serviceScopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();

        public async ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await using AsyncServiceScope serviceScope =
                    this.serviceScopeFactory.CreateAsyncScope();

                ITileOrchestrationService tileOrchestrationService =
                    serviceScope.ServiceProvider.GetRequiredService<ITileOrchestrationService>();

                return await tileOrchestrationService.RetrieveTileAsync(tileCoordinate, cancellationToken);
            }
            catch (TileOrchestrationValidationException tileOrchestrationValidationException)
            {
                throw CreateTileClientValidationException(
                    tileOrchestrationValidationException.InnerException as Xeption);
            }
            catch (TileOrchestrationDependencyValidationException
                tileOrchestrationDependencyValidationException)
            {
                throw CreateTileClientValidationException(
                    tileOrchestrationDependencyValidationException.InnerException as Xeption);
            }
            catch (TileOrchestrationDependencyException tileOrchestrationDependencyException)
            {
                throw CreateTileClientDependencyException(
                    tileOrchestrationDependencyException.InnerException as Xeption);
            }
            catch (TileOrchestrationServiceException tileOrchestrationServiceException)
            {
                throw CreateTileClientDependencyException(
                    tileOrchestrationServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw CreateTileClientServiceException(exception);
            }
        }

        private static TileClientValidationException CreateTileClientValidationException(
            Xeption innerException)
        {
            return new TileClientValidationException(
                message: "Tile client validation error occurred, fix the errors and try again.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static TileClientDependencyException CreateTileClientDependencyException(
            Xeption innerException)
        {
            return new TileClientDependencyException(
                message: "Tile client dependency error occurred, contact support.",
                innerException: innerException,
                data: innerException.Data);
        }

        private static TileClientServiceException CreateTileClientServiceException(
            Exception exception)
        {
            Xeption innerException =
                exception as Xeption ?? new Xeption(exception.Message, exception);

            return new TileClientServiceException(
                message: "Tile client service error occurred, contact support.",
                innerException: innerException,
                data: exception.Data);
        }
    }
}
