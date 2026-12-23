// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions
{
    internal class InvalidRouteProgressException : Xeption
    {
        public InvalidRouteProgressException(string message)
            : base(message)
        { }
    }
}
