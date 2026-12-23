// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRouteMatrices.Exceptions
{
    public class InvalidMapboxRouteMatrixRequestException : Xeption
    {
        public InvalidMapboxRouteMatrixRequestException(string message)
            : base(message)
        { }
    }
}
