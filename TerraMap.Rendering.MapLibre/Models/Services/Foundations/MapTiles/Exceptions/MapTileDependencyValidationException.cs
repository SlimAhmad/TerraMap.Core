// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Rendering.MapLibre.Models.Services.Foundations.MapTiles.Exceptions
{
    internal class MapTileDependencyValidationException : Xeption
    {
        public MapTileDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
