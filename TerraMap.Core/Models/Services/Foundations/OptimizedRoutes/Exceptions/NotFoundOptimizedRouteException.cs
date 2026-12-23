// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    public class NotFoundOptimizedRouteException : Xeption
    {
        public NotFoundOptimizedRouteException(string message)
            : base(message)
        { }
    }
}
