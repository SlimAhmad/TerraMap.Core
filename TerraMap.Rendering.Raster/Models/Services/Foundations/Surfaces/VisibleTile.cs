// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using TerraMap.Abstractions.Tiles;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces
{
    internal class VisibleTile
    {
        public TileCoordinate Coordinate { get; set; }
        public double Left { get; set; }
        public double Top { get; set; }
        public double Size { get; set; }
    }
}
