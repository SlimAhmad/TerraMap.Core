// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Rendering.MapLibre.Styles
{
    /// <summary>
    /// Converts zoom levels. The world is 512 pixels wide at zoom level 0 of MapLibre, and 256 at
    /// zoom level 0 of TerraMap.
    /// </summary>
    internal static class ZoomScale
    {
        private const double Difference = 1;

        internal static double ToNative(double zoom) =>
            throw new System.NotImplementedException();

        internal static double FromNative(double nativeZoom) =>
            throw new System.NotImplementedException();
    }
}
