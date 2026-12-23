// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    public class NotSupportedOptimizedRouteException : Xeption
    {
        public NotSupportedOptimizedRouteException(string message)
            : base(message)
        { }
    }
}
