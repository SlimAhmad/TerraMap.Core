// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using SkiaSharp;
using TerraMap.Abstractions.Annotations;
using TerraMap.Abstractions.Tiles;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Scenes;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Services.Foundations.Surfaces
{
    internal interface ISurfaceService
    {
        ValueTask AddOrModifyImageAsync(MapImage mapImage, CancellationToken cancellationToken = default);
        ValueTask<TileImage> AddNextTileImageAsync(Scene scene, CancellationToken cancellationToken = default);

        ValueTask ModifyTileImageAsync(
            TileImage tileImage,
            Tile tile,
            CancellationToken cancellationToken = default);

        ValueTask ModifyTileImageAsFailedAsync(
            TileImage tileImage,
            CancellationToken cancellationToken = default);

        ValueTask DrawSceneAsync(SKCanvas canvas, Scene scene, CancellationToken cancellationToken = default);
    }
}
