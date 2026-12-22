// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Mapbox.Models.Services.Foundations.MapTiles.Exceptions
{
    internal class MapTileValidationException : Xeption
    {
        public MapTileValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
