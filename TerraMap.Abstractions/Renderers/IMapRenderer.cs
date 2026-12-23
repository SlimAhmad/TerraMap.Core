// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;

namespace TerraMap.Abstractions.Renderers
{
    /// <summary>
    /// Defines an engine that draws one map. A UI base component owns the renderer. Services
    /// never use it.
    /// </summary>
    /// <remarks>
    /// Every method takes a token that can cancel the operation. A method that needs a feature
    /// missing from <see cref="Capabilities"/> throws an exception that implements
    /// <see cref="Exceptions.IMapRendererValidationException"/>. Failures of the engine implement
    /// <see cref="Exceptions.IMapRendererDependencyException"/>, and unexpected faults implement
    /// <see cref="Exceptions.IMapRendererServiceException"/>.
    /// </remarks>
    public interface IMapRenderer : IAsyncDisposable
    {
        /// <summary>
        /// Occurs when the camera moved, by code or by the user.
        /// </summary>
        event EventHandler<MapCameraChangedEventArgs> CameraChanged;

        /// <summary>
        /// Occurs when the user taps a feature in a layer that can be tapped.
        /// </summary>
        event EventHandler<MapFeatureTappedEventArgs> FeatureTapped;

        /// <summary>
        /// Occurs when the user taps anywhere on the map, such as to choose a pickup point. If a
        /// feature is there, <see cref="FeatureTapped"/> occurs after it.
        /// </summary>
        event EventHandler<MapTappedEventArgs> MapTapped;

        /// <summary>
        /// Occurs when the user moves, zooms or turns the map by hand, and not when the app does. A map
        /// that follows a vehicle can let go then. It can occur many times during one gesture.
        /// </summary>
        event EventHandler MapGestured;

        /// <summary>
        /// Occurs when a tile of the app or of the map style can't be loaded, for example because the
        /// server refuses it. The place of the tile stays empty or blurred, so tell the user. It occurs
        /// once for each tile, not on the thread of the UI, and not for a tile that the server doesn't have.
        /// </summary>
        event EventHandler<MapTileFailedEventArgs> TileFailed;

        /// <summary>
        /// Gets the unique name of the renderer.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets what the renderer can draw.
        /// </summary>
        RendererCapabilities Capabilities { get; }

        /// <summary>
        /// Prepares the renderer. Call it once, before any other method.
        /// </summary>
        ValueTask InitializeAsync(MapState mapState, CancellationToken cancellationToken = default);

        /// <summary>
        /// Tells the renderer that the size of the map on the screen changed.
        /// </summary>
        ValueTask ResizeAsync(MapViewport mapViewport, CancellationToken cancellationToken = default);

        /// <summary>
        /// Moves the camera. A null transition jumps straight to the new position.
        /// </summary>
        ValueTask SetCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a source, or replaces the source with the same id.
        /// </summary>
        ValueTask AddOrUpdateSourceAsync(MapSource mapSource, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a source.
        /// </summary>
        ValueTask RemoveSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a layer, or replaces the layer with the same id.
        /// </summary>
        ValueTask AddOrUpdateLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes a layer.
        /// </summary>
        ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds an image that markers can use, or replaces the image with the same id.
        /// </summary>
        ValueTask AddOrUpdateImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);
    }
}
