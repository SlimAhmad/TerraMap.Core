// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions
{
    public class InvalidVehicleLocationFeedException : Xeption
    {
        public InvalidVehicleLocationFeedException(string message)
            : base(message)
        { }
    }
}
