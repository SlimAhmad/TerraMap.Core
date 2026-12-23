// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Providers.Valhalla.Models.Services.Foundations.ValhallaOptimizedRoutes.Exceptions
{
    public class RejectedValhallaOptimizedRouteException : Xeption
    {
        public RejectedValhallaOptimizedRouteException(string message)
            : base(message)
        { }
    }
}
