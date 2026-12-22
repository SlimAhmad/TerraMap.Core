// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Brokers.Surfaces
{
    internal partial interface ISurfaceBroker
    {
        ValueTask<SKImage> DecodeImageAsync(byte[] content);
        ValueTask UpsertSurfaceImageAsync(SurfaceImage surfaceImage);
        ValueTask<SurfaceImage> SelectSurfaceImageByIdAsync(string surfaceImageId);
        ValueTask<bool> InsertTileImageAsync(TileImage tileImage);
        ValueTask<bool> UpdateTileImageAsync(TileImage tileImage, TileImage currentTileImage);
        ValueTask<TileImage> SelectTileImageByKeyAsync(TileImageKey tileImageKey);
        ValueTask<List<TileImage>> SelectAllTileImagesAsync();
        ValueTask DeleteTileImageAsync(TileImage tileImage);
        ValueTask<int> GetMaximumTileImageCountAsync();
        ValueTask<TimeSpan> GetTileRetryDelayAsync();
    }
}
