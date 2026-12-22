// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.Tiles.Exceptions
{
    internal class TileValidationException : Xeption
    {
        public TileValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
