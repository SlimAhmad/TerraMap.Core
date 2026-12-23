// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions
{
    internal class OsrmOptimizedRouteValidationException : Xeption
    {
        public OsrmOptimizedRouteValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
