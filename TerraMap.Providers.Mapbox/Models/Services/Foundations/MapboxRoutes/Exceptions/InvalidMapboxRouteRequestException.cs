// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions
{
    public class InvalidMapboxRouteRequestException : Xeption
    {
        public InvalidMapboxRouteRequestException(string message)
            : base(message)
        { }
    }
}
