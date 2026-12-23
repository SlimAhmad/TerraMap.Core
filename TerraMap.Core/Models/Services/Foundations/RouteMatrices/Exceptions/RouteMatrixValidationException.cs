// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions
{
    internal class RouteMatrixValidationException : Xeption
    {
        public RouteMatrixValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
