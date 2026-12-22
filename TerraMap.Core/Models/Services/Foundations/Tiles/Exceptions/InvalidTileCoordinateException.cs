// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions
{
    public class InvalidTileCoordinateException : Xeption
    {
        public InvalidTileCoordinateException(string message)
            : base(message)
        { }
    }
}
