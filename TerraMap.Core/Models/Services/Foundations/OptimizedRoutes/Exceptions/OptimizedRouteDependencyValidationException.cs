// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using Xeptions;

namespace TerraMap.Core.Models.Services.Foundations.OptimizedRoutes.Exceptions
{
    internal class OptimizedRouteDependencyValidationException : Xeption
    {
        public OptimizedRouteDependencyValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
