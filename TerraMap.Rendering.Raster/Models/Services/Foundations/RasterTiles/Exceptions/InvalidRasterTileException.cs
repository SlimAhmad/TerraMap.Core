// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions
{
    public class InvalidRasterTileException : Xeption
    {
        public InvalidRasterTileException(string message)
            : base(message)
        { }
    }
}
