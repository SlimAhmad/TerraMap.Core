// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    internal class OptimizedRouteServiceException : Xeption
    {
        public OptimizedRouteServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
