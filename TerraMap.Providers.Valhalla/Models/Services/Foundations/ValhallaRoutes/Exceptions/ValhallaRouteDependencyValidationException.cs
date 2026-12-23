// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaRoutes.Exceptions
{
    internal class ValhallaRouteDependencyValidationException : Xeption
    {
        public ValhallaRouteDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
