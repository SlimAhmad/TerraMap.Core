// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions
{
    internal class LocationFeedDependencyException : Xeption
    {
        public LocationFeedDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
