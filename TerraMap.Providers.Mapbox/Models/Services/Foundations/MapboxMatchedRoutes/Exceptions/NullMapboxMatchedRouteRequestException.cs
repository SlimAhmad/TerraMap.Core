// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxMatchedRoutes.Exceptions
{
    public class NullMapboxMatchedRouteRequestException : Xeption
    {
        public NullMapboxMatchedRouteRequestException(string message)
            : base(message)
        { }
    }
}
