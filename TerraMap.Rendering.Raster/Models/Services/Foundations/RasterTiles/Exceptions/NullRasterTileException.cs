// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions
{
    public class NullRasterTileException : Xeption
    {
        public NullRasterTileException(string message)
            : base(message)
        { }
    }
}
