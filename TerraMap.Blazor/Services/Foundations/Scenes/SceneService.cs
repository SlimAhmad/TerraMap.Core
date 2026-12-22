// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Maps;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Brokers.MapLibres;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Foundations.Scenes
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

        public ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(cameraChangeHandler, name: "Camera change handler");
            await this.mapLibreBroker.ListenToCameraChangesAsync(cameraChangeHandler);
        },
        cancellationToken);

        public ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tapHandler, name: "Tap handler");
            await this.mapLibreBroker.ListenToTapsAsync(tapHandler);
        },
        cancellationToken);

        public ValueTask ModifyElementAsync(
            ElementReference mapElement,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapElement(mapElement);
            await this.mapLibreBroker.UpdateElementAsync(mapElement);
        },
        cancellationToken);

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapStateOnAdd(mapState);

            if (await this.mapLibreBroker.SelectIsMapCreatedAsync())
            {
                await this.mapLibreBroker.DeleteMapAsync(cancellationToken);
            }

            await this.mapLibreBroker.InsertMapAsync(
                mapState.Camera,
                mapState.Constraints ?? CreateDefaultConstraints(),
                mapState.Padding ?? new MapPadding(),
                cancellationToken);
        },
        cancellationToken);

        public ValueTask RefreshSizeAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();
            await this.mapLibreBroker.UpdateSizeAsync(cancellationToken);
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

            await this.mapLibreBroker.UpdateCameraAsync(
                mapCamera,
                cameraTransition ?? new CameraTransition(),
                cancellationToken);

            return await this.mapLibreBroker.SelectCameraAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();

            return await this.mapLibreBroker.SelectCameraAsync(cancellationToken);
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
                await this.mapLibreBroker.InsertSourceAsync(sceneSource, cancellationToken);
            }
            else if (sceneSource.Source.Type is MapSourceType.Features)
            {
                await this.mapLibreBroker.UpdateSourceFeaturesAsync(sceneSource, cancellationToken);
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
            await this.mapLibreBroker.DeleteSourceByIdAsync(mapSourceId, cancellationToken);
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
                await this.mapLibreBroker.InsertLayerAsync(mapLayer, nextMapLayerId, cancellationToken);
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
            List<MapLayer> mapLayers = await this.mapLibreBroker.SelectAllLayersAsync();
            ValidateLayerExists(mapLayers, mapLayerId);
            await this.mapLibreBroker.DeleteLayerByIdAsync(mapLayerId, cancellationToken);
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
            await this.mapLibreBroker.UpdateImageAsync(mapImage, cancellationToken);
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
                await this.mapLibreBroker.SelectFeaturesAsync(
                    screenPoint,
                    hitTestableLayerIds,
                    cancellationToken);

            SceneFeature maybeSceneFeature = sceneFeatures.Find(feature => feature.FeatureId is not null);

            if (maybeSceneFeature is not null)
            {
                maybeSceneFeature.Coordinate =
                    await this.mapLibreBroker.SelectCoordinateAsync(screenPoint, cancellationToken);
            }

            return maybeSceneFeature;
        },
        cancellationToken);

        public ValueTask RemoveStateAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await this.mapLibreBroker.SelectIsMapCreatedAsync())
            {
                await DeleteMapAsync(cancellationToken);
            }
        },
        cancellationToken);

        private async ValueTask DeleteMapAsync(CancellationToken cancellationToken)
        {
            try
            {
                await this.mapLibreBroker.DeleteMapAsync(cancellationToken);
            }
            catch (JSDisconnectedException)
            {
                // The user has left the page, so the browser has already removed the map.
            }
        }

        private async ValueTask ReplaceLayerAsync(
            List<MapLayer> mapLayers,
            MapLayer currentMapLayer,
            MapLayer newMapLayer,
            string nextMapLayerId,
            CancellationToken cancellationToken)
        {
            await this.mapLibreBroker.DeleteLayerByIdAsync(currentMapLayer.Id, cancellationToken);

            try
            {
                await this.mapLibreBroker.InsertLayerAsync(newMapLayer, nextMapLayerId, cancellationToken);
            }
            catch (Exception)
            {
                await this.mapLibreBroker.InsertLayerAsync(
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

        private static int CompareLayers(MapLayer firstMapLayer, MapLayer secondMapLayer)
        {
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
    }
}
