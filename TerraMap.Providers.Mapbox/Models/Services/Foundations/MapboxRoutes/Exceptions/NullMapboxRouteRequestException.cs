// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Mapbox.Models.Services.Foundations.MapboxRoutes.Exceptions
{
    public class NullMapboxRouteRequestException : Xeption
    {
        public NullMapboxRouteRequestException(string message)
            : base(message)
        { }
    }
}
