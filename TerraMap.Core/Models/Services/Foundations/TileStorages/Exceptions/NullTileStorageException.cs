// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.TileStorages.Exceptions
{
    public class NullTileStorageException : Xeption
    {
        public NullTileStorageException(string message)
            : base(message)
        { }
    }
}
