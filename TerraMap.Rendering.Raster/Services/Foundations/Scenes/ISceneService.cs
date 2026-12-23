// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal interface ISceneService
    {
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

        ValueTask<MapStyle> RetrieveStyleByTypeAsync(
            MapStyleType mapStyleType,
            CancellationToken cancellationToken = default);

        ValueTask ModifyStyleAsync(SceneStyle sceneStyle, CancellationToken cancellationToken = default);

        ValueTask AddOrModifySourceAsync(SceneSource sceneSource, CancellationToken cancellationToken = default);
        ValueTask RemoveSourceByIdAsync(string mapSourceId, CancellationToken cancellationToken = default);
        ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default);
        ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default);
        ValueTask<Scene> RetrieveSceneAsync(CancellationToken cancellationToken = default);

        ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);

        ValueTask<ScreenPoint?> RetrieveScreenPointByAnchorAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default);

        ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default);
    }
}
