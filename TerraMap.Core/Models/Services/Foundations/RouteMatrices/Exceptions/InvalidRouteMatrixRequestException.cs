// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.RouteMatrices.Exceptions
{
    public class InvalidRouteMatrixRequestException : Xeption
    {
        public InvalidRouteMatrixRequestException(string message)
            : base(message)
        { }
    }
}
