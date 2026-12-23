// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions
{
    public class InvalidOsrmRouteRequestException : Xeption
    {
        public InvalidOsrmRouteRequestException(string message)
            : base(message)
        { }
    }
}
