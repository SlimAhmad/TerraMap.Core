// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions
{
    public class InvalidOpenStreetMapTileCoordinateException : Xeption
    {
        public InvalidOpenStreetMapTileCoordinateException(string message)
            : base(message)
        { }
    }
}
