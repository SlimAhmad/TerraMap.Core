// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Osrm.Models.Services.Foundations.OsrmOptimizedRoutes.Exceptions
{
    public class NullOsrmOptimizedRouteRequestException : Xeption
    {
        public NullOsrmOptimizedRouteRequestException(string message)
            : base(message)
        { }
    }
}
