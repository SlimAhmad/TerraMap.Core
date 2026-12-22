// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.Tiles.Exceptions
{
    internal class TileOrchestrationDependencyException : Xeption
    {
        public TileOrchestrationDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
