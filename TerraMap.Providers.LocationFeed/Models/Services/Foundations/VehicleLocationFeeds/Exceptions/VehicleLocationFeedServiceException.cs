// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions
{
    internal class VehicleLocationFeedServiceException : Xeption
    {
        public VehicleLocationFeedServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
