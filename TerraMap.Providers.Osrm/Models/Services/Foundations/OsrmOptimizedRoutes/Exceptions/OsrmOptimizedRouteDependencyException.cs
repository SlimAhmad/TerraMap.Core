// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions
{
    internal class OsrmOptimizedRouteDependencyException : Xeption
    {
        public OsrmOptimizedRouteDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
