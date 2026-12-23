// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions
{
    internal class NullRouteProgressException : Xeption
    {
        public NullRouteProgressException(string message)
            : base(message)
        { }
    }
}
