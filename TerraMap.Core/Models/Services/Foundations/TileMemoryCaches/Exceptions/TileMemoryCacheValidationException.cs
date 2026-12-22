// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions
{
    internal class TileMemoryCacheValidationException : Xeption
    {
        public TileMemoryCacheValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
