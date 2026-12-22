// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions
{
    internal class TileOrchestrationServiceException : Xeption
    {
        public TileOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
