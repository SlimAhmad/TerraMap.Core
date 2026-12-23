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
using TerraMap.Abstractions.Renderers;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Brokers.WebMaps;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Foundations.Scenes
{
    internal partial class SceneService : ISceneService
    {
        private const double DefaultMaximumZoom = 22;
        private const double DefaultMaximumPitch = 60;
        private const double MaximumPitch = 85;
        private readonly IWebMapBroker webMapBroker;
        private readonly ILoggingBroker loggingBroker;

        public SceneService(IWebMapBroker webMapBroker, ILoggingBroker loggingBroker)
        {
            this.webMapBroker = webMapBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask ListenToTileRequestsAsync(
            Func<SceneTileRequest, CancellationToken, ValueTask<SceneTileResponse>> tileRequestHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileRequestHandler, name: "Tile request handler");
            await this.webMapBroker.ListenToTileRequestsAsync(tileRequestHandler);
        },
        cancellationToken);

        public ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(cameraChangeHandler, name: "Camera change handler");
            await this.webMapBroker.ListenToCameraChangesAsync(cameraChangeHandler);
        },
        cancellationToken);

        public ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tapHandler, name: "Tap handler");
            await this.webMapBroker.ListenToTapsAsync(tapHandler);
        },
        cancellationToken);

        public ValueTask ListenToGesturesAsync(
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(gestureHandler, name: "Gesture handler");
            await this.webMapBroker.ListenToGesturesAsync(gestureHandler);
        },
        cancellationToken);

        public ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(tileFailureHandler, name: "Tile failure handler");
            await this.webMapBroker.ListenToTileFailuresAsync(tileFailureHandler);
        },
        cancellationToken);

        public ValueTask ListenToOverlayMovesAsync(
            Action<WebMapOverlayMovedEventArgs> overlayMoveHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateIsNotNull(overlayMoveHandler, name: "Overlay move handler");
            await this.webMapBroker.ListenToOverlayMovesAsync(overlayMoveHandler);
        },
        cancellationToken);

        public ValueTask ModifyElementAsync(
            ElementReference mapElement,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapElement(mapElement);
            await this.webMapBroker.UpdateElementAsync(mapElement);
        },
        cancellationToken);

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapStateOnAdd(mapState);

            if (await this.webMapBroker.SelectIsMapCreatedAsync())
            {
                await this.webMapBroker.DeleteMapAsync(cancellationToken);
            }

            await this.webMapBroker.InsertMapAsync(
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
            await this.webMapBroker.UpdateSizeAsync(cancellationToken);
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

            await this.webMapBroker.UpdateCameraAsync(
                mapCamera,
                cameraTransition ?? new CameraTransition(),
                cancellationToken);

            return await this.webMapBroker.SelectCameraAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();

            return await this.webMapBroker.SelectCameraAsync(cancellationToken);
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
            Dictionary<string, SceneSource> sceneSources = await this.webMapBroker.SelectAllSourcesAsync();
            ValidateSourceKindIsUnchanged(sceneSources, sceneSource.Source);

            if (sceneSources.ContainsKey(sceneSource.Source.Id) is false)
            {
                await this.webMapBroker.InsertSourceAsync(sceneSource, cancellationToken);
            }
            else if (sceneSource.Source.Type is MapSourceType.Features)
            {
                await this.webMapBroker.UpdateSourceFeaturesAsync(sceneSource, cancellationToken);
            }
            else
            {
                await this.webMapBroker.UpdateSourceAsync(sceneSource);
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
            Dictionary<string, SceneSource> sceneSources = await this.webMapBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapSourceId);
            List<MapLayer> mapLayers = await this.webMapBroker.SelectAllLayersAsync();
            ValidateSourceIsNotUsed(mapLayers, mapSourceId);
            await this.webMapBroker.DeleteSourceByIdAsync(mapSourceId, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyFeaturesAsync(
            string mapSourceId,
            List<MapFeature> mapFeatures,
            FeatureTransition featureTransition,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateFeaturesOnModify(mapSourceId, mapFeatures, featureTransition);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.webMapBroker.SelectAllSourcesAsync();
            ValidateSourceHasFeatures(sceneSources, mapSourceId);

            await this.webMapBroker.UpdateFeaturesAsync(
                mapSourceId,
                mapFeatures,
                featureTransition,
                cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveFeaturesByIdsAsync(
            string mapSourceId,
            List<string> mapFeatureIds,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateFeatureIdsOnRemove(mapSourceId, mapFeatureIds);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.webMapBroker.SelectAllSourcesAsync();
            ValidateSourceHasFeatures(sceneSources, mapSourceId);
            await this.webMapBroker.DeleteFeaturesByIdsAsync(mapSourceId, mapFeatureIds, cancellationToken);
        },
        cancellationToken);

        public ValueTask TrimLineAsync(
            string mapSourceId,
            string mapFeatureId,
            double fraction,
            TimeSpan duration,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateLineOnTrim(mapSourceId, mapFeatureId, fraction, duration);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.webMapBroker.SelectAllSourcesAsync();
            ValidateSourceHasFeatures(sceneSources, mapSourceId);

            await this.webMapBroker.UpdateLineStartAsync(
                mapSourceId,
                mapFeatureId,
                fraction,
                duration,
                cancellationToken);
        },
        cancellationToken);

        public ValueTask FollowFeatureAsync(
            string mapSourceId,
            string mapFeatureId,
            FeatureCamera featureCamera,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateFeatureOnFollow(mapSourceId, mapFeatureId, featureCamera);
            await ValidateMapIsCreatedAsync();

            await this.webMapBroker.UpdateFollowedFeatureAsync(
                mapSourceId,
                mapFeatureId,
                featureCamera,
                cancellationToken);
        },
        cancellationToken);

        public ValueTask StopFollowingAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateMapIsCreatedAsync();
            await this.webMapBroker.DeleteFollowedFeatureAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapLayerOnAddOrModify(mapLayer);
            await ValidateMapIsCreatedAsync();
            Dictionary<string, SceneSource> sceneSources = await this.webMapBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapLayer.SourceId);
            ValidateLayerFitsSource(mapLayer, sceneSources[mapLayer.SourceId]);
            List<MapLayer> mapLayers = await this.webMapBroker.SelectAllLayersAsync();
            string nextMapLayerId = GetNextLayerId(mapLayers, mapLayer);
            MapLayer maybeMapLayer = mapLayers.Find(layer => layer.Id == mapLayer.Id);

            if (maybeMapLayer is null)
            {
                await this.webMapBroker.InsertLayerAsync(mapLayer, nextMapLayerId, cancellationToken);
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
            List<MapLayer> mapLayers = await this.webMapBroker.SelectAllLayersAsync();
            ValidateLayerExists(mapLayers, mapLayerId);
            await this.webMapBroker.DeleteLayerByIdAsync(mapLayerId, cancellationToken);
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
            await this.webMapBroker.UpdateImageAsync(mapImage, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyOverlayAsync(
            WebMapOverlay webMapOverlay,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateWebMapOverlayOnAddOrModify(webMapOverlay);
            await ValidateMapIsCreatedAsync();
            await this.webMapBroker.UpdateOverlayAsync(webMapOverlay, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveOverlayByIdAsync(
            string webMapOverlayId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateId(webMapOverlayId);

            if (await this.webMapBroker.SelectIsMapCreatedAsync())
            {
                await DeleteOverlayByIdAsync(webMapOverlayId, cancellationToken);
            }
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

            return await this.webMapBroker.SelectCoordinateAsync(screenPoint, cancellationToken);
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
            List<MapLayer> mapLayers = await this.webMapBroker.SelectAllLayersAsync();

            List<string> hitTestableLayerIds =
                mapLayers.Where(layer => layer.IsHitTestable && layer.Type is not MapLayerType.Raster)
                    .Select(layer => layer.Id)
                        .ToList();

            List<SceneFeature> sceneFeatures =
                await this.webMapBroker.SelectFeaturesAsync(
                    screenPoint,
                    hitTestableLayerIds,
                    cancellationToken);

            SceneFeature maybeSceneFeature = sceneFeatures.Find(feature => feature.FeatureId is not null);

            if (maybeSceneFeature is not null)
            {
                maybeSceneFeature.Coordinate =
                    await this.webMapBroker.SelectCoordinateAsync(screenPoint, cancellationToken);
            }

            return maybeSceneFeature;
        },
        cancellationToken);

        public ValueTask RemoveStateAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await this.webMapBroker.SelectIsMapCreatedAsync())
            {
                await DeleteMapAsync(cancellationToken);
            }
        },
        cancellationToken);

        private async ValueTask DeleteMapAsync(CancellationToken cancellationToken)
        {
            try
            {
                await this.webMapBroker.DeleteMapAsync(cancellationToken);
            }
            catch (JSDisconnectedException)
            {
                // The user has left the page, so the browser has already removed the map.
            }
        }

        private async ValueTask DeleteOverlayByIdAsync(
            string webMapOverlayId,
            CancellationToken cancellationToken)
        {
            try
            {
                await this.webMapBroker.DeleteOverlayByIdAsync(webMapOverlayId, cancellationToken);
            }
            catch (JSDisconnectedException)
            {
                // The user has left the page, so the browser has already removed the overlay.
            }
        }

        private async ValueTask ReplaceLayerAsync(
            List<MapLayer> mapLayers,
            MapLayer currentMapLayer,
            MapLayer newMapLayer,
            string nextMapLayerId,
            CancellationToken cancellationToken)
        {
            await this.webMapBroker.DeleteLayerByIdAsync(currentMapLayer.Id, cancellationToken);

            try
            {
                await this.webMapBroker.InsertLayerAsync(newMapLayer, nextMapLayerId, cancellationToken);
            }
            catch (Exception)
            {
                await this.webMapBroker.InsertLayerAsync(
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
    }
}
