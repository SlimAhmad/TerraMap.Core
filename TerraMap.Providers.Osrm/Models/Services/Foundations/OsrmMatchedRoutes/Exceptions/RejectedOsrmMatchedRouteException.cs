// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions
{
    public class RejectedOsrmMatchedRouteException : Xeption
    {
        public RejectedOsrmMatchedRouteException(string message)
            : base(message)
        { }
    }
}
