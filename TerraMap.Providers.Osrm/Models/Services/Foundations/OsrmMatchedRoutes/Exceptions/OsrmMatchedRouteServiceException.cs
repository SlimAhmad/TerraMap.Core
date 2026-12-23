// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions
{
    internal class OsrmMatchedRouteServiceException : Xeption
    {
        public OsrmMatchedRouteServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
