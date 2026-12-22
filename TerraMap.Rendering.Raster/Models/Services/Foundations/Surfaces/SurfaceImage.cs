// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using SkiaSharp;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces
{
    internal class SurfaceImage
    {
        public string Id { get; set; }
        public SKImage Image { get; set; }
        public double PixelRatio { get; set; }
    }
}
