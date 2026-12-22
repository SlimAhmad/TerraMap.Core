// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Rendering.Raster.Models.Renderers
{
    /// <summary>
    /// Represents a position on the map surface, in device-independent pixels from the top left.
    /// </summary>
    /// <param name="X">The distance from the left side.</param>
    /// <param name="Y">The distance from the top side.</param>
    public readonly record struct ScreenPoint(double X, double Y);
}
