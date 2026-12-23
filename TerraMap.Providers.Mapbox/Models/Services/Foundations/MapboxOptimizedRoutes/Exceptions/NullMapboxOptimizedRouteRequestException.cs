// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions
{
    public class NullMapboxOptimizedRouteRequestException : Xeption
    {
        public NullMapboxOptimizedRouteRequestException(string message)
            : base(message)
        { }
    }
}
