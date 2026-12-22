// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using TerraMap.Abstractions.Geometries;
using TerraMap.Abstractions.Maps;
using TerraMap.Abstractions.Tiles;
using TerraMap.Core.Geometries;
using TerraMap.Rendering.Raster.Models.Renderers;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces;

namespace TerraMap.Rendering.Raster.Geometries
{
    internal static class ScreenProjection
    {
        private const int WorldTileSize = 256;

        internal static ScreenPoint[] GetScreenPoints(MapState mapState, IReadOnlyList<Coordinate> coordinates) =>
            throw new System.NotImplementedException();

        internal static Coordinate GetCoordinate(MapState mapState, ScreenPoint screenPoint) =>
            throw new System.NotImplementedException();

        internal static double[] GetWorldOffsets(MapState mapState) =>
            throw new System.NotImplementedException();

        internal static List<VisibleTile> GetVisibleTiles(MapState mapState, TileCapabilities tileCapabilities) =>
            throw new System.NotImplementedException();

        internal static Coordinate GetPannedCenter(MapState mapState, double deltaX, double deltaY) =>
            throw new System.NotImplementedException();

        internal static Coordinate GetZoomedCenter(MapState mapState, ScreenPoint screenPoint, double zoom) =>
            throw new System.NotImplementedException();
    }
}
