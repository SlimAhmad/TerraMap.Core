// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions
{
    internal class MapboxMatchedRouteValidationException : Xeption
    {
        public MapboxMatchedRouteValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
