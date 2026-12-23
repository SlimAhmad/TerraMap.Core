// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions
{
    internal class OfflineRegionOrchestrationServiceException : Xeption
    {
        public OfflineRegionOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
