// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRouteMatrices.Exceptions
{
    internal class ValhallaRouteMatrixDependencyValidationException : Xeption
    {
        public ValhallaRouteMatrixDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
