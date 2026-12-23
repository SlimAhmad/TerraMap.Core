// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxOptimizedRoutes.Exceptions
{
    internal class MapboxOptimizedRouteValidationException : Xeption
    {
        public MapboxOptimizedRouteValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
