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
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.Scenes;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;

namespace TerraMap.Rendering.Raster.Services.Foundations.Scenes
{
    internal partial class SceneService : ISceneService
    {
        private const double MaximumLatitude = 85.0511287798066;
        private const double DefaultMaximumZoom = 22;
        private readonly ISceneBroker sceneBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly ILoggingBroker loggingBroker;

        public SceneService(
            ISceneBroker sceneBroker,
            IGeometryBroker geometryBroker,
            ILoggingBroker loggingBroker)
        {
            this.sceneBroker = sceneBroker;
            this.geometryBroker = geometryBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddStateAsync(MapState mapState, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapStateOnAdd(mapState);

            var newMapState = new MapState
            {
                Camera = ConstrainCamera(mapState.Camera, mapState.Constraints),
                Padding = mapState.Padding,
                Viewport = mapState.Viewport,
                Constraints = mapState.Constraints
            };

            await this.sceneBroker.UpdateStateAsync(newMapState);
        },
        cancellationToken);

        public ValueTask ModifyViewportAsync(
            MapViewport mapViewport,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapViewportOnModify(mapViewport);
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);

            var newMapState = new MapState
            {
                Camera = mapState.Camera,
                Padding = mapState.Padding,
                Viewport = mapViewport,
                Constraints = mapState.Constraints
            };

            await this.sceneBroker.UpdateStateAsync(newMapState);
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
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);

            return await UpdateCameraAsync(mapState, mapCamera);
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
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);
            Coordinate center = await this.geometryBroker.GetPannedCenterAsync(mapState, deltaX, deltaY);

            return await UpdateCameraAsync(mapState, CreateCamera(center, mapState.Camera.Zoom, mapState.Camera.Bearing));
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

            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);
            double zoom = ConstrainZoom(mapState.Camera.Zoom + zoomDelta, mapState.Constraints);
            Coordinate center = await this.geometryBroker.GetZoomedCenterAsync(mapState, screenPoint, zoom);

            return await UpdateCameraAsync(mapState, CreateCamera(center, zoom, mapState.Camera.Bearing));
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

            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);
            double bearing = mapState.Camera.Bearing + bearingDelta;
            Coordinate center = await this.geometryBroker.GetTurnedCenterAsync(mapState, screenPoint, bearing);

            return await UpdateCameraAsync(mapState, CreateCamera(center, mapState.Camera.Zoom, bearing));
        },
        cancellationToken);

        public ValueTask AddOrModifySourceAsync(
            SceneSource sceneSource,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneSourceOnAddOrModify(sceneSource);
            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();
            ValidateSourceTypeIsUnchanged(sceneSources, sceneSource.Source);
            await this.sceneBroker.UpsertSourceAsync(sceneSource);
        },
        cancellationToken);

        public ValueTask RemoveSourceByIdAsync(
            string mapSourceId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateId(mapSourceId);
            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapSourceId);
            List<MapLayer> mapLayers = await this.sceneBroker.SelectAllLayersAsync();
            ValidateSourceIsNotUsed(mapLayers, mapSourceId);
            await this.sceneBroker.DeleteSourceByIdAsync(mapSourceId);
        },
        cancellationToken);

        public ValueTask AddOrModifyLayerAsync(MapLayer mapLayer, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapLayerOnAddOrModify(mapLayer);
            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();
            ValidateSourceExists(sceneSources, mapLayer.SourceId);
            ValidateLayerFitsSource(mapLayer, sceneSources[mapLayer.SourceId]);
            await this.sceneBroker.UpsertLayerAsync(mapLayer);
        },
        cancellationToken);

        public ValueTask RemoveLayerByIdAsync(string mapLayerId, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateId(mapLayerId);
            List<MapLayer> mapLayers = await this.sceneBroker.SelectAllLayersAsync();
            ValidateLayerExists(mapLayers, mapLayerId);
            await this.sceneBroker.DeleteLayerByIdAsync(mapLayerId);
        },
        cancellationToken);

        public ValueTask<Scene> RetrieveSceneAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);
            List<MapLayer> mapLayers = await this.sceneBroker.SelectAllLayersAsync();
            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();
            SceneStyle maybeSceneStyle = await this.sceneBroker.SelectStyleAsync();
            List<MapLayer> shownLayers = GetShownLayers(mapLayers, sceneSources, mapState.Camera.Zoom);

            if (maybeSceneStyle is not null)
            {
                sceneSources[StylePartId] = CreateStyleSource(maybeSceneStyle);
                shownLayers.Insert(index: 0, CreateStyleLayer());
            }

            return new Scene
            {
                State = mapState,
                Sources = sceneSources,
                Layers = shownLayers
            };
        },
        cancellationToken);

        public ValueTask<Coordinate> RetrieveCoordinateByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNumbers((screenPoint.X, nameof(ScreenPoint.X)), (screenPoint.Y, nameof(ScreenPoint.Y)));
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);

            return await this.geometryBroker.GetCoordinateAsync(mapState, screenPoint);
        },
        cancellationToken);

        public ValueTask<ScreenPoint?> RetrieveScreenPointByAnchorAsync(
            MapAnchor mapAnchor,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapAnchor(mapAnchor);
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);
            Coordinate maybeCoordinate = await FindCoordinateAsync(mapAnchor);

            return maybeCoordinate is null
                ? default(ScreenPoint?)
                : await FindScreenPointAsync(mapState, maybeCoordinate);
        },
        cancellationToken);

        public ValueTask<SceneFeature> RetrieveFeatureByPointAsync(
            ScreenPoint screenPoint,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateNumbers((screenPoint.X, nameof(ScreenPoint.X)), (screenPoint.Y, nameof(ScreenPoint.Y)));
            MapState mapState = await this.sceneBroker.SelectStateAsync();
            ValidateMapStateExists(mapState);
            List<MapLayer> mapLayers = await this.sceneBroker.SelectAllLayersAsync();
            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();

            List<MapLayer> hitTestableLayers =
                GetShownLayers(mapLayers, sceneSources, mapState.Camera.Zoom)
                    .Where(layer => layer.IsHitTestable && layer.Type is not MapLayerType.Raster)
                        .Reverse()
                            .ToList();

            foreach (MapLayer mapLayer in hitTestableLayers)
            {
                MapFeature mapFeature = await FindFeatureAsync(
                    mapState,
                    mapLayer,
                    sceneSources[mapLayer.SourceId].Source.Features,
                    screenPoint);

                if (mapFeature is not null)
                {
                    return new SceneFeature
                    {
                        LayerId = mapLayer.Id,
                        FeatureId = mapFeature.Id,
                        Coordinate = await this.geometryBroker.GetCoordinateAsync(mapState, screenPoint)
                    };
                }
            }

            return null;
        },
        cancellationToken);

        private static List<MapLayer> GetShownLayers(
            List<MapLayer> mapLayers,
            Dictionary<string, SceneSource> sceneSources,
            double zoom)
        {
            return mapLayers.Where(layer =>
                sceneSources.ContainsKey(layer.SourceId)
                    && layer.IsVisible && zoom >= layer.MinimumZoom && zoom <= layer.MaximumZoom)
                    .OrderBy(layer => layer.Order)
                        .ThenBy(layer => layer.Id, StringComparer.Ordinal)
                            .ToList();
        }

        private async ValueTask<MapCamera> UpdateCameraAsync(MapState mapState, MapCamera mapCamera)
        {
            MapCamera newMapCamera = ConstrainCamera(mapCamera, mapState.Constraints);

            var newMapState = new MapState
            {
                Camera = newMapCamera,
                Padding = mapState.Padding,
                Viewport = mapState.Viewport,
                Constraints = mapState.Constraints
            };

            await this.sceneBroker.UpdateStateAsync(newMapState);

            return newMapCamera;
        }

        private static MapCamera ConstrainCamera(MapCamera mapCamera, CameraConstraints cameraConstraints)
        {
            CoordinateBounds bounds = cameraConstraints?.Bounds;

            var center = new Coordinate
            {
                Latitude = Math.Clamp(
                    mapCamera.Center.Latitude,
                    min: Math.Max(bounds?.South ?? -MaximumLatitude, -MaximumLatitude),
                    max: Math.Min(bounds?.North ?? MaximumLatitude, MaximumLatitude)),

                Longitude = Math.Clamp(
                    mapCamera.Center.Longitude,
                    min: bounds?.West ?? -180,
                    max: bounds?.East ?? 180)
            };

            return CreateCamera(
                center,
                zoom: ConstrainZoom(mapCamera.Zoom, cameraConstraints),
                bearing: (mapCamera.Bearing % 360 + 360) % 360);
        }

        private static double ConstrainZoom(double zoom, CameraConstraints cameraConstraints)
        {
            return Math.Clamp(
                zoom,
                min: cameraConstraints?.MinimumZoom ?? 0,
                max: cameraConstraints?.MaximumZoom ?? DefaultMaximumZoom);
        }

        private static MapCamera CreateCamera(Coordinate center, double zoom, double bearing)
        {
            return new MapCamera
            {
                Center = center,
                Zoom = zoom,
                Bearing = bearing
            };
        }

        private async ValueTask<Coordinate> FindCoordinateAsync(MapAnchor mapAnchor)
        {
            if (mapAnchor.Coordinate is not null)
            {
                return mapAnchor.Coordinate;
            }

            Dictionary<string, SceneSource> sceneSources = await this.sceneBroker.SelectAllSourcesAsync();

            MapFeature maybeMapFeature = sceneSources.GetValueOrDefault(mapAnchor.SourceId)?.Source.Features?
                .Find(mapFeature => mapFeature.Id == mapAnchor.FeatureId);

            return maybeMapFeature?.Geometry as Coordinate;
        }

        // The world repeats itself, so the place is shown in the world that is nearest to the center.
        private async ValueTask<ScreenPoint> FindScreenPointAsync(MapState mapState, Coordinate coordinate)
        {
            double centerLongitude = mapState.Camera.Center.Longitude;

            var nearestCoordinate = new Coordinate
            {
                Latitude = coordinate.Latitude,

                Longitude = centerLongitude
                    + Math.IEEERemainder(coordinate.Longitude - centerLongitude, 360)
            };

            ScreenPoint[] screenPoints =
                await this.geometryBroker.GetScreenPointsAsync(mapState, [nearestCoordinate]);

            return screenPoints[0];
        }
    }
}
