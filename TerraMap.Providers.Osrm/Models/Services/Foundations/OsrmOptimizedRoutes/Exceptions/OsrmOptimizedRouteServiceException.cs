// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions
{
    internal class OsrmOptimizedRouteServiceException : Xeption
    {
        public OsrmOptimizedRouteServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
