// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.Mapbox.Models.Services.Foundations.MapTiles.Exceptions
{
    public class NullMapTileException : Xeption
    {
        public NullMapTileException(string message)
            : base(message)
        { }
    }
}
