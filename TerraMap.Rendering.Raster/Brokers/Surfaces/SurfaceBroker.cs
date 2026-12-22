// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Brokers.Surfaces
{
    internal partial class SurfaceBroker : ISurfaceBroker
    {
        private readonly RasterMapRendererConfiguration rasterMapRendererConfiguration;
        private readonly ConcurrentDictionary<string, SurfaceImage> surfaceImages;
        private readonly ConcurrentDictionary<TileImageKey, TileImage> tileImages;

        public SurfaceBroker(RasterMapRendererConfiguration rasterMapRendererConfiguration)
        {
            this.rasterMapRendererConfiguration = rasterMapRendererConfiguration;
            this.surfaceImages = new ConcurrentDictionary<string, SurfaceImage>();
            this.tileImages = new ConcurrentDictionary<TileImageKey, TileImage>();
        }

        public async ValueTask<SKImage> DecodeImageAsync(byte[] content)
        {
            using SKImage encodedImage = SKImage.FromEncodedData(content);

            return encodedImage?.ToRasterImage(ensurePixelData: true);
        }

        public async ValueTask UpsertSurfaceImageAsync(SurfaceImage surfaceImage) =>
            this.surfaceImages[surfaceImage.Id] = surfaceImage;

        public async ValueTask<SurfaceImage> SelectSurfaceImageByIdAsync(string surfaceImageId) =>
            this.surfaceImages.GetValueOrDefault(surfaceImageId);

        public async ValueTask<bool> InsertTileImageAsync(TileImage tileImage) =>
            this.tileImages.TryAdd(tileImage.Key, tileImage);

        public async ValueTask<bool> UpdateTileImageAsync(TileImage tileImage, TileImage currentTileImage) =>
            this.tileImages.TryUpdate(tileImage.Key, newValue: tileImage, comparisonValue: currentTileImage);

        public async ValueTask<TileImage> SelectTileImageByKeyAsync(TileImageKey tileImageKey) =>
            this.tileImages.GetValueOrDefault(tileImageKey);

        public async ValueTask<List<TileImage>> SelectAllTileImagesAsync() =>
            this.tileImages.Values.ToList();

        public async ValueTask DeleteTileImageAsync(TileImage tileImage)
        {
            this.tileImages.TryRemove(tileImage.Key, out _);
            tileImage.Image?.Dispose();
        }

        public async ValueTask<int> GetMaximumTileImageCountAsync() =>
            this.rasterMapRendererConfiguration.MaximumTileImageCount;

        public async ValueTask<TimeSpan> GetTileRetryDelayAsync() =>
            this.rasterMapRendererConfiguration.TileRetryDelay;
    }
}
