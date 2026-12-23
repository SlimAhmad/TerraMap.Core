// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions
{
    public class InvalidMapboxMatchedRouteRequestException : Xeption
    {
        public InvalidMapboxMatchedRouteRequestException(string message)
            : base(message)
        { }
    }
}
