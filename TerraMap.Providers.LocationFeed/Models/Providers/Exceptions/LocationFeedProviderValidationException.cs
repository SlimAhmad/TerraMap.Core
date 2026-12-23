// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Collections;
using TerraMap.Abstractions.Locations.Exceptions;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Providers.Exceptions
{
    public class LocationFeedProviderValidationException : Xeption, ILocationProviderValidationException
    {
        public LocationFeedProviderValidationException(
            string message,
            Xeption innerException,
            IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
