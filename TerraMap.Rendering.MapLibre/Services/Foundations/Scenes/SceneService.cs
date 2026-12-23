// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Brokers.Loggings;
using TerraMap.Rendering.MapLibre.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Rendering.MapLibre.Services.Foundations.Scenes
{
    internal partial class SceneService : ISceneService
    {
        private const double DefaultMaximumZoom = 22;
        private const double DefaultMaximumPitch = 60;
        private const double MaximumPitch = 85;
        private readonly IMapLibreBroker mapLibreBroker;
        private readonly ILoggingBroker loggingBroker;

        public SceneService(IMapLibreBroker mapLibreBroker, ILoggingBroker loggingBroker)
        {
            this.mapLibreBroker = mapLibreBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask ListenToRedrawsAsync(
            Action redrawHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(redrawHandler, name: "Redraw handler");
            await this.mapLibreBroker.ListenToRedrawsAsync(redrawHandler);
        },
        cancellationToken);

        public ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileFailureHandler, name: "Tile failure handler");
            await this.mapLibreBroker.ListenToTileFailuresAsync(tileFailureHandler);
        },
        cancellationToken);

        public ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileRequestHandler, name: "Tile request handler");
            await this.mapLibreBroker.ListenToTileRequestsAsync(tileRequestHandler);
        },
        cancellationToken);

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapStateOnAdd(mapState);
            MapViewport mapViewport = CreateDrawableViewport(mapState.Viewport);

            if (await this.mapLibreBroker.SelectIsMapCreatedAsync())
            {
                await this.mapLibreBroker.UpdateViewportAsync(mapViewport);
            }
            else
            {
                await this.mapLibreBroker.InsertMapAsync(mapViewport);
            }

            await this.mapLibreBroker.UpdateStyleAsync();

            await this.mapLibreBroker.UpdateLimitsAsync(
                mapState.Constraints ?? CreateDefaultConstraints(),
                mapState.Padding ?? new MapPadding());

            await this.mapLibreBroker.UpdateCameraAsync(mapState.Camera, new CameraTransition());
        },
        cancellationToken);

        public ValueTask ModifyViewportAsync(
            MapViewport mapViewport,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapViewportOnModify(mapViewport);
            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateViewportAsync(CreateDrawableViewport(mapViewport));
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapCameraOnModify(mapCamera, cameraTransition);
            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateCameraAsync(mapCamera, cameraTransition ?? new CameraTransition());

            return await this.mapLibreBroker.SelectCameraAsync();
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraByPanAsync(
            double deltaX,
            double deltaY,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNumbers((deltaX, nameof(deltaX)), (deltaY, nameof(deltaY)));
            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateCameraByPanAsync(deltaX, deltaY);

            return await this.mapLibreBroker.SelectCameraAsync();
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraByZoomAsync(
            ScreenPoint screenPoint,
            double zoomDelta,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateNumbers(
                (screenPoint.X, nameof(ScreenPoint.X)),
                (screenPoint.Y, nameof(ScreenPoint.Y)),
                (zoomDelta, nameof(zoomDelta)));

            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateCameraByZoomAsync(screenPoint, zoomDelta);

            return await this.mapLibreBroker.SelectCameraAsync();
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraByRotationAsync(
            ScreenPoint screenPoint,
            double bearingDelta,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            ValidateNumbers(
                (screenPoint.X, nameof(ScreenPoint.X)),
                (screenPoint.Y, nameof(ScreenPoint.Y)),
                (bearingDelta, nameof(bearingDelta)));

            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateCameraByRotationAsync(screenPoint, bearingDelta);

            return await this.mapLibreBroker.SelectCameraAsync();
        },
        cancellationToken);

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();

            return await this.mapLibreBroker.SelectCameraAsync();
        },
        cancellationToken);

        public ValueTask AddOrModifySourceAsync(
            SceneSource sceneSource,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneSourceOnAddOrModify(sceneSource);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapLibreBroker.SelectAllSourcesAsync();
            ValidateSourceKindIsUnchanged(sceneSources, sceneSource.Source);

            if (sceneSources.ContainsKey(sceneSource.Source.Id) is false)
            {
                await this.mapLibreBroker.InsertSourceAsync(sceneSource);
            }
            else if (sceneSource.Source.Type is MapSourceType.Features)
            {
                await this.mapLibreBroker.UpdateSourceFeaturesAsync(sceneSource);
            }
            else
            {
                await this.mapLibreBroker.UpdateSourceAsync(sceneSource);
            }
        },
        cancellationToken);

        public ValueTask RemoveSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateId(mapSourceId);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapLibreBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapSourceId);
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();
            ValidateSourceIsNotUsed(mapLayers, mapSourceId);
            await this.mapLibreBroker.DeleteSourceByIdAsync(mapSourceId);
        },
        cancellationToken);

        public ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapLayerOnAddOrModify(mapLayer);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapLibreBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapLayer.SourceId);
            ValidateLayerFitsSource(mapLayer, sceneSources[mapLayer.SourceId]);
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();
            string nextMapLayerId = GetNextLayerId(mapLayers, mapLayer);
            MapLayer maybeMapLayer = mapLayers.Find(layer => layer.Id == mapLayer.Id);

            if (maybeMapLayer is null)
            {
                await this.mapLibreBroker.InsertLayerAsync(mapLayer, nextMapLayerId);
            }
            else
            {
                await ReplaceLayerAsync(mapLayers, maybeMapLayer, mapLayer, nextMapLayerId);
            }
        },
        cancellationToken);

        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateId(mapLayerId);
            await ValidateMapIsCreatedAsync();
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();
            ValidateLayerExists(mapLayers, mapLayerId);
            await this.mapLibreBroker.DeleteLayerByIdAsync(mapLayerId);
        },
        cancellationToken);

        public ValueTask AddOrModifyImageAsync(
            SceneImage sceneImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneImageOnAddOrModify(sceneImage);
            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateImageAsync(sceneImage);
        },
        cancellationToken);

        public ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNumbers((screenPoint.X, nameof(ScreenPoint.X)), (screenPoint.Y, nameof(ScreenPoint.Y)));
            await ValidateMapIsCreatedAsync();

            return await this.mapLibreBroker.SelectCoordinateAsync(screenPoint);
        },
        cancellationToken);

        public ValueTask<ScreenPoint?> RetrieveScreenPointByAnchorAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapAnchor(mapAnchor);
            await ValidateMapIsCreatedAsync();
            Coordinate maybeCoordinate = await FindCoordinateAsync(mapAnchor);

            return maybeCoordinate is null
                ? default(ScreenPoint?)
                : await this.mapLibreBroker.SelectScreenPointAsync(maybeCoordinate);
        },
        cancellationToken);

        public ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNumbers((screenPoint.X, nameof(ScreenPoint.X)), (screenPoint.Y, nameof(ScreenPoint.Y)));
            await ValidateMapIsCreatedAsync();
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();

            List<string> hitTestableLayerIds =
                mapLayers.Where(layer => layer.IsHitTestable && layer.Type is not MapLayerType.Raster)
                    .Select(layer => layer.Id)
                        .ToList();

            List<SceneFeature> sceneFeatures =
                await this.mapLibreBroker.SelectFeaturesAsync(screenPoint, hitTestableLayerIds);

            SceneFeature maybeSceneFeature = sceneFeatures.Find(feature => feature.FeatureId is not null);

            if (maybeSceneFeature is not null)
            {
                maybeSceneFeature.Coordinate = await this.mapLibreBroker.SelectCoordinateAsync(screenPoint);
            }

            return maybeSceneFeature;
        },
        cancellationToken);

        public ValueTask<List<string>> RetrieveAttributionsAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();
            List<string> styleAttributions = await this.mapLibreBroker.SelectStyleAttributionsAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapLibreBroker.SelectAllSourcesAsync();
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();

            IEnumerable<string> layerAttributions =
                mapLayers.Where(layer => layer.IsVisible)
                    .OrderBy(layer => layer.Order)
                        .ThenBy(layer => layer.Id, StringComparer.Ordinal)
                            .Select(layer => GetAttribution(sceneSources[layer.SourceId]));

            return styleAttributions.Concat(layerAttributions)
                .Where(attribution => !string.IsNullOrWhiteSpace(attribution))
                    .Distinct()
                        .ToList();
        },
        cancellationToken);

        public ValueTask<SceneImage> RetrieveFrameAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();

            return await this.mapLibreBroker.SelectFrameAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveStateAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.mapLibreBroker.DeleteMapAsync();
        },
        cancellationToken);

        private async ValueTask ReplaceLayerAsync(
            List<MapLayer> mapLayers,
            MapLayer currentMapLayer,
            MapLayer newMapLayer,
            string nextMapLayerId)
        {
            await this.mapLibreBroker.DeleteLayerByIdAsync(currentMapLayer.Id);

            try
            {
                await this.mapLibreBroker.InsertLayerAsync(newMapLayer, nextMapLayerId);
            }
            catch (Exception)
            {
                await this.mapLibreBroker.InsertLayerAsync(
                    currentMapLayer,
                    GetNextLayerId(mapLayers, currentMapLayer));

                throw;
            }
        }

        private static string GetNextLayerId(List<MapLayer> mapLayers, MapLayer mapLayer)
        {
            return mapLayers.Where(layer => layer.Id != mapLayer.Id && CompareLayers(layer, mapLayer) > 0)
                .Order(Comparer<MapLayer>.Create(CompareLayers))
                    .FirstOrDefault()?.Id;
        }

        private static int CompareLayers(MapLayer firstMapLayer, MapLayer secondMapLayer)
        {
            return firstMapLayer.Order == secondMapLayer.Order
                ? string.CompareOrdinal(firstMapLayer.Id, secondMapLayer.Id)
                : firstMapLayer.Order.CompareTo(secondMapLayer.Order);
        }

        private static string GetAttribution(SceneSource sceneSource) =>
            sceneSource.Source.Attribution ?? sceneSource.TileCapabilities?.Attribution;

        private static MapViewport CreateDrawableViewport(MapViewport mapViewport)
        {
            return new MapViewport
            {
                Width = Math.Max(Math.Ceiling(mapViewport.Width), 1),
                Height = Math.Max(Math.Ceiling(mapViewport.Height), 1),
                PixelRatio = mapViewport.PixelRatio
            };
        }

        private static CameraConstraints CreateDefaultConstraints()
        {
            return new CameraConstraints
            {
                MaximumZoom = DefaultMaximumZoom,
                MaximumPitch = DefaultMaximumPitch
            };
        }

        private async ValueTask<Coordinate> FindCoordinateAsync(MapAnchor mapAnchor)
        {
            if (mapAnchor.Coordinate is not null)
            {
                return mapAnchor.Coordinate;
            }

            Dictionary<string, SceneSource> sceneSources = await this.mapLibreBroker.SelectAllSourcesAsync();

            MapFeature maybeMapFeature = sceneSources.GetValueOrDefault(mapAnchor.SourceId)?.Source.Features?
                .Find(mapFeature => mapFeature.Id == mapAnchor.FeatureId);

            return maybeMapFeature?.Geometry as Coordinate;
        }
    }
}
