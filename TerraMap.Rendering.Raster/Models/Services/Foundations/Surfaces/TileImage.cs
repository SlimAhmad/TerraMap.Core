// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using SkiaSharp;
using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces
{
    internal class TileImage
    {
        public TileImageKey Key { get; set; }
        public TileImageStatus Status { get; set; }
        public SKImage Image { get; set; }
        public DateTimeOffset UsedDate { get; set; }

        public TileCoordinate GetTileCoordinate()
        {
            return new TileCoordinate
            {
                Zoom = Key.Zoom,
                X = Key.X,
                Y = Key.Y
            };
        }
    }
}
