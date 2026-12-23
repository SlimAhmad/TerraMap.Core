// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions
{
    public class NullOsrmRouteRequestException : Xeption
    {
        public NullOsrmRouteRequestException(string message)
            : base(message)
        { }
    }
}
