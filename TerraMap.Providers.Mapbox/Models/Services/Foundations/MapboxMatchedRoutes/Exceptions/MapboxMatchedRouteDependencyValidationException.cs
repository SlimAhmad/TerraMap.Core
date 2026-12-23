// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions
{
    internal class MapboxMatchedRouteDependencyValidationException : Xeption
    {
        public MapboxMatchedRouteDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
