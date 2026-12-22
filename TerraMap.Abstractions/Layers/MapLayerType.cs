// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.Layers
{
    /// <summary>
    /// Defines how a layer draws its source. When the source is of type
    /// <see cref="MapSourceType.Features"/>, a layer draws only the geometries made for it: polygons
    /// in fill layers, lines in line layers, and points in circle and symbol layers.
    /// </summary>
    public enum MapLayerType
    {
        Raster,
        Fill,
        Line,
        Circle,
        Symbol
    }
}
