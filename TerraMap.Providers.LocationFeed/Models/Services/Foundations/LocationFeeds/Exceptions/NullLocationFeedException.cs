// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.LocationFeed.Models.Services.Foundations.LocationFeeds.Exceptions
{
    public class NullLocationFeedException : Xeption
    {
        public NullLocationFeedException(string message)
            : base(message)
        { }
    }
}
