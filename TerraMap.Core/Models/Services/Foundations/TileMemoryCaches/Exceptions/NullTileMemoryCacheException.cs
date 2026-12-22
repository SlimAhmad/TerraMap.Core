// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.TileMemoryCaches.Exceptions
{
    public class NullTileMemoryCacheException : Xeption
    {
        public NullTileMemoryCacheException(string message)
            : base(message)
        { }
    }
}
