// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.Mapbox.Services.Orchestrations.Maps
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

        ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default);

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

        ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default);
        ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default);
        ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);

        ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        ValueTask<ScreenPoint?> RetrieveScreenPointByAnchorAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default);

        ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        ValueTask RemoveMapAsync(CancellationToken cancellationToken = default);
    }
}
