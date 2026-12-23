// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OfflineRegions.Exceptions
{
    public class NullOfflineRegionException : Xeption
    {
        public NullOfflineRegionException(string message)
            : base(message)
        { }
    }
}
