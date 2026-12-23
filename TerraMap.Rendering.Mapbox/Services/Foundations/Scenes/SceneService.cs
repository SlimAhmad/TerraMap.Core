// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Rendering.MapLibre.Styles.Models;
using TerraMap.Rendering.Mapbox.Brokers.Loggings;
using TerraMap.Rendering.Mapbox.Brokers.Mapboxes;
using TerraMap.Rendering.Mapbox.Models.Brokers.Mapboxes.Exceptions;

namespace TerraMap.Rendering.Mapbox.Services.Foundations.Scenes
{
    internal partial class SceneService : ISceneService
    {
        private const double DefaultMaximumZoom = 22;
        private const double DefaultMaximumPitch = 60;
        private const double MaximumPitch = 85;
        private readonly IMapboxBroker mapboxBroker;
        private readonly ILoggingBroker loggingBroker;

        public SceneService(IMapboxBroker mapboxBroker, ILoggingBroker loggingBroker)
        {
            this.mapboxBroker = mapboxBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileRequestHandler, name: "Tile request handler");
            await this.mapboxBroker.ListenToTileRequestsAsync(tileRequestHandler);
        },
        cancellationToken);

        public ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(cameraChangeHandler, name: "Camera change handler");
            await this.mapboxBroker.ListenToCameraChangesAsync(cameraChangeHandler);
        },
        cancellationToken);

        public ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tapHandler, name: "Tap handler");
            await this.mapboxBroker.ListenToTapsAsync(tapHandler);
        },
        cancellationToken);

        public ValueTask ListenToGesturesAsync(
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(gestureHandler, name: "Gesture handler");
            await this.mapboxBroker.ListenToGesturesAsync(gestureHandler);
        },
        cancellationToken);

        public ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileFailureHandler, name: "Tile failure handler");
            await this.mapboxBroker.ListenToTileFailuresAsync(tileFailureHandler);
        },
        cancellationToken);

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapStateOnAdd(mapState);

            if (await this.mapboxBroker.SelectIsMapCreatedAsync())
            {
                await this.mapboxBroker.DeleteMapAsync(cancellationToken);
            }

            await this.mapboxBroker.InsertMapAsync(
                mapState.Camera,
                mapState.Constraints ?? CreateDefaultConstraints(),
                mapState.Padding ?? new MapPadding(),
                cancellationToken);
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

            await this.mapboxBroker.UpdateCameraAsync(
                mapCamera,
                cameraTransition ?? new CameraTransition(),
                cancellationToken);

            return await this.mapboxBroker.SelectCameraAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();

            return await this.mapboxBroker.SelectCameraAsync(cancellationToken);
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
            Dictionary<string, SceneSource> sceneSources = await this.mapboxBroker.SelectAllSourcesAsync();
            ValidateSourceKindIsUnchanged(sceneSources, sceneSource.Source);

            if (sceneSources.ContainsKey(sceneSource.Source.Id) is false)
            {
                await this.mapboxBroker.InsertSourceAsync(sceneSource, cancellationToken);
            }
            else if (sceneSource.Source.Type is MapSourceType.Features)
            {
                await this.mapboxBroker.UpdateSourceFeaturesAsync(sceneSource, cancellationToken);
            }
            else
            {
                await this.mapboxBroker.UpdateSourceAsync(sceneSource);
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
            Dictionary<string, SceneSource> sceneSources = await this.mapboxBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapSourceId);
            List<MapLayer> mapLayers = await this.mapboxBroker.SelectAllLayersAsync();
            ValidateSourceIsNotUsed(mapLayers, mapSourceId);
            await this.mapboxBroker.DeleteSourceByIdAsync(mapSourceId, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapLayerOnAddOrModify(mapLayer);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.mapboxBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapLayer.SourceId);
            ValidateLayerFitsSource(mapLayer, sceneSources[mapLayer.SourceId]);
            List<MapLayer> mapLayers = await this.mapboxBroker.SelectAllLayersAsync();
            string nextMapLayerId = GetNextLayerId(mapLayers, mapLayer);
            MapLayer maybeMapLayer = mapLayers.Find(layer => layer.Id == mapLayer.Id);

            if (maybeMapLayer is null)
            {
                await this.mapboxBroker.InsertLayerAsync(mapLayer, nextMapLayerId, cancellationToken);
            }
            else
            {
                await ReplaceLayerAsync(
                    mapLayers,
                    maybeMapLayer,
                    mapLayer,
                    nextMapLayerId,
                    cancellationToken);
            }
        },
        cancellationToken);

        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateId(mapLayerId);
            await ValidateMapIsCreatedAsync();
            List<MapLayer> mapLayers = await this.mapboxBroker.SelectAllLayersAsync();
            ValidateLayerExists(mapLayers, mapLayerId);
            await this.mapboxBroker.DeleteLayerByIdAsync(mapLayerId, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyImageAsync(
            MapImage mapImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapImageOnAddOrModify(mapImage);
            await ValidateMapIsCreatedAsync();
            await this.mapboxBroker.UpdateImageAsync(mapImage, cancellationToken);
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

            return await this.mapboxBroker.SelectCoordinateAsync(screenPoint, cancellationToken);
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
                : await this.mapboxBroker.SelectScreenPointAsync(maybeCoordinate, cancellationToken);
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
            List<MapLayer> mapLayers = await this.mapboxBroker.SelectAllLayersAsync();

            List<string> hitTestableLayerIds =
                mapLayers.Where(layer => layer.IsHitTestable && layer.Type is not MapLayerType.Raster)
                    .Select(layer => layer.Id)
                        .ToList();

            List<SceneFeature> sceneFeatures =
                await this.mapboxBroker.SelectFeaturesAsync(
                    screenPoint,
                    hitTestableLayerIds,
                    cancellationToken);

            SceneFeature maybeSceneFeature = sceneFeatures.Find(feature => feature.FeatureId is not null);

            if (maybeSceneFeature is not null)
            {
                maybeSceneFeature.Coordinate =
                    await this.mapboxBroker.SelectCoordinateAsync(screenPoint, cancellationToken);
            }

            return maybeSceneFeature;
        },
        cancellationToken);

        public ValueTask RemoveStateAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await this.mapboxBroker.SelectIsMapCreatedAsync())
            {
                await this.mapboxBroker.DeleteMapAsync(cancellationToken);
            }
        },
        cancellationToken);

        private async ValueTask ReplaceLayerAsync(
            List<MapLayer> mapLayers,
            MapLayer currentMapLayer,
            MapLayer newMapLayer,
            string nextMapLayerId,
            CancellationToken cancellationToken)
        {
            await this.mapboxBroker.DeleteLayerByIdAsync(currentMapLayer.Id, cancellationToken);

            try
            {
                await this.mapboxBroker.InsertLayerAsync(newMapLayer, nextMapLayerId, cancellationToken);
            }
            catch (Exception)
            {
                await this.mapboxBroker.InsertLayerAsync(
                    currentMapLayer,
                    GetNextLayerId(mapLayers, currentMapLayer),
                    CancellationToken.None);

                throw;
            }
        }

        private static string GetNextLayerId(List<MapLayer> mapLayers, MapLayer mapLayer)
        {
            return mapLayers.Where(layer => layer.Id != mapLayer.Id && CompareLayers(layer, mapLayer) > 0)
                .Order(Comparer<MapLayer>.Create(CompareLayers))
                    .FirstOrDefault()?.Id;
        }

        // A map in 3D draws the layers on the ground first, whatever their order is.
        private static int CompareLayers(MapLayer firstMapLayer, MapLayer secondMapLayer)
        {
            if (firstMapLayer.IsOnGround != secondMapLayer.IsOnGround)
            {
                return firstMapLayer.IsOnGround ? -1 : 1;
            }

            return firstMapLayer.Order == secondMapLayer.Order
                ? string.CompareOrdinal(firstMapLayer.Id, secondMapLayer.Id)
                : firstMapLayer.Order.CompareTo(secondMapLayer.Order);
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

            Dictionary<string, SceneSource> sceneSources = await this.mapboxBroker.SelectAllSourcesAsync();

            MapFeature maybeMapFeature = sceneSources.GetValueOrDefault(mapAnchor.SourceId)?.Source.Features?
                .Find(mapFeature => mapFeature.Id == mapAnchor.FeatureId);

            return maybeMapFeature?.Geometry as Coordinate;
        }
    }
}
