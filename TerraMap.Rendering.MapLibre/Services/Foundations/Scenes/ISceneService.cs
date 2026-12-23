// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Scenes
{
    internal interface ISceneService
    {
        ValueTask ListenToRedrawsAsync(Action redrawHandler, CancellationToken cancellationToken = default);
        ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default);
        ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler,
            CancellationToken cancellationToken = default);
        ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default);
        ValueTask ModifyViewportAsync(MapViewport mapViewport, CancellationToken cancellationToken = default);
        ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default);
        ValueTask<MapCamera> ModifyCameraByPanAsync(
            double deltaX,
            double deltaY,
            CancellationToken cancellationToken = default);
        ValueTask<MapCamera> ModifyCameraByZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default);
        ValueTask<MapCamera> ModifyCameraByRotationAsync(
            ScreenPoint screenPoint,
            double bearingDelta,
            CancellationToken cancellationToken = default);
        ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default);
        ValueTask<MapStyle> RetrieveStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default);

        ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default);

        ValueTask AddOrModifySourceAsync(SceneSource sceneSource, CancellationToken cancellationToken = default);
        ValueTask RemoveSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default);
        ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default);
        ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default);
        ValueTask AddOrModifyImageAsync(SceneImage sceneImage, CancellationToken cancellationToken = default);
        ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);
        ValueTask<ScreenPoint?> RetrieveScreenPointByAnchorAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default);
        ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);
        ValueTask<List<string>> RetrieveAttributionsAsync(CancellationToken cancellationToken = default);
        ValueTask<SceneImage> RetrieveFrameAsync(CancellationToken cancellationToken = default);
        ValueTask RemoveStateAsync(CancellationToken cancellationToken = default);
    }
}
