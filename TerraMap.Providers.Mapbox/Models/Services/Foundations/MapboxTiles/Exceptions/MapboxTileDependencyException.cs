// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions
{
    internal class MapboxTileDependencyException : Xeption
    {
        public MapboxTileDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
