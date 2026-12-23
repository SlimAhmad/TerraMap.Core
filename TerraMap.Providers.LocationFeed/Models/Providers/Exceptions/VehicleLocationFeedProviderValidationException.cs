// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.VehicleLocations.Exceptions;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Providers.Exceptions
{
    public class VehicleLocationFeedProviderValidationException : Xeption, IVehicleLocationProviderValidationException
    {
        public VehicleLocationFeedProviderValidationException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
