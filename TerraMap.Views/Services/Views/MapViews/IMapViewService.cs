// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Views.Models.Views.MapViews;
using TerraMap.Views.Models.Views.MapViews.Exceptions;

namespace TerraMap.Views.Services.Views.MapViews
{
    /// <summary>
    /// Defines the view service of the map component.
    /// </summary>
    public interface IMapViewService
    {
        /// <summary>
        /// Retrieves the source and the layer that show the tiles of the registered tile provider.
        /// </summary>
        /// <param name="mapSourceId">
        /// The id under which the renderer knows the tile client.
        /// </param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The tiles to show.</returns>
        /// <exception cref="MapViewValidationException">
        /// Thrown when the id is empty, or when the client has no tile provider.
        /// </exception>
        /// <exception cref="MapViewDependencyException">
        /// Thrown when the client fails or times out.
        /// </exception>
        /// <exception cref="MapViewServiceException">
        /// Thrown when an unexpected fault occurs in the service.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// Thrown when <paramref name="cancellationToken"/> is cancelled.
        /// </exception>
        ValueTask<MapView> RetrieveMapViewAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default);
    }
}
