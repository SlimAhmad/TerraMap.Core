// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.Scenes
{
    /// <summary>
    /// Represents pixels in RGBA order, with the colors multiplied by the opacity.
    /// </summary>
    internal class SceneImage
    {
        public string Id { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int RowLength { get; set; }
        public byte[] Pixels { get; set; }
        public double PixelRatio { get; set; }
    }
}
