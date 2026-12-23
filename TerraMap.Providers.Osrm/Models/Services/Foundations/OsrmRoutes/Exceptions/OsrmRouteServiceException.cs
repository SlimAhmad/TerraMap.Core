// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmRoutes.Exceptions
{
    internal class OsrmRouteServiceException : Xeption
    {
        public OsrmRouteServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
