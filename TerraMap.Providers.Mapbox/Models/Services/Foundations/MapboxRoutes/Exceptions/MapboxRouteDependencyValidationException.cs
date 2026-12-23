// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions
{
    internal class MapboxRouteDependencyValidationException : Xeption
    {
        public MapboxRouteDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
