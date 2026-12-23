// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions
{
    public class InvalidOfflineRegionException : Xeption
    {
        public InvalidOfflineRegionException(string message)
            : base(message)
        { }
    }
}
