// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions
{
    public class InvalidOsrmMatchedRouteRequestException : Xeption
    {
        public InvalidOsrmMatchedRouteRequestException(string message)
            : base(message)
        { }
    }
}
