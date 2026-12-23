// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions
{
    public class TimeoutLocationFeedException : Xeption
    {
        public TimeoutLocationFeedException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
