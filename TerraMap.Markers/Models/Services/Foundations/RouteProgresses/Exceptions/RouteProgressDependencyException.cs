// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Markers.Models.Services.Foundations.RouteProgresses.Exceptions
{
    internal class RouteProgressDependencyException : Xeption
    {
        public RouteProgressDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
