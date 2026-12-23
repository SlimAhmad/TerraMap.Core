// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions
{
    public class NullVehicleLocationFeedRequestException : Xeption
    {
        public NullVehicleLocationFeedRequestException(string message)
            : base(message)
        { }
    }
}
