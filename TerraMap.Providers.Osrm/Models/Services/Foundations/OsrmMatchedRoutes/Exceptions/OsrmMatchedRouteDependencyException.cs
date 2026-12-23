// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmMatchedRoutes.Exceptions
{
    internal class OsrmMatchedRouteDependencyException : Xeption
    {
        public OsrmMatchedRouteDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
