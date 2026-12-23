// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.OfflineRegions;
using TerraMap.Core.Models.Clients.OfflineRegions.Exceptions;

namespace TerraMap.Core.Clients.OfflineRegions
{
    /// <summary>
    /// Defines the client for maps that work without a network.
    /// </summary>
    public interface IOfflineRegionClient
    {
        /// <summary>
        /// Downloads the tiles of a region, so that the map works there without a network. A download
        /// that failed or was cancelled continues where it stopped when it is started again.
        /// </summary>
        /// <param name="offlineRegion">
        /// The region to download. Its id, name, bounds and zoom levels must be set.
        /// </param>
        /// <param name="progress">Where to report the region after every 100 tiles, or null.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The region, with the number of its tiles.</returns>
        /// <exception cref="OfflineRegionClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when no region has the given id.
        /// </exception>
        /// <exception cref="OfflineRegionClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="OfflineRegionClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<OfflineRegion> DownloadOfflineRegionAsync(
            OfflineRegion offlineRegion,
            IProgress<OfflineRegion> progress,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the regions that were downloaded, complete or not.
        /// </summary>

        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The regions, or an empty list if there are none.</returns>
        /// <exception cref="OfflineRegionClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when no region has the given id.
        /// </exception>
        /// <exception cref="OfflineRegionClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="OfflineRegionClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<List<OfflineRegion>> RetrieveAllOfflineRegionsAsync(
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a region and those of its tiles that no other region needs.
        /// </summary>
        /// <param name="offlineRegionId">The id of the region to remove.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The removed region.</returns>
        /// <exception cref="OfflineRegionClientValidationException">
        /// Thrown when the request is invalid, not supported or rejected, or when no region has the given id.
        /// </exception>
        /// <exception cref="OfflineRegionClientDependencyException">
        /// Thrown when a provider fails, times out or can't be reached.
        /// </exception>
        /// <exception cref="OfflineRegionClientServiceException">
        /// Thrown when an unexpected fault occurs in the client.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<OfflineRegion> RemoveOfflineRegionByIdAsync(
            Guid offlineRegionId,
            CancellationToken cancellationToken = default);
    }
}
