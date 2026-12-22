// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxTiles.Exceptions
{
    public class NullMapboxTileCoordinateException : Xeption
    {
        public NullMapboxTileCoordinateException(string message)
            : base(message)
        { }
    }
}
