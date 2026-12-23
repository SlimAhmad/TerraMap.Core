// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions
{
    internal class ValhallaOptimizedRouteServiceException : Xeption
    {
        public ValhallaOptimizedRouteServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
