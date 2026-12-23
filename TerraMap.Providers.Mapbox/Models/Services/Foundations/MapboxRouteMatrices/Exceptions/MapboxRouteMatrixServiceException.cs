// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions
{
    internal class MapboxRouteMatrixServiceException : Xeption
    {
        public MapboxRouteMatrixServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
