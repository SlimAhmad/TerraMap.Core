// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions
{
    public class NullTileCoordinateException : Xeption
    {
        public NullTileCoordinateException(string message)
            : base(message)
        { }
    }
}
