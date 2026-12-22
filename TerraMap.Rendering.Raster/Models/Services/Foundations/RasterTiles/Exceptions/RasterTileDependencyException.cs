// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Raster.Models.Services.Foundations.RasterTiles.Exceptions
{
    internal class RasterTileDependencyException : Xeption
    {
        public RasterTileDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
