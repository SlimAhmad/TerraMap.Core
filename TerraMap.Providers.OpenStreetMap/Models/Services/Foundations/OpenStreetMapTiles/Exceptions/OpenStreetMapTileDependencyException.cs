// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.OpenStreetMap.Models.Services.Foundations.OpenStreetMapTiles.Exceptions
{
    internal class OpenStreetMapTileDependencyException : Xeption
    {
        public OpenStreetMapTileDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
