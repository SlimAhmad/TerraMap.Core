// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Orchestrations.OfflineRegions.Exceptions
{
    public class NotFoundOfflineRegionOrchestrationException : Xeption
    {
        public NotFoundOfflineRegionOrchestrationException(string message)
            : base(message)
        { }
    }
}
