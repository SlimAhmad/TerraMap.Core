// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions
{
    public class RejectedOsrmRouteException : Xeption
    {
        public RejectedOsrmRouteException(string message)
            : base(message)
        { }
    }
}
