// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions
{
    internal class OsrmMatchedRouteValidationException : Xeption
    {
        public OsrmMatchedRouteValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
