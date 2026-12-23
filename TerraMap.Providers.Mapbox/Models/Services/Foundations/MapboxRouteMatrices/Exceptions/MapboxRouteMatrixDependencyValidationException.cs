// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions
{
    internal class MapboxRouteMatrixDependencyValidationException : Xeption
    {
        public MapboxRouteMatrixDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
