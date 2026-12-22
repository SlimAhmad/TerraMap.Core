// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces
{
    internal readonly record struct TileImageKey(string SourceId, int Zoom, long X, long Y);
}
