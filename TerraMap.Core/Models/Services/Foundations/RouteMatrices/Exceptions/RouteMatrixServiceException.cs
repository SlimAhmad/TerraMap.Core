// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions
{
    internal class RouteMatrixServiceException : Xeption
    {
        public RouteMatrixServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
