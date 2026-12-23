// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions
{
    internal class ValhallaOptimizedRouteValidationException : Xeption
    {
        public ValhallaOptimizedRouteValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
