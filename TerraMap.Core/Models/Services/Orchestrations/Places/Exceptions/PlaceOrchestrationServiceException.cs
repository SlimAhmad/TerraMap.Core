// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.Places.Exceptions
{
    internal class PlaceOrchestrationServiceException : Xeption
    {
        public PlaceOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
