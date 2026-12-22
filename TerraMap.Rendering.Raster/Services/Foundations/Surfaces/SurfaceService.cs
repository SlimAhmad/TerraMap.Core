// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Layers;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Brokers.DateTimes;
using TerraMap.Rendering.Raster.Brokers.Geometries;
using TerraMap.Rendering.Raster.Brokers.Loggings;
using TerraMap.Rendering.Raster.Brokers.Surfaces;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Services.Foundations.Surfaces
{
    internal partial class SurfaceService : ISurfaceService
    {
        private readonly ISurfaceBroker surfaceBroker;
        private readonly IGeometryBroker geometryBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SurfaceService(
            ISurfaceBroker surfaceBroker,
            IGeometryBroker geometryBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.surfaceBroker = surfaceBroker;
            this.geometryBroker = geometryBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateMapImageOnAddOrModify(mapImage);
            SKImage image = await this.surfaceBroker.DecodeImageAsync(mapImage.Content);
            ValidateImageIsDecoded(image, name: $"Image {mapImage.Id}");

            var surfaceImage = new SurfaceImage
            {
                Id = mapImage.Id,
                Image = image,
                PixelRatio = mapImage.PixelRatio
            };

            await this.surfaceBroker.UpsertSurfaceImageAsync(surfaceImage);
        },
        cancellationToken);

        public ValueTask<TileImage> AddNextTileImageAsync(
            Scene scene,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneIsNotNull(scene);
            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            foreach (SceneSource sceneSource in GetShownRasterSources(scene))
            {
                List<VisibleTile> visibleTiles =
                    await this.geometryBroker.GetVisibleTilesAsync(scene.State, sceneSource.TileCapabilities);

                foreach (VisibleTile visibleTile in visibleTiles)
                {
                    TileImage tileImage =
                        await TryAddTileImageAsync(sceneSource, visibleTile.Coordinate, currentDate);

                    if (tileImage is not null)
                    {
                        return tileImage;
                    }
                }
            }

            return null;
        },
        cancellationToken);

        public ValueTask ModifyTileImageAsync(
            TileImage tileImage,
            Tile tile,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileOnModify(tileImage, tile);
            SKImage image = await this.surfaceBroker.DecodeImageAsync(tile.Content);
            ValidateImageIsDecoded(image, name: "Tile");
            await UpdateTileImageAsync(tileImage, TileImageStatus.Loaded, image);
        },
        cancellationToken);

        public ValueTask ModifyTileImageAsFailedAsync(
            TileImage tileImage,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateTileImageIsNotNull(tileImage);
            await UpdateTileImageAsync(tileImage, TileImageStatus.Failed, image: null);
        },
        cancellationToken);

        public ValueTask DrawSceneAsync(
            SKCanvas canvas,
            Scene scene,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSceneOnDraw(canvas, scene);
            DateTimeOffset currentDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            var bounds = new SKRect(
                left: 0,
                top: 0,
                right: (float)scene.State.Viewport.Width,
                bottom: (float)scene.State.Viewport.Height);

            await this.surfaceBroker.BeginDrawingAsync(canvas, bounds, backgroundColor);

            try
            {
                foreach (MapLayer mapLayer in scene.Layers)
                {
                    await DrawLayerAsync(canvas, scene, mapLayer, currentDate);
                }
            }
            finally
            {
                await this.surfaceBroker.EndDrawingAsync(canvas);
            }

            await RemoveUnusedTileImagesAsync(currentDate);
        },
        cancellationToken);

        private static IEnumerable<SceneSource> GetShownRasterSources(Scene scene)
        {
            return scene.Layers.Where(layer => layer.Type is MapLayerType.Raster)
                .Select(layer => layer.SourceId)
                    .Distinct()
                        .Select(mapSourceId => scene.Sources[mapSourceId]);
        }

        private async ValueTask<TileImage> TryAddTileImageAsync(
            SceneSource sceneSource,
            TileCoordinate tileCoordinate,
            DateTimeOffset currentDate)
        {
            var tileImage = new TileImage
            {
                Key = CreateTileImageKey(sceneSource.Source.Id, tileCoordinate),
                Status = TileImageStatus.Requested,
                UsedDate = currentDate
            };

            TileImage maybeTileImage = await this.surfaceBroker.SelectTileImageByKeyAsync(tileImage.Key);

            if (maybeTileImage is not null && await IsReadyForRetryAsync(maybeTileImage, currentDate) is false)
            {
                return null;
            }

            bool isAdded = maybeTileImage is null
                ? await this.surfaceBroker.InsertTileImageAsync(tileImage)
                : await this.surfaceBroker.UpdateTileImageAsync(tileImage, maybeTileImage);

            return isAdded ? tileImage : null;
        }

        private async ValueTask<bool> IsReadyForRetryAsync(TileImage tileImage, DateTimeOffset currentDate)
        {
            return tileImage.Status is TileImageStatus.Failed
                && tileImage.UsedDate + await this.surfaceBroker.GetTileRetryDelayAsync() <= currentDate;
        }

        private static TileImageKey CreateTileImageKey(string mapSourceId, TileCoordinate tileCoordinate) =>
            new TileImageKey(mapSourceId, tileCoordinate.Zoom, tileCoordinate.X, tileCoordinate.Y);

        private async ValueTask UpdateTileImageAsync(TileImage tileImage, TileImageStatus status, SKImage image)
        {
            var newTileImage = new TileImage
            {
                Key = tileImage.Key,
                Status = status,
                Image = image,
                UsedDate = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync()
            };

            await this.surfaceBroker.UpdateTileImageAsync(newTileImage, tileImage);
        }

        private async ValueTask RemoveUnusedTileImagesAsync(DateTimeOffset currentDate)
        {
            List<TileImage> tileImages = await this.surfaceBroker.SelectAllTileImagesAsync();
            int maximumCount = await this.surfaceBroker.GetMaximumTileImageCountAsync();
            int excessCount = tileImages.Count - maximumCount;

            List<TileImage> unusedTileImages =
                tileImages.Where(tileImage =>
                    tileImage.Status is not TileImageStatus.Requested && tileImage.UsedDate < currentDate)
                        .OrderBy(tileImage => tileImage.UsedDate)
                            .Take(Math.Max(excessCount, 0))
                                .ToList();

            foreach (TileImage unusedTileImage in unusedTileImages)
            {
                await this.surfaceBroker.DeleteTileImageAsync(unusedTileImage);
            }
        }
    }
}
