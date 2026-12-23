// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Orchestrations.Maps
{
    internal interface IMapOrchestrationService
    {
        ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default);

        ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default);

        ValueTask ListenToGesturesAsync(
            Action gestureHandler,
            CancellationToken cancellationToken = default);

        ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default);

        ValueTask ListenToOverlayMovesAsync(
            Action<WebMapOverlayMovedEventArgs> overlayMoveHandler,
            CancellationToken cancellationToken = default);

        ValueTask ModifyElementAsync(
            ElementReference mapElement,
            CancellationToken cancellationToken = default);

        ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default);
        ValueTask RefreshSizeAsync(CancellationToken cancellationToken = default);

        ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default);

        ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default);

        ValueTask ModifyStyleAsync(MapStyle mapStyle, CancellationToken cancellationToken = default);

        ValueTask ModifyStyleOptionsAsync(
            MapStyleOptions mapStyleOptions,
            CancellationToken cancellationToken = default);

        ValueTask ModifyStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default);

        ValueTask AddOrModifySourceAsync(
            MapSource mapSource,
            CancellationToken cancellationToken = default);

        ValueTask RemoveSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default);

        ValueTask ModifyFeaturesAsync(
            string mapSourceId,
            List<MapFeature> mapFeatures,
            FeatureTransition featureTransition,
            CancellationToken cancellationToken = default);

        ValueTask RemoveFeaturesByIdsAsync(
            string mapSourceId,
            List<string> mapFeatureIds,
            CancellationToken cancellationToken = default);

        ValueTask TrimLineAsync(
            string mapSourceId,
            string mapFeatureId,
            double fraction,
            TimeSpan duration,
            CancellationToken cancellationToken = default);

        ValueTask FollowFeatureAsync(
            string mapSourceId,
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default);

        ValueTask StopFollowingAsync(CancellationToken cancellationToken = default);

        ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default);
        ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default);
        ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);

        ValueTask AddOrModifyOverlayAsync(
            WebMapOverlay webMapOverlay,
            CancellationToken cancellationToken = default);

        ValueTask RemoveOverlayByIdAsync(string webMapOverlayId, CancellationToken cancellationToken = default);

        ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        ValueTask RemoveMapAsync(CancellationToken cancellationToken = default);
    }
}
