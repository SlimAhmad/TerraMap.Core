// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions
{
    public class NullTileOrchestrationException : Xeption
    {
        public NullTileOrchestrationException(string message)
            : base(message)
        { }
    }
}
