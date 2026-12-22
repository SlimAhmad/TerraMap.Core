// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions
{
    internal class MapTileDependencyException : Xeption
    {
        public MapTileDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
