// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.VehicleLocationFeeds.Exceptions
{
    public class TimeoutVehicleLocationFeedException : Xeption
    {
        public TimeoutVehicleLocationFeedException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
