// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Defines a map renderer that tells where places are on the screen, so that controls such as
    /// popups and pins can stay at them.
    /// </summary>
    public interface IOverlayMapRenderer : IMapRenderer
    {
        /// <summary>
        /// Occurs when places can be at other points of the screen than before, because the camera, the
        /// size of the map or a feature changed. It can be raised on any thread.
        /// </summary>
        event EventHandler PlacesMoved;

        /// <summary>
        /// Retrieves the point that shows a place, which can be outside the map. The result is null if
        /// the map has no such feature, or if the feature isn't a point.
        /// </summary>
        ValueTask<ScreenPoint?> RetrieveScreenPointAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the position on the earth that a point shows.
        /// </summary>
        ValueTask<Coordinate> RetrieveCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);
    }
}
