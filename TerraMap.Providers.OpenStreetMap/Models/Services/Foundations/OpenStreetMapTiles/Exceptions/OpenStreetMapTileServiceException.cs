// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions
{
    internal class OpenStreetMapTileServiceException : Xeption
    {
        public OpenStreetMapTileServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
