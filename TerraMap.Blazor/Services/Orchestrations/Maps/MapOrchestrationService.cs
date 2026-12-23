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
using TerraMap.Abstractions.Tiles;
using TerraMap.Blazor.Brokers.Loggings;
using TerraMap.Blazor.Models.Renderers;
using TerraMap.Blazor.Models.Services.Foundations.MapTiles.Exceptions;
using TerraMap.Blazor.Services.Foundations.MapTiles;
using TerraMap.Blazor.Services.Foundations.Scenes;
using TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions;
using TerraMap.Rendering.MapLibre.Styles.Models;

namespace TerraMap.Blazor.Services.Orchestrations.Maps
{
    internal partial class MapOrchestrationService : IMapOrchestrationService
    {
        private readonly ISceneService sceneService;
        private readonly IMapTileService mapTileService;
        private readonly ILoggingBroker loggingBroker;

        public MapOrchestrationService(
            ISceneService sceneService,
            IMapTileService mapTileService,
            ILoggingBroker loggingBroker)
        {
            this.sceneService = sceneService;
            this.mapTileService = mapTileService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask ListenToCameraChangesAsync(
            Action<MapCamera> cameraChangeHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToCameraChangesAsync(cameraChangeHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ListenToTapsAsync(
            Func<ScreenPoint, ValueTask> tapHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToTapsAsync(tapHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ListenToGesturesAsync(
            Action gestureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToGesturesAsync(gestureHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ListenToTileFailuresAsync(
            Action<MapTileFailure> tileFailureHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToTileFailuresAsync(tileFailureHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ListenToOverlayMovesAsync(
            Action<WebMapOverlayMovedEventArgs> overlayMoveHandler,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToOverlayMovesAsync(overlayMoveHandler, cancellationToken);
        },
        cancellationToken);

        public ValueTask ModifyElementAsync(
            ElementReference mapElement,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ModifyElementAsync(mapElement, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddMapAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.ListenToTileRequestsAsync(RetrieveSceneTileAsync, cancellationToken);
            await this.sceneService.AddStateAsync(mapState, cancellationToken);
        },
        cancellationToken);

        public ValueTask RefreshSizeAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RefreshSizeAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> ModifyCameraAsync(
            MapCamera mapCamera,
            CameraTransition cameraTransition,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.ModifyCameraAsync(mapCamera, cameraTransition, cancellationToken);
        },
        cancellationToken);

        public ValueTask<MapCamera> RetrieveCameraAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveCameraAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifySourceAsync(
            MapSource mapSource,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var sceneSource = new SceneSource
            {
                Source = mapSource,
                TileCapabilities = await RetrieveTileCapabilitiesAsync(mapSource, cancellationToken)
            };

            await this.sceneService.AddOrModifySourceAsync(sceneSource, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveSourceByIdAsync(mapSourceId, cancellationToken);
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

            await this.sceneService.ModifyFeaturesAsync(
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
            await this.sceneService.RemoveFeaturesByIdsAsync(mapSourceId, mapFeatureIds, cancellationToken);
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

            await this.sceneService.TrimLineAsync(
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

            await this.sceneService.FollowFeatureAsync(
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
            await this.sceneService.StopFollowingAsync(cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.AddOrModifyLayerAsync(mapLayer, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveLayerByIdAsync(mapLayerId, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.AddOrModifyImageAsync(mapImage, cancellationToken);
        },
        cancellationToken);

        public ValueTask AddOrModifyOverlayAsync(
            WebMapOverlay webMapOverlay,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.AddOrModifyOverlayAsync(webMapOverlay, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveOverlayByIdAsync(
            string webMapOverlayId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveOverlayByIdAsync(webMapOverlayId, cancellationToken);
        },
        cancellationToken);

        public ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveCoordinateByPointAsync(screenPoint, cancellationToken);
        },
        cancellationToken);

        public ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.sceneService.RetrieveFeatureByPointAsync(screenPoint, cancellationToken);
        },
        cancellationToken);

        public ValueTask RemoveMapAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await this.sceneService.RemoveStateAsync(cancellationToken);
        },
        cancellationToken);

        private async ValueTask<TileCapabilities> RetrieveTileCapabilitiesAsync(
            MapSource mapSource,
            CancellationToken cancellationToken)
        {
            return mapSource?.Type is MapSourceType.RasterTiles or MapSourceType.VectorTiles
                ? await this.mapTileService.RetrieveTileCapabilitiesAsync(mapSource.Id, cancellationToken)
                : null;
        }

        private async ValueTask<SceneTileResponse> RetrieveSceneTileAsync(
            SceneTileRequest sceneTileRequest,
            CancellationToken cancellationToken)
        {
            try
            {
                Tile tile = await this.mapTileService.RetrieveTileAsync(
                    sceneTileRequest.SourceId,
                    sceneTileRequest.TileCoordinate,
                    cancellationToken);

                return new SceneTileResponse
                {
                    IsSuccessful = true,
                    Content = tile.Content
                };
            }
            catch (MapTileDependencyValidationException mapTileDependencyValidationException)
                when (mapTileDependencyValidationException.InnerException is NotFoundTileException)
            {
                // A server without a tile at this address isn't an error, for example out at sea.
                var emptySceneTileResponse = new SceneTileResponse();
                emptySceneTileResponse.IsSuccessful = true;

                return emptySceneTileResponse;
            }
            catch (Exception)
            {
                // The service has logged the failure. The map asks again for a tile that failed.
                return new SceneTileResponse();
            }
        }
    }
}
