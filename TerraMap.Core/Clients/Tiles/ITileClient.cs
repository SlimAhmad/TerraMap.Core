// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading.Tasks;
using System.Threading;
using System;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Models.Clients.Tiles.Exceptions;

namespace TerraMap.Core.Clients.Tiles
{
    /// <summary>
    /// Defines the client for tiles.
    /// </summary>
    public interface ITileClient
    {
        /// <summary>
        /// Retrieves one map tile from the registered tile provider.
        /// </summary>
        /// <param name="tileCoordinate">The address of the tile.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The tile.</returns>
        /// <exception cref="TileClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when nothing is found.
        /// </exception>
        /// <exception cref="TileClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="TileClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<Tile> RetrieveTileAsync(
            TileCoordinate tileCoordinate,
            CancellationToken cancellationToken = default);
    }
}
