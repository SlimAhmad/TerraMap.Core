// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions
{
    public class NotSupportedTileException : Xeption
    {
        public NotSupportedTileException(string message)
            : base(message)
        { }
    }
}
