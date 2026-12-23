// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions
{
    public class InvalidOsrmOptimizedRouteRequestException : Xeption
    {
        public InvalidOsrmOptimizedRouteRequestException(string message)
            : base(message)
        { }
    }
}
