// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    internal class OptimizedRouteDependencyException : Xeption
    {
        public OptimizedRouteDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
