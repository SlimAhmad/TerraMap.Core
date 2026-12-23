// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    public class NullOptimizedRouteRequestException : Xeption
    {
        public NullOptimizedRouteRequestException(string message)
            : base(message)
        { }
    }
}
