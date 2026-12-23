// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;

namespace TerraMap.Rendering.Skia
{
    /// <summary>
    /// Defines a map renderer that draws on a SkiaSharp canvas. The UI control that owns the
    /// canvas calls the members that <see cref="IMapRenderer"/> doesn't have.
    /// </summary>
    public interface ICanvasMapRenderer : IMapRenderer
    {
        /// <summary>
        /// Occurs when the map must be drawn again. It can be raised on any thread.
        /// </summary>
        event EventHandler Invalidated;

        /// <summary>
        /// Draws the map, in device-independent pixels, at the origin of the canvas. Only one
        /// drawing runs at a time.
        /// </summary>
        ValueTask DrawAsync(SKCanvas canvas, CancellationToken cancellationToken = default);

        /// <summary>
        /// Moves the map by a distance in device-independent pixels, as when the user drags it.
        /// </summary>
        ValueTask PanAsync(double deltaX, double deltaY, CancellationToken cancellationToken = default);

        /// <summary>
        /// Changes the zoom level while the position under a point stays in place.
        /// </summary>
        ValueTask ZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds degrees to the bearing while the position under a point stays in place. More than 0
        /// turns the map counterclockwise.
        /// </summary>
        ValueTask RotateAsync(
            ScreenPoint screenPoint,
            double bearingDelta,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Raises <see cref="IMapRenderer.FeatureTapped"/> if a feature that can be tapped is at a point.
        /// </summary>
        ValueTask TapAsync(ScreenPoint screenPoint, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the position on the earth that a point shows.
        /// </summary>
        ValueTask<Coordinate> RetrieveCoordinateAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves the credits that must be visible for the layers on the screen.
        /// </summary>
        ValueTask<List<string>> RetrieveAttributionsAsync(CancellationToken cancellationToken = default);
    }
}
