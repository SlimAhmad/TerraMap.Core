// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions
{
    public class RejectedMapboxOptimizedRouteException : Xeption
    {
        public RejectedMapboxOptimizedRouteException(string message)
            : base(message)
        { }
    }
}
