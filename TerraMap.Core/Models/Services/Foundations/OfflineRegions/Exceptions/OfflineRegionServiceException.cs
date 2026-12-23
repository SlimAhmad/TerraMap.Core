// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions
{
    internal class OfflineRegionServiceException : Xeption
    {
        public OfflineRegionServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
